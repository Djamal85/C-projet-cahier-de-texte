using AppGestionCahierTexte.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Parametre
{
    public partial class frmAnneeAcademique : Form
    {
        private readonly BdCahierTexteContext db = new BdCahierTexteContext();

        private int? selectedId;

        public frmAnneeAcademique()
        {
            InitializeComponent();
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);
        }

        private void frmAnneeAcademique_Load(object sender, EventArgs e)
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
            if (!ValidateInput(out string libelle, out int value))
            {
                return;
            }

            bool doublon = db.AnneesAcademiques.Any(a => a.LibelleAnneeAcademique.ToUpper() == libelle.ToUpper() || a.ValueAnneeAcademique == value);
            if (doublon)
            {
                MessageBox.Show("Cette annee academique existe deja.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.AnneesAcademiques.Add(new AnneeAcademique
            {
                LibelleAnneeAcademique = libelle,
                ValueAnneeAcademique = value
            });
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une annee a modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(out string libelle, out int value))
            {
                return;
            }

            bool doublon = db.AnneesAcademiques.Any(a => a.IdAnneeAcademique != id &&
                                                         (a.LibelleAnneeAcademique.ToUpper() == libelle.ToUpper() || a.ValueAnneeAcademique == value));
            if (doublon)
            {
                MessageBox.Show("Une annee avec ce libelle ou cette valeur existe deja.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            AnneeAcademique item = db.AnneesAcademiques.Find(id);
            if (item == null)
            {
                MessageBox.Show("Annee introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            item.LibelleAnneeAcademique = libelle;
            item.ValueAnneeAcademique = value;
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une annee a supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Confirmer la suppression ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            AnneeAcademique item = db.AnneesAcademiques.Find(id);
            if (item == null)
            {
                MessageBox.Show("Annee introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.AnneesAcademiques.Remove(item);
            db.SaveChanges();
            ResetForm();
            RefreshGrid();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgAnnees.CurrentRow == null || dgAnnees.CurrentRow.Cells["IdAnneeAcademique"] == null)
            {
                MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgAnnees.CurrentRow.Cells["IdAnneeAcademique"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Ligne invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AnneeAcademique item = db.AnneesAcademiques.AsNoTracking().FirstOrDefault(a => a.IdAnneeAcademique == id);
            if (item == null)
            {
                MessageBox.Show("Annee introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedId = id;
            txtLibelleAnnee.Text = item.LibelleAnneeAcademique ?? string.Empty;
            nudValueAnnee.Value = item.ValueAnneeAcademique;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchLibelle = (txtSearchLibelle.Text ?? string.Empty).Trim().ToUpperInvariant();
            int searchValue = (int)nudSearchValue.Value;

            var query = db.AnneesAcademiques.AsNoTracking().AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchLibelle))
            {
                query = query.Where(a => a.LibelleAnneeAcademique.ToUpper().Contains(searchLibelle));
            }

            if (searchValue > 0)
            {
                query = query.Where(a => a.ValueAnneeAcademique == searchValue);
            }

            dgAnnees.DataSource = query.OrderByDescending(a => a.ValueAnneeAcademique).ToList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchLibelle.Text = string.Empty;
            nudSearchValue.Value = 0;
            ResetForm();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgAnnees.DataSource = db.AnneesAcademiques.AsNoTracking().OrderByDescending(a => a.ValueAnneeAcademique).ToList();
        }

        private void ResetForm()
        {
            selectedId = null;
            txtLibelleAnnee.Text = string.Empty;
            nudValueAnnee.Value = DateTime.Now.Year;
            txtLibelleAnnee.Focus();
        }

        private bool ValidateInput(out string libelle, out int value)
        {
            libelle = (txtLibelleAnnee.Text ?? string.Empty).Trim();
            value = (int)nudValueAnnee.Value;

            if (string.IsNullOrWhiteSpace(libelle))
            {
                MessageBox.Show("Le libelle est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private bool TryGetSelectedId(out int id)
        {
            if (selectedId.HasValue)
            {
                id = selectedId.Value;
                return true;
            }

            if (dgAnnees.CurrentRow != null &&
                dgAnnees.CurrentRow.Cells["IdAnneeAcademique"] != null &&
                int.TryParse(dgAnnees.CurrentRow.Cells["IdAnneeAcademique"].Value?.ToString(), out id))
            {
                return true;
            }

            id = 0;
            return false;
        }
    }
}
