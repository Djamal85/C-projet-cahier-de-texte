using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Shared;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views
{
    public partial class frmConsultationRole : Form
    {
        private readonly BdCahierTexteContext db = new BdCahierTexteContext();
        private readonly RoleUtilisateur _roleActuel;
        private readonly int _idUtilisateurConnecte;

        public frmConsultationRole(RoleUtilisateur roleActuel = RoleUtilisateur.NonDefini, int idUtilisateurConnecte = 0)
        {
            _roleActuel = roleActuel;
            _idUtilisateurConnecte = idUtilisateurConnecte;
            InitializeComponent();
            Text = "Consultation";
            ControlBox = false;
            btnExportPdf.Visible =
                AppGestionCahierTexte.Shared.RolePermissions.CanAccess(_roleActuel, AppGestionCahierTexte.Shared.AppFeature.TelechargerPdfPersonnel)
                || AppGestionCahierTexte.Shared.RolePermissions.CanAccess(_roleActuel, AppGestionCahierTexte.Shared.AppFeature.TelechargerPdfClasse)
                || AppGestionCahierTexte.Shared.RolePermissions.CanAccess(_roleActuel, AppGestionCahierTexte.Shared.AppFeature.TelechargerPdfOfficiel);
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);
            Load += frmConsultationRole_Load;
        }

        private void frmConsultationRole_Load(object sender, System.EventArgs e)
        {
            if (_roleActuel == RoleUtilisateur.ResponsableClasse &&
                !(AccessScopeService.GetResponsibleClassId(db, _idUtilisateurConnecte).HasValue))
            {
                MessageBox.Show("Aucune classe n'est affectee a ce responsable. Assignez une classe dans la gestion des utilisateurs.", "Classe manquante", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            RefreshData();
        }

        private void btnRetour_Click(object sender, System.EventArgs e)
        {
            if (MdiParent is frmMDI mdi)
            {
                mdi.OuvrirTableauDeBord();
                return;
            }

            Close();
        }

        private void RefreshData()
        {
            dgSyllabus.DataSource = AccessScopeService.ApplySyllabusScope(db,
                    db.Syllabus.AsNoTracking().AsQueryable(),
                    _roleActuel,
                    _idUtilisateurConnecte)
                .AsNoTracking()
                .Include(s => s.Professeur)
                .Include(s => s.Matiere)
                .Include(s => s.Classe)
                .OrderBy(s => s.LibelleSyllabus)
                .ToList()
                .Select(s => new
                {
                    s.SyllabusId,
                    s.LibelleSyllabus,
                    s.DescriptionSyllabus,
                    s.VolumeHoraireSyllabus,
                    Classe = s.Classe != null ? s.Classe.LibelleClasse : s.NiveauSyllabus,
                    Matiere = s.Matiere != null ? s.Matiere.LibelleMatire : string.Empty,
                    Professeur = s.Professeur != null ? (s.Professeur.PrenomUtilisateur + " " + s.Professeur.NomUtilisateur).Trim() : string.Empty
                })
                .ToList();

            RefreshDetailsSyllabus();

            dgCahier.DataSource = AccessScopeService.ApplyCahierScope(db,
                    db.CahierTextes.AsNoTracking().AsQueryable(),
                    _roleActuel,
                    _idUtilisateurConnecte)
                .AsNoTracking()
                .Include(c => c.Professeur)
                .Include(c => c.Classe)
                .Include(c => c.Matiere)
                .Include(c => c.ResponsableClasse)
                .Include(c => c.ChefDepartementValidation)
                .OrderByDescending(c => c.DateCahierTexte)
                .ToList()
                .Select(c => new
                {
                    c.IdCahierTexte,
                    c.TitreCahierTexte,
                    c.DateCahierTexte,
                    c.DateSoumission,
                    Classe = c.Classe != null ? c.Classe.LibelleClasse : string.Empty,
                    Matiere = c.Matiere != null ? c.Matiere.LibelleMatire : string.Empty,
                    Professeur = c.Professeur != null ? (c.Professeur.PrenomUtilisateur + " " + c.Professeur.NomUtilisateur).Trim() : string.Empty,
                    Statut = c.StatutCahierTexte.ToString(),
                    ControlePar = c.ResponsableClasse != null ? (c.ResponsableClasse.PrenomUtilisateur + " " + c.ResponsableClasse.NomUtilisateur).Trim() : string.Empty,
                    c.DateControleClasse,
                    ValidationPar = c.ChefDepartementValidation != null ? (c.ChefDepartementValidation.PrenomUtilisateur + " " + c.ChefDepartementValidation.NomUtilisateur).Trim() : string.Empty,
                    c.DateValidation
                })
                .ToList();
        }

        private void btnExportCahierPdf_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedCahierId(out int cahierId))
            {
                MessageBox.Show("Selectionnez un cahier.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            CahierTexte cahier = db.CahierTextes
                .AsNoTracking()
                .Include(c => c.Professeur)
                .Include(c => c.Classe)
                .Include(c => c.Matiere)
                .Include(c => c.ResponsableClasse)
                .Include(c => c.ChefDepartementValidation)
                .FirstOrDefault(c => c.IdCahierTexte == cahierId);

            if (cahier == null)
            {
                MessageBox.Show("Cahier introuvable.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!CanExportSelectedCahier(cahier))
            {
                MessageBox.Show("Vous n'avez pas le droit d'exporter ce cahier en PDF.", "Acces refuse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PdfExportService.ExportCahierTexte(this, cahier, GetExportScopeLabel());
        }

        private void dgSyllabus_SelectionChanged(object sender, System.EventArgs e)
        {
            RefreshDetailsSyllabus();
        }

        private void RefreshDetailsSyllabus()
        {
            int? syllabusId = TryGetSelectedSyllabusId();

            var query = db.DetailsSyllabus
                .AsNoTracking()
                .AsQueryable();

            if (syllabusId.HasValue)
            {
                query = query.Where(d => d.SyllabusId == syllabusId.Value);
            }

            dgDetailsSyllabus.DataSource = query
                .OrderBy(d => d.SyllabusId)
                .ThenBy(d => d.IdDetailsSyllabus)
                .Select(d => new
                {
                    d.IdDetailsSyllabus,
                    d.SyllabusId,
                    LibelleSyllabus = d.Syllabus != null ? d.Syllabus.LibelleSyllabus : string.Empty,
                    d.SeanceSyllabus,
                    d.ContenuSyllabus
                })
                .ToList();
        }

        private int? TryGetSelectedSyllabusId()
        {
            if (dgSyllabus.CurrentRow == null || dgSyllabus.CurrentRow.Cells["SyllabusId"] == null)
            {
                return null;
            }

            if (int.TryParse(dgSyllabus.CurrentRow.Cells["SyllabusId"].Value?.ToString(), out int syllabusId))
            {
                return syllabusId;
            }

            return null;
        }

        private bool TryGetSelectedCahierId(out int cahierId)
        {
            if (dgCahier.CurrentRow != null &&
                dgCahier.CurrentRow.Cells["IdCahierTexte"] != null &&
                int.TryParse(dgCahier.CurrentRow.Cells["IdCahierTexte"].Value?.ToString(), out cahierId))
            {
                return true;
            }

            cahierId = 0;
            return false;
        }

        private bool CanExportSelectedCahier(CahierTexte cahier)
        {
            if (RolePermissions.CanAccess(_roleActuel, AppFeature.TelechargerPdfOfficiel))
            {
                return true;
            }

            if (RolePermissions.CanAccess(_roleActuel, AppFeature.TelechargerPdfPersonnel))
            {
                return cahier.IdProfesseur == _idUtilisateurConnecte;
            }

            if (RolePermissions.CanAccess(_roleActuel, AppFeature.TelechargerPdfClasse))
            {
                int? idClasseResponsable = AccessScopeService.GetResponsibleClassId(db, _idUtilisateurConnecte);
                return idClasseResponsable.HasValue && cahier.IdClasse == idClasseResponsable.Value;
            }

            return false;
        }

        private string GetExportScopeLabel()
        {
            if (RolePermissions.CanAccess(_roleActuel, AppFeature.TelechargerPdfOfficiel))
            {
                return "Export officiel departement";
            }

            if (RolePermissions.CanAccess(_roleActuel, AppFeature.TelechargerPdfClasse))
            {
                return "Export limite responsable de classe";
            }

            return "Export personnel professeur";
        }
    }
}
