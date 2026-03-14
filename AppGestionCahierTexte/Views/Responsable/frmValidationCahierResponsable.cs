using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Shared;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Responsable
{
    public partial class frmValidationCahierResponsable : Form
    {
        private readonly BdCahierTexteContext db = new BdCahierTexteContext();
        private readonly int _idResponsable;
        private readonly int _idClasseResponsable;
        private int? selectedId;

        public frmValidationCahierResponsable(int idResponsable)
        {
            InitializeComponent();
            _idResponsable = idResponsable;
            _idClasseResponsable = AccessScopeService.GetResponsibleClassId(db, idResponsable) ?? 0;
            Text = "Controle cahier (responsable de classe)";
            ControlBox = false;
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);
            Load += frmValidationCahierResponsable_Load;
            Resize += (s, e) => ApplyResponsiveLayout();
        }

        public frmValidationCahierResponsable() : this(0)
        {
        }

        private void frmValidationCahierResponsable_Load(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            if (_idClasseResponsable <= 0)
            {
                MessageBox.Show("Aucune classe n'est affectee a ce responsable. Assignez une classe dans la gestion des utilisateurs.", "Classe manquante", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            RefreshGrid();
            ResetForm();
        }

        private void ApplyResponsiveLayout()
        {
            const int margin = 20;
            const int topGrid = 140;
            const int panelGap = 28;
            const int buttonHeight = 34;
            const int buttonGap = 8;

            int availableWidth = ClientSize.Width - (margin * 2);
            int detailWidth = Math.Max(360, Math.Min(460, (int)(availableWidth * 0.30)));
            int gridWidth = availableWidth - detailWidth - panelGap;

            if (gridWidth < 760)
            {
                gridWidth = 760;
                detailWidth = availableWidth - gridWidth - panelGap;
            }

            if (detailWidth < 320)
            {
                detailWidth = 320;
                gridWidth = availableWidth - detailWidth - panelGap;
            }

            int detailLeft = margin + gridWidth + panelGap;
            int bottom = ClientSize.Height - margin;

            txtSearch.SetBounds(margin, txtSearch.Top, Math.Min(360, Math.Max(260, gridWidth / 3)), txtSearch.Height);
            lblStatut.Left = txtSearch.Right + 20;
            cbbStatutFilter.Left = lblStatut.Left;
            cbbStatutFilter.Width = Math.Min(280, Math.Max(220, gridWidth / 4));
            btnSearch.Left = cbbStatutFilter.Right + 16;
            btnRefresh.Left = btnSearch.Right + 12;

            dgCahier.SetBounds(margin, topGrid, gridWidth, bottom - topGrid);

            lblTitre.Left = detailLeft;
            txtTitre.SetBounds(detailLeft, txtTitre.Top, detailWidth, txtTitre.Height);
            lblContenu.Left = detailLeft;
            txtContenu.SetBounds(detailLeft, txtContenu.Top, detailWidth, 145);
            lblComment.Left = detailLeft;
            txtCommentaire.SetBounds(detailLeft, txtCommentaire.Top, detailWidth, 145);

            int buttonTop = txtCommentaire.Bottom + 16;
            btnSelect.SetBounds(detailLeft, buttonTop, detailWidth, buttonHeight);
            btnConfirmer.SetBounds(detailLeft, btnSelect.Bottom + buttonGap, detailWidth, buttonHeight);
            btnSignaler.SetBounds(detailLeft, btnConfirmer.Bottom + buttonGap, detailWidth, buttonHeight);
            btnSoumis.SetBounds(detailLeft, btnSignaler.Bottom + buttonGap, detailWidth, buttonHeight);
            btnExportPdf.SetBounds(detailLeft, btnSoumis.Bottom + buttonGap, detailWidth, buttonHeight);
        }

        private void dgCahier_SelectionChanged(object sender, EventArgs e)
        {
            ChargerSelection(false);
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

        private void btnConfirmer_Click(object sender, EventArgs e)
        {
            UpdateStatus(StatutCahier.ConfirmeParClasse);
        }

        private void btnSignaler_Click(object sender, EventArgs e)
        {
            UpdateStatus(StatutCahier.SignaleParClasse);
        }

        private void btnSoumis_Click(object sender, EventArgs e)
        {
            UpdateStatus(StatutCahier.Soumis);
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            ChargerSelection(true);
        }

        private void UpdateStatus(StatutCahier status)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez un cahier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string commentaire = (txtCommentaire.Text ?? string.Empty).Trim();
            if (status == StatutCahier.SignaleParClasse && string.IsNullOrWhiteSpace(commentaire))
            {
                MessageBox.Show("Ajoutez un commentaire pour signaler une incoherence.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CahierTexte item = db.CahierTextes.Find(id);
            if (item == null)
            {
                MessageBox.Show("Cahier introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (_idClasseResponsable <= 0 || item.IdClasse != _idClasseResponsable)
            {
                MessageBox.Show("Ce cahier ne depend pas de votre classe.", "Acces refuse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (item.StatutCahierTexte == StatutCahier.Valide || item.StatutCahierTexte == StatutCahier.Rejete)
            {
                MessageBox.Show("La validation finale a deja ete prononcee. Le responsable ne peut plus modifier ce controle.", "Controle bloque", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            item.StatutCahierTexte = status;

            if (status == StatutCahier.Soumis || status == StatutCahier.Brouillon)
            {
                item.CommentaireClasse = null;
                item.DateControleClasse = null;
                item.IdResponsableClasse = null;
            }
            else
            {
                item.CommentaireClasse = commentaire;
                item.DateControleClasse = DateTime.Now;
                item.IdResponsableClasse = _idResponsable > 0 ? (int?)_idResponsable : item.IdResponsableClasse;
            }

            db.SaveChanges();
            RefreshGrid();
            MessageBox.Show($"Cahier marque: {ToStatusLabel(status)}.", "Controle", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            RefreshGrid();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            cbbStatutFilter.SelectedIndex = 0;
            ResetForm();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            string search = (txtSearch.Text ?? string.Empty).Trim().ToUpperInvariant();
            string statutLabel = cbbStatutFilter.SelectedItem?.ToString() ?? "Tous";

            var query = AccessScopeService.ApplyCahierScope(
                    db,
                    db.CahierTextes.AsNoTracking().AsQueryable(),
                    RoleUtilisateur.ResponsableClasse,
                    _idResponsable)
                .AsNoTracking()
                .Include(c => c.Professeur)
                .Include(c => c.Classe)
                .Include(c => c.Matiere)
                .Include(c => c.ResponsableClasse)
                .Include(c => c.ChefDepartementValidation);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(c =>
                    c.TitreCahierTexte.ToUpper().Contains(search) ||
                    c.DescriptionCahierTexte.ToUpper().Contains(search));
            }

            if (!string.Equals(statutLabel, "Tous", StringComparison.OrdinalIgnoreCase))
            {
                StatutCahier statutFiltre = ParseStatusLabel(statutLabel);
                query = query.Where(c => c.StatutCahierTexte == statutFiltre);
            }

            dgCahier.DataSource = query
                .OrderByDescending(c => c.DateCahierTexte)
                .ToList()
                .Select(c => new
                {
                    c.IdCahierTexte,
                    c.TitreCahierTexte,
                    Contenu = c.DescriptionCahierTexte,
                    c.DateCahierTexte,
                    c.DateSoumission,
                    c.Annee,
                    Professeur = c.Professeur != null ? (c.Professeur.PrenomUtilisateur + " " + c.Professeur.NomUtilisateur).Trim() : string.Empty,
                    Classe = c.Classe != null ? c.Classe.LibelleClasse : string.Empty,
                    Matiere = c.Matiere != null ? c.Matiere.LibelleMatire : string.Empty,
                    Statut = ToStatusLabel(c.StatutCahierTexte),
                    c.CommentaireClasse,
                    ControlePar = c.ResponsableClasse != null ? (c.ResponsableClasse.PrenomUtilisateur + " " + c.ResponsableClasse.NomUtilisateur).Trim() : string.Empty,
                    c.DateControleClasse,
                    ValidationFinalePar = c.ChefDepartementValidation != null ? (c.ChefDepartementValidation.PrenomUtilisateur + " " + c.ChefDepartementValidation.NomUtilisateur).Trim() : string.Empty,
                    c.DateValidation
                })
                .ToList();

            if (dgCahier.Rows.Count > 0)
            {
                dgCahier.CurrentCell = dgCahier.Rows[0].Cells[0];
                ChargerSelection(false);
            }
            else
            {
                ResetForm();
                UpdateActionButtons(false);
            }
        }

        private void ResetForm()
        {
            selectedId = null;
            txtTitre.Text = string.Empty;
            txtContenu.Text = string.Empty;
            txtCommentaire.Text = string.Empty;
        }

        private bool TryGetSelectedId(out int id)
        {
            if (dgCahier.CurrentRow != null &&
                dgCahier.CurrentRow.Cells["IdCahierTexte"] != null &&
                int.TryParse(dgCahier.CurrentRow.Cells["IdCahierTexte"].Value?.ToString(), out id))
            {
                selectedId = id;
                return true;
            }

            if (selectedId.HasValue)
            {
                id = selectedId.Value;
                return true;
            }

            id = 0;
            return false;
        }

        private void ChargerSelection(bool showMessageIfMissing)
        {
            if (!TryGetSelectedId(out int id))
            {
                if (showMessageIfMissing)
                {
                    MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                ResetForm();
                UpdateActionButtons(false);
                return;
            }

            CahierTexte item = db.CahierTextes.AsNoTracking().FirstOrDefault(c => c.IdCahierTexte == id);
            if (item == null)
            {
                if (showMessageIfMissing)
                {
                    MessageBox.Show("Cahier introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }

                ResetForm();
                UpdateActionButtons(false);
                return;
            }

            if (_idClasseResponsable <= 0 || item.IdClasse != _idClasseResponsable)
            {
                if (showMessageIfMissing)
                {
                    MessageBox.Show("Ce cahier n'appartient pas a votre classe.", "Acces refuse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }

                ResetForm();
                UpdateActionButtons(false);
                return;
            }

            selectedId = id;
            txtTitre.Text = item.TitreCahierTexte ?? string.Empty;
            txtContenu.Text = item.DescriptionCahierTexte ?? string.Empty;
            txtCommentaire.Text = item.CommentaireClasse ?? string.Empty;
            UpdateActionButtons(true);
        }

        private void UpdateActionButtons(bool hasSelection)
        {
            if (btnSelect != null) btnSelect.Enabled = hasSelection;
            if (btnConfirmer != null) btnConfirmer.Enabled = hasSelection;
            if (btnSignaler != null) btnSignaler.Enabled = hasSelection;
            if (btnSoumis != null) btnSoumis.Enabled = hasSelection;
            if (btnExportPdf != null) btnExportPdf.Enabled = hasSelection;
        }

        private void btnExportPdf_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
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
                .FirstOrDefault(c => c.IdCahierTexte == id);

            if (cahier == null)
            {
                MessageBox.Show("Cahier introuvable.", "Export PDF", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!RolePermissions.CanAccess(RoleUtilisateur.ResponsableClasse, AppFeature.TelechargerPdfClasse))
            {
                MessageBox.Show("Export non autorise pour ce role.", "Acces refuse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_idClasseResponsable <= 0 || cahier.IdClasse != _idClasseResponsable)
            {
                MessageBox.Show("Vous ne pouvez exporter que les cahiers de votre classe.", "Acces refuse", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            PdfExportService.ExportCahierTexte(this, cahier, "Export limite responsable de classe");
        }

        private static string ToStatusLabel(StatutCahier statut)
        {
            switch (statut)
            {
                case StatutCahier.Brouillon:
                    return "Brouillon";
                case StatutCahier.Soumis:
                    return "En attente de validation";
                case StatutCahier.ConfirmeParClasse:
                    return "Confirme par classe";
                case StatutCahier.SignaleParClasse:
                    return "Signale par classe";
                case StatutCahier.Valide:
                    return "Valide";
                case StatutCahier.Rejete:
                    return "Rejete";
                default:
                    return "En attente de validation";
            }
        }

        private static StatutCahier ParseStatusLabel(string label)
        {
            if (string.Equals(label, "Confirme par classe", StringComparison.OrdinalIgnoreCase))
            {
                return StatutCahier.ConfirmeParClasse;
            }

            if (string.Equals(label, "Signale par classe", StringComparison.OrdinalIgnoreCase))
            {
                return StatutCahier.SignaleParClasse;
            }

            if (string.Equals(label, "Valide", StringComparison.OrdinalIgnoreCase))
            {
                return StatutCahier.Valide;
            }

            if (string.Equals(label, "Rejete", StringComparison.OrdinalIgnoreCase))
            {
                return StatutCahier.Rejete;
            }

            if (string.Equals(label, "Brouillon", StringComparison.OrdinalIgnoreCase))
            {
                return StatutCahier.Brouillon;
            }

            return StatutCahier.Soumis;
        }
    }
}
