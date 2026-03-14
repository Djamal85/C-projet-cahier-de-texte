using AppGestionCahierTexte.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Parametre
{
    public partial class frmMatiere : Form
    {
        private readonly BdCahierTexteContext db = new BdCahierTexteContext();

        private int? selectedId;

        public frmMatiere()
        {
            InitializeComponent();
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);
            Load += frmMatiere_Load;
        }

        private void frmMatiere_Load(object sender, EventArgs e)
        {
            RefreshGrid();
            ResetForm();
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

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string libelle, out int volume, out string niveau))
            {
                return;
            }

            bool doublon = db.Matieres.Any(m => m.LibelleMatire.ToUpper() == libelle.ToUpper() && m.Niveau.ToUpper() == niveau.ToUpper());
            if (doublon)
            {
                MessageBox.Show("Cette matiere existe deja pour ce niveau.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.Matieres.Add(new Matiere
            {
                LibelleMatire = libelle,
                VolumeHoraireMatiere = volume,
                Niveau = niveau
            });
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une matiere a modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(out string libelle, out int volume, out string niveau))
            {
                return;
            }

            bool doublon = db.Matieres.Any(m => m.IdMatiere != id && m.LibelleMatire.ToUpper() == libelle.ToUpper() && m.Niveau.ToUpper() == niveau.ToUpper());
            if (doublon)
            {
                MessageBox.Show("Une matiere identique existe deja pour ce niveau.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Matiere item = db.Matieres.Find(id);
            if (item == null)
            {
                MessageBox.Show("Matiere introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            item.LibelleMatire = libelle;
            item.VolumeHoraireMatiere = volume;
            item.Niveau = niveau;
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une matiere a supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Confirmer la suppression ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            Matiere item = db.Matieres.Find(id);
            if (item == null)
            {
                MessageBox.Show("Matiere introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.Matieres.Remove(item);
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgMatieres.CurrentRow == null || dgMatieres.CurrentRow.Cells["IdMatiere"] == null)
            {
                MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgMatieres.CurrentRow.Cells["IdMatiere"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Ligne invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Matiere item = db.Matieres.AsNoTracking().FirstOrDefault(m => m.IdMatiere == id);
            if (item == null)
            {
                MessageBox.Show("Matiere introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedId = id;
            txtLibelleMatiere.Text = item.LibelleMatire ?? string.Empty;
            nudVolume.Value = item.VolumeHoraireMatiere.HasValue ? item.VolumeHoraireMatiere.Value : 1;
            SetSelectedNiveau(item.Niveau);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string sl = (txtSearchLibelle.Text ?? string.Empty).Trim().ToUpperInvariant();
            string sn = (txtSearchNiveau.Text ?? string.Empty).Trim().ToUpperInvariant();

            var query = db.Matieres.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(sl))
            {
                query = query.Where(m => m.LibelleMatire.ToUpper().Contains(sl));
            }

            if (!string.IsNullOrWhiteSpace(sn))
            {
                query = query.Where(m => m.Niveau.ToUpper().Contains(sn));
            }

            dgMatieres.DataSource = query.OrderBy(m => m.LibelleMatire).ToList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchLibelle.Text = string.Empty;
            txtSearchNiveau.Text = string.Empty;
            ResetForm();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgMatieres.DataSource = db.Matieres.AsNoTracking().OrderBy(m => m.LibelleMatire).ToList();
        }

        private void ResetForm()
        {
            selectedId = null;
            txtLibelleMatiere.Text = string.Empty;
            LoadNiveauOptions();
            nudVolume.Value = 30;
            txtLibelleMatiere.Focus();
        }

        private bool ValidateInput(out string libelle, out int volume, out string niveau)
        {
            libelle = (txtLibelleMatiere.Text ?? string.Empty).Trim();
            volume = (int)nudVolume.Value;
            niveau = (cbbNiveau.SelectedItem ?? string.Empty).ToString().Trim();

            if (string.IsNullOrWhiteSpace(libelle))
            {
                MessageBox.Show("Le libelle est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(niveau) || niveau == "Selectionner une classe")
            {
                MessageBox.Show("Selectionnez une classe pour le niveau.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LoadNiveauOptions()
        {
            var niveaux = db.LaClasses
                .AsNoTracking()
                .Select(c => c.LibelleClasse)
                .Where(c => c != null && c.Trim() != string.Empty)
                .Distinct()
                .OrderBy(c => c)
                .ToList();

            niveaux.Insert(0, "Selectionner une classe");
            cbbNiveau.DataSource = niveaux;
            cbbNiveau.SelectedIndex = 0;
        }

        private void SetSelectedNiveau(string niveau)
        {
            if (string.IsNullOrWhiteSpace(niveau))
            {
                cbbNiveau.SelectedIndex = 0;
                return;
            }

            var currentItems = cbbNiveau.Items.Cast<string>().ToList();
            if (!currentItems.Contains(niveau))
            {
                currentItems.Add(niveau);
                cbbNiveau.DataSource = currentItems.OrderBy(x => x).ToList();
            }

            cbbNiveau.SelectedItem = niveau;
        }

        private bool TryGetSelectedId(out int id)
        {
            if (selectedId.HasValue)
            {
                id = selectedId.Value;
                return true;
            }

            if (dgMatieres.CurrentRow != null &&
                dgMatieres.CurrentRow.Cells["IdMatiere"] != null &&
                int.TryParse(dgMatieres.CurrentRow.Cells["IdMatiere"].Value?.ToString(), out id))
            {
                return true;
            }

            id = 0;
            return false;
        }
    }
}
