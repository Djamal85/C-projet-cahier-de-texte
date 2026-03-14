using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Shared;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Validation;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Professeur
{
    public partial class frmCahierTexteProfesseur : Form
    {
        private sealed class IdLabelItem
        {
            public int Id { get; set; }
            public string Label { get; set; }
        }

        private readonly BdCahierTexteContext db = new BdCahierTexteContext();
        private readonly int _idProfesseurConnecte;
        private readonly int _idResponsableSaisie;
        private int _idClasseResponsable;
        private int? selectedId;
        private bool _isLoadingOptions;
        private string _matiereAssigneeLibelle = string.Empty;
        private int _idMatiereAssignee;

        public frmCahierTexteProfesseur(int idProfesseurConnecte = 0, int idResponsableSaisie = 0)
        {
            InitializeComponent();
            _idProfesseurConnecte = idProfesseurConnecte;
            _idResponsableSaisie = idResponsableSaisie;
            Text = _idResponsableSaisie > 0 ? "Saisie cahier de texte (Responsable)" : "Mon cahier de texte";
            ControlBox = false;
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);
            Load += frmCahierTexteProfesseur_Load;
            Resize += (s, e) => ApplyResponsiveLayout();
        }

        private void frmCahierTexteProfesseur_Load(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            _idClasseResponsable = _idResponsableSaisie > 0
                ? AccessScopeService.GetResponsibleClassId(db, _idResponsableSaisie) ?? 0
                : 0;

            if (_idResponsableSaisie > 0 && _idClasseResponsable <= 0)
            {
                MessageBox.Show("Aucune classe n'est affectee a ce responsable. Assignez une classe dans la gestion des utilisateurs.", "Classe manquante", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            ResolveAssignedMatiereForConnectedProfesseur();
            LoadSelectors();
            RefreshGrid();
            ResetForm();
        }

        private void ApplyResponsiveLayout()
        {
            const int margin = 20;
            const int topGrid = 180;
            const int gap = 30;
            const int controlGap = 14;

            int formWidth = Math.Max(340, Math.Min(380, (int)(ClientSize.Width * 0.25)));
            int rightLeft = margin + formWidth + gap;
            int rightWidth = ClientSize.Width - rightLeft - margin;

            if (rightWidth < 720)
            {
                rightWidth = 720;
                formWidth = Math.Max(300, ClientSize.Width - rightWidth - gap - (margin * 2));
                rightLeft = margin + formWidth + gap;
            }

            txtTitre.Width = formWidth;
            txtContenu.Width = formWidth;
            dtpDate.Width = formWidth;
            txtObservations.Width = formWidth;
            nudAnnee.Width = formWidth;
            cbbProfesseur.Width = formWidth;
            btnSelect.Width = formWidth;

            int actionWidth = (formWidth - 20) / 3;
            btnAdd.SetBounds(margin, btnAdd.Top, actionWidth, btnAdd.Height);
            btnEdit.SetBounds(btnAdd.Right + 10, btnEdit.Top, actionWidth, btnEdit.Height);
            btnDelete.SetBounds(btnEdit.Right + 10, btnDelete.Top, formWidth - btnAdd.Width - btnEdit.Width - 20, btnDelete.Height);

            int searchButtonWidth = 100;
            int comboWidth = Math.Max(170, Math.Min(260, (rightWidth - searchButtonWidth - (controlGap * 3) - 220) / 2));
            int searchWidth = rightWidth - (comboWidth * 2) - searchButtonWidth - (controlGap * 3);

            if (searchWidth < 220)
            {
                searchWidth = 220;
                comboWidth = Math.Max(150, (rightWidth - searchWidth - searchButtonWidth - (controlGap * 3)) / 2);
            }

            lblClasse.Left = rightLeft;
            cbbClasse.SetBounds(rightLeft, 102, comboWidth, cbbClasse.Height);

            lblMatiere.Left = cbbClasse.Right + controlGap;
            cbbMatiere.SetBounds(lblMatiere.Left, 102, comboWidth, cbbMatiere.Height);

            lblSearch.Left = cbbMatiere.Right + controlGap;
            txtSearch.SetBounds(lblSearch.Left, 102, searchWidth, txtSearch.Height);

            btnSearch.SetBounds(txtSearch.Right + controlGap, 100, searchButtonWidth, btnSearch.Height);
            btnRefresh.SetBounds(btnSearch.Left, 136, searchButtonWidth, btnRefresh.Height);

            dgCahier.SetBounds(rightLeft, topGrid, rightWidth, ClientSize.Height - topGrid - margin);
        }

        private void btnRetour_Click(object sender, EventArgs e)
        {
            if (MdiParent is frmMDI mdi)
            {
                mdi.OuvrirTableauDeBord();
                return;
            }

            Close();
        }

        private void cbbClasse_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingOptions)
            {
                return;
            }

            LoadMatieres();
        }

        private void cbbProfesseur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingOptions)
            {
                return;
            }

            LoadMatieres();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string titre, out string contenu, out string observations, out int idProfesseur, out int idClasse, out int idMatiere))
            {
                return;
            }

            db.CahierTextes.Add(new CahierTexte
            {
                TitreCahierTexte = titre,
                DescriptionCahierTexte = contenu,
                DateCahierTexte = dtpDate.Value.Date,
                HeureCahierTexte = null,
                SalleCahierTexte = null,
                ObservationsCahierTexte = observations,
                Annee = (int)nudAnnee.Value,
                StatutCahierTexte = StatutCahier.Soumis,
                DateSoumission = DateTime.Now,
                CommentaireClasse = null,
                DateControleClasse = null,
                CommentaireValidation = null,
                DateValidation = null,
                IdChefDepartementValidation = null,
                IdProfesseur = idProfesseur,
                IdClasse = idClasse,
                IdMatiere = idMatiere,
                IdResponsableClasse = _idResponsableSaisie > 0 ? (int?)_idResponsableSaisie : null
            });

            if (!TrySaveChanges())
            {
                return;
            }

            ResetForm();
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une ligne a modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(out string titre, out string contenu, out string observations, out int idProfesseur, out int idClasse, out int idMatiere))
            {
                return;
            }

            CahierTexte item = db.CahierTextes.Find(id);
            if (item == null)
            {
                MessageBox.Show("Element introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!CanModifyCurrentCahier(item, out string blocageEdition))
            {
                MessageBox.Show(blocageEdition, "Modification impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            item.TitreCahierTexte = titre;
            item.DescriptionCahierTexte = contenu;
            item.DateCahierTexte = dtpDate.Value.Date;
            item.HeureCahierTexte = null;
            item.SalleCahierTexte = null;
            item.ObservationsCahierTexte = observations;
            item.Annee = (int)nudAnnee.Value;
            item.StatutCahierTexte = StatutCahier.Soumis;
            item.DateSoumission = DateTime.Now;
            item.CommentaireClasse = null;
            item.DateControleClasse = null;
            item.CommentaireValidation = null;
            item.DateValidation = null;
            item.IdChefDepartementValidation = null;
            item.IdProfesseur = idProfesseur;
            item.IdClasse = idClasse;
            item.IdMatiere = idMatiere;
            item.IdResponsableClasse = _idResponsableSaisie > 0 ? (int?)_idResponsableSaisie : null;

            if (!TrySaveChanges())
            {
                return;
            }

            ResetForm();
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une ligne a supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Confirmer la suppression ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            CahierTexte item = db.CahierTextes.Find(id);
            if (item == null)
            {
                MessageBox.Show("Element introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!CanModifyCurrentCahier(item, out string blocageSuppression))
            {
                MessageBox.Show(blocageSuppression, "Suppression impossible", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.CahierTextes.Remove(item);
            if (!TrySaveChanges())
            {
                return;
            }

            ResetForm();
            RefreshGrid();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgCahier.CurrentRow == null || dgCahier.CurrentRow.Cells["IdCahierTexte"] == null)
            {
                MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgCahier.CurrentRow.Cells["IdCahierTexte"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Ligne invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            CahierTexte item = db.CahierTextes.AsNoTracking().FirstOrDefault(c => c.IdCahierTexte == id);
            if (item == null || !IsCurrentScope(item))
            {
                MessageBox.Show("Element introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedId = id;
            txtTitre.Text = item.TitreCahierTexte ?? string.Empty;
            txtContenu.Text = item.DescriptionCahierTexte ?? string.Empty;
            txtObservations.Text = item.ObservationsCahierTexte ?? string.Empty;
            dtpDate.Value = item.DateCahierTexte;
            nudAnnee.Value = item.Annee.HasValue ? item.Annee.Value : DateTime.Now.Year;

            LoadProfesseurs();
            SelectComboValue(cbbProfesseur, item.IdProfesseur);
            LoadClasses();
            SelectComboValue(cbbClasse, item.IdClasse);
            LoadMatieres();
            SelectComboValue(cbbMatiere, item.IdMatiere);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = (txtSearch.Text ?? string.Empty).Trim().ToUpperInvariant();
            var query = ApplyCurrentScope(db.CahierTextes.AsNoTracking().AsQueryable());

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.TitreCahierTexte.ToUpper().Contains(search) ||
                    c.DescriptionCahierTexte.ToUpper().Contains(search));
            }

            dgCahier.DataSource = ToGridRows(query);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ResetForm();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgCahier.DataSource = ToGridRows(ApplyCurrentScope(db.CahierTextes.AsNoTracking().AsQueryable()));
        }

        private List<object> ToGridRows(IQueryable<CahierTexte> query)
        {
            return query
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
                    Contenu = c.DescriptionCahierTexte,
                    c.DateCahierTexte,
                    c.DateSoumission,
                    c.ObservationsCahierTexte,
                    c.Annee,
                    Professeur = c.Professeur != null ? (c.Professeur.PrenomUtilisateur + " " + c.Professeur.NomUtilisateur).Trim() : string.Empty,
                    Classe = c.Classe != null ? c.Classe.LibelleClasse : string.Empty,
                    Matiere = c.Matiere != null ? c.Matiere.LibelleMatire : string.Empty,
                    Statut = ToStatusLabel(c.StatutCahierTexte),
                    c.CommentaireClasse,
                    ControlePar = c.ResponsableClasse != null ? (c.ResponsableClasse.PrenomUtilisateur + " " + c.ResponsableClasse.NomUtilisateur).Trim() : string.Empty,
                    c.CommentaireValidation,
                    c.DateControleClasse,
                    ValidationPar = c.ChefDepartementValidation != null ? (c.ChefDepartementValidation.PrenomUtilisateur + " " + c.ChefDepartementValidation.NomUtilisateur).Trim() : string.Empty,
                    c.DateValidation
                })
                .Cast<object>()
                .ToList();
        }

        private void ResetForm()
        {
            selectedId = null;
            txtTitre.Text = string.Empty;
            txtContenu.Text = string.Empty;
            txtObservations.Text = string.Empty;
            dtpDate.Value = DateTime.Now.Date;
            nudAnnee.Value = DateTime.Now.Year;

            LoadSelectors();
            txtTitre.Focus();
        }

        private bool ValidateInput(
            out string titre,
            out string contenu,
            out string observations,
            out int idProfesseur,
            out int idClasse,
            out int idMatiere)
        {
            titre = (txtTitre.Text ?? string.Empty).Trim();
            contenu = (txtContenu.Text ?? string.Empty).Trim();
            observations = (txtObservations.Text ?? string.Empty).Trim();
            idProfesseur = GetSelectedId(cbbProfesseur);
            idClasse = GetSelectedId(cbbClasse);
            idMatiere = GetSelectedId(cbbMatiere);
            if (idMatiere <= 0 && _idMatiereAssignee > 0)
            {
                idMatiere = _idMatiereAssignee;
            }

            if (string.IsNullOrWhiteSpace(titre))
            {
                MessageBox.Show("Le titre est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(contenu))
            {
                MessageBox.Show("Le contenu du cours est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (titre.Length > 150)
            {
                MessageBox.Show("Le titre ne doit pas depasser 150 caracteres.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (contenu.Length > 2000)
            {
                MessageBox.Show("Le contenu du cours ne doit pas depasser 2000 caracteres.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (observations.Length > 400)
            {
                MessageBox.Show("Les observations ne doivent pas depasser 400 caracteres.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (idProfesseur <= 0)
            {
                MessageBox.Show("Selectionnez un professeur.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (idClasse <= 0)
            {
                MessageBox.Show("Selectionnez une classe.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (idMatiere <= 0)
            {
                MessageBox.Show("Selectionnez une matiere.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LoadSelectors()
        {
            _isLoadingOptions = true;
            try
            {
                LoadProfesseurs();
                LoadClasses();
                LoadMatieres();
            }
            finally
            {
                _isLoadingOptions = false;
            }
        }

        private void LoadProfesseurs()
        {
            var items = db.Utilisateurs
                .AsNoTracking()
                .Where(u => u.RoleUtilisateur == RoleUtilisateur.Professeur && u.IsActif)
                .OrderBy(u => u.NomUtilisateur)
                .ThenBy(u => u.PrenomUtilisateur)
                .Select(u => new IdLabelItem
                {
                    Id = u.IdUtilisateur,
                    Label = (u.PrenomUtilisateur + " " + u.NomUtilisateur).Trim()
                })
                .ToList();

            items.Insert(0, new IdLabelItem { Id = 0, Label = "Selectionner un professeur" });
            cbbProfesseur.DataSource = items;
            cbbProfesseur.DisplayMember = "Label";
            cbbProfesseur.ValueMember = "Id";
            cbbProfesseur.SelectedIndex = 0;

            if (_idProfesseurConnecte > 0 && items.Any(i => i.Id == _idProfesseurConnecte))
            {
                cbbProfesseur.SelectedValue = _idProfesseurConnecte;
                cbbProfesseur.Enabled = false;
            }
            else
            {
                cbbProfesseur.Enabled = true;
            }
        }

        private void LoadClasses()
        {
            var query = db.LaClasses.AsNoTracking().AsQueryable();
            if (_idResponsableSaisie > 0)
            {
                query = query.Where(c => c.IdClasse == _idClasseResponsable);
            }

            var items = query
                .OrderBy(c => c.LibelleClasse)
                .Select(c => new IdLabelItem
                {
                    Id = c.IdClasse,
                    Label = c.LibelleClasse
                })
                .ToList();

            if (_idResponsableSaisie > 0)
            {
                cbbClasse.DataSource = items;
                cbbClasse.DisplayMember = "Label";
                cbbClasse.ValueMember = "Id";
                cbbClasse.Enabled = false;
                if (items.Any())
                {
                    cbbClasse.SelectedValue = items[0].Id;
                }
                return;
            }

            items.Insert(0, new IdLabelItem { Id = 0, Label = "Selectionner une classe" });
            cbbClasse.DataSource = items;
            cbbClasse.DisplayMember = "Label";
            cbbClasse.ValueMember = "Id";
            cbbClasse.SelectedIndex = 0;
            cbbClasse.Enabled = true;
        }

        private void LoadMatieres()
        {
            _matiereAssigneeLibelle = string.Empty;
            _idMatiereAssignee = 0;

            int idProfesseurSelectionne = GetSelectedId(cbbProfesseur);
            if (idProfesseurSelectionne > 0)
            {
                int idMatiereAssignee = ResolveAssignedMatiereForProfesseur(idProfesseurSelectionne, out string libelleMatiereAssignee);
                if (idMatiereAssignee > 0)
                {
                    _idMatiereAssignee = idMatiereAssignee;
                    _matiereAssigneeLibelle = libelleMatiereAssignee;

                    var assigned = db.Matieres
                        .AsNoTracking()
                        .Where(m => m.IdMatiere == idMatiereAssignee)
                        .Select(m => new IdLabelItem
                        {
                            Id = m.IdMatiere,
                            Label = m.LibelleMatire
                        })
                        .ToList();

                    if (assigned.Any())
                    {
                        cbbMatiere.DataSource = assigned;
                        cbbMatiere.DisplayMember = "Label";
                        cbbMatiere.ValueMember = "Id";
                        cbbMatiere.SelectedValue = idMatiereAssignee;
                        cbbMatiere.Enabled = false;
                        return;
                    }
                }
            }

            if (_idProfesseurConnecte > 0 && _idMatiereAssignee > 0)
            {
                var assigned = db.Matieres
                    .AsNoTracking()
                    .Where(m => m.IdMatiere == _idMatiereAssignee)
                    .Select(m => new IdLabelItem
                    {
                        Id = m.IdMatiere,
                        Label = m.LibelleMatire
                    })
                    .ToList();

                if (assigned.Any())
                {
                    cbbMatiere.DataSource = assigned;
                    cbbMatiere.DisplayMember = "Label";
                    cbbMatiere.ValueMember = "Id";
                    cbbMatiere.SelectedValue = _idMatiereAssignee;
                    cbbMatiere.Enabled = false;
                    return;
                }
            }

            int idClasse = GetSelectedId(cbbClasse);
            string libelleClasse = string.Empty;

            if (idClasse > 0)
            {
                var classe = db.LaClasses.AsNoTracking().FirstOrDefault(c => c.IdClasse == idClasse);
                libelleClasse = classe?.LibelleClasse ?? string.Empty;
            }

            var query = db.Matieres.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(libelleClasse))
            {
                query = query.Where(m => m.Niveau == libelleClasse);
            }

            var items = query
                .OrderBy(m => m.LibelleMatire)
                .Select(m => new IdLabelItem
                {
                    Id = m.IdMatiere,
                    Label = m.LibelleMatire
                })
                .ToList();

            items.Insert(0, new IdLabelItem { Id = 0, Label = "Selectionner une matiere" });
            cbbMatiere.DataSource = items;
            cbbMatiere.DisplayMember = "Label";
            cbbMatiere.ValueMember = "Id";
            cbbMatiere.SelectedIndex = 0;
            cbbMatiere.Enabled = true;
        }

        private void ResolveAssignedMatiereForConnectedProfesseur()
        {
            _idMatiereAssignee = ResolveAssignedMatiereForProfesseur(_idProfesseurConnecte, out string libelleMatiereAssignee);
            _matiereAssigneeLibelle = libelleMatiereAssignee;
        }

        private int ResolveAssignedMatiereForProfesseur(int idProfesseur, out string libelleMatiereAssignee)
        {
            libelleMatiereAssignee = string.Empty;
            if (idProfesseur <= 0)
            {
                return 0;
            }

            string specialite = db.Utilisateurs
                .AsNoTracking()
                .OfType<Models.Professeur>()
                .Where(p => p.IdUtilisateur == idProfesseur)
                .Select(p => p.SpecialiteProfesseur)
                .FirstOrDefault();

            if (string.IsNullOrWhiteSpace(specialite))
            {
                return 0;
            }

            libelleMatiereAssignee = specialite.Trim();
            string libelleRecherche = libelleMatiereAssignee;

            Matiere matiere = db.Matieres
                .AsNoTracking()
                .FirstOrDefault(m => m.LibelleMatire == libelleRecherche);

            if (matiere == null)
            {
                string upper = libelleRecherche.ToUpperInvariant();
                matiere = db.Matieres
                    .AsNoTracking()
                    .ToList()
                    .FirstOrDefault(m => (m.LibelleMatire ?? string.Empty).ToUpperInvariant() == upper);
            }

            return matiere != null ? matiere.IdMatiere : 0;
        }

        private static string ToStatusLabel(StatutCahier statut)
        {
            switch (statut)
            {
                case StatutCahier.Brouillon:
                    return "Brouillon";
                case StatutCahier.Soumis:
                    return "En attente de validation";
                case StatutCahier.Valide:
                    return "Valide";
                case StatutCahier.Rejete:
                    return "Rejete";
                case StatutCahier.ConfirmeParClasse:
                    return "Confirme par classe";
                case StatutCahier.SignaleParClasse:
                    return "Signale par classe";
                default:
                    return "En attente de validation";
            }
        }

        private static int GetSelectedId(ComboBox comboBox)
        {
            if (comboBox?.SelectedValue == null)
            {
                return 0;
            }

            return int.TryParse(comboBox.SelectedValue.ToString(), out int id) ? id : 0;
        }

        private static void SelectComboValue(ComboBox comboBox, int id)
        {
            if (comboBox == null || comboBox.DataSource == null)
            {
                return;
            }

            comboBox.SelectedValue = id;
            if (GetSelectedId(comboBox) != id)
            {
                comboBox.SelectedIndex = 0;
            }
        }

        private bool TryGetSelectedId(out int id)
        {
            if (selectedId.HasValue)
            {
                id = selectedId.Value;
                return true;
            }

            if (dgCahier.CurrentRow != null &&
                dgCahier.CurrentRow.Cells["IdCahierTexte"] != null &&
                int.TryParse(dgCahier.CurrentRow.Cells["IdCahierTexte"].Value?.ToString(), out id))
            {
                return true;
            }

            id = 0;
            return false;
        }

        private IQueryable<CahierTexte> ApplyCurrentScope(IQueryable<CahierTexte> query)
        {
            RoleUtilisateur role = _idResponsableSaisie > 0 ? RoleUtilisateur.ResponsableClasse : RoleUtilisateur.Professeur;
            int idUtilisateur = _idResponsableSaisie > 0 ? _idResponsableSaisie : _idProfesseurConnecte;
            return AccessScopeService.ApplyCahierScope(db, query, role, idUtilisateur);
        }

        private bool IsCurrentScope(CahierTexte item)
        {
            if (item == null)
            {
                return false;
            }

            if (_idResponsableSaisie > 0)
            {
                return _idClasseResponsable > 0 && item.IdClasse == _idClasseResponsable;
            }

            return _idProfesseurConnecte <= 0 || item.IdProfesseur == _idProfesseurConnecte;
        }

        private bool CanModifyCurrentCahier(CahierTexte item, out string message)
        {
            if (item == null || !IsCurrentScope(item))
            {
                message = "Vous n'avez pas acces a ce cahier.";
                return false;
            }

            if (item.StatutCahierTexte == StatutCahier.Valide)
            {
                message = "Un cahier valide officiellement ne peut plus etre modifie ici.";
                return false;
            }

            if (_idResponsableSaisie > 0 && item.IdResponsableClasse != _idResponsableSaisie)
            {
                message = "Le responsable ne peut modifier que les cahiers qu'il a lui-meme saisis.";
                return false;
            }

            message = string.Empty;
            return true;
        }

        private bool TrySaveChanges()
        {
            try
            {
                db.SaveChanges();
                return true;
            }
            catch (DbEntityValidationException ex)
            {
                string details = string.Join(Environment.NewLine,
                    ex.EntityValidationErrors
                        .SelectMany(result => result.ValidationErrors)
                        .Select(error => "- " + error.PropertyName + " : " + error.ErrorMessage));

                MessageBox.Show(
                    "Enregistrement impossible a cause d'une erreur de validation :" + Environment.NewLine + details,
                    "Validation",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return false;
            }
        }
    }
}
