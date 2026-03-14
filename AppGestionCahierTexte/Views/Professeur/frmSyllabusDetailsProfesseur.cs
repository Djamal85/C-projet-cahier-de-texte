using AppGestionCahierTexte.Models;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Professeur
{
    public partial class frmSyllabusDetailsProfesseur : Form
    {
        private readonly BdCahierTexteContext db = new BdCahierTexteContext();
        private readonly int _syllabusId;
        private readonly string _syllabusLibelle;
        private int? selectedId;

        public frmSyllabusDetailsProfesseur(int syllabusId, string syllabusLibelle)
        {
            _syllabusId = syllabusId;
            _syllabusLibelle = syllabusLibelle ?? string.Empty;
            InitializeComponent();
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);

            Text = $"Details syllabus - {_syllabusLibelle}";
            Width = 1050;
            Height = 680;
            MinimizeBox = false;
            MaximizeBox = false;
            Load += frmSyllabusDetailsProfesseur_Load;
        }

        public frmSyllabusDetailsProfesseur() : this(0, "Syllabus")
        {
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void frmSyllabusDetailsProfesseur_Load(object sender, EventArgs e)
        {
            RefreshGrid();
            ResetForm();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(out string seance, out string contenu))
            {
                return;
            }

            db.DetailsSyllabus.Add(new DetailsSyllabus
            {
                SyllabusId = _syllabusId,
                SeanceSyllabus = seance,
                ContenuSyllabus = contenu
            });
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez un detail a modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(out string seance, out string contenu))
            {
                return;
            }

            var item = db.DetailsSyllabus.FirstOrDefault(d => d.IdDetailsSyllabus == id && d.SyllabusId == _syllabusId);
            if (item == null)
            {
                MessageBox.Show("Detail introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            item.SeanceSyllabus = seance;
            item.ContenuSyllabus = contenu;
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez un detail a supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Confirmer la suppression de ce detail ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            var item = db.DetailsSyllabus.FirstOrDefault(d => d.IdDetailsSyllabus == id && d.SyllabusId == _syllabusId);
            if (item == null)
            {
                MessageBox.Show("Detail introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.DetailsSyllabus.Remove(item);
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgDetails.CurrentRow == null || dgDetails.CurrentRow.Cells["IdDetailsSyllabus"] == null)
            {
                MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgDetails.CurrentRow.Cells["IdDetailsSyllabus"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Ligne invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var item = db.DetailsSyllabus.AsNoTracking()
                .FirstOrDefault(d => d.IdDetailsSyllabus == id && d.SyllabusId == _syllabusId);

            if (item == null)
            {
                MessageBox.Show("Detail introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedId = id;
            txtSeance.Text = item.SeanceSyllabus;
            txtContenu.Text = item.ContenuSyllabus;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = (txtSearch.Text ?? string.Empty).Trim().ToUpperInvariant();
            var query = db.DetailsSyllabus.AsNoTracking()
                .Where(d => d.SyllabusId == _syllabusId);

            if (!string.IsNullOrWhiteSpace(search))
            {
                query = query.Where(d => d.SeanceSyllabus.ToUpper().Contains(search) || d.ContenuSyllabus.ToUpper().Contains(search));
            }

            dgDetails.DataSource = query
                .OrderBy(d => d.IdDetailsSyllabus)
                .Select(d => new
                {
                    d.IdDetailsSyllabus,
                    d.SeanceSyllabus,
                    d.ContenuSyllabus
                })
                .ToList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ResetForm();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            dgDetails.DataSource = db.DetailsSyllabus.AsNoTracking()
                .Where(d => d.SyllabusId == _syllabusId)
                .OrderBy(d => d.IdDetailsSyllabus)
                .Select(d => new
                {
                    d.IdDetailsSyllabus,
                    d.SeanceSyllabus,
                    d.ContenuSyllabus
                })
                .ToList();
        }

        private void ResetForm()
        {
            selectedId = null;
            txtSeance.Text = string.Empty;
            txtContenu.Text = string.Empty;
            txtSeance.Focus();
        }

        private bool ValidateInput(out string seance, out string contenu)
        {
            seance = (txtSeance.Text ?? string.Empty).Trim();
            contenu = (txtContenu.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(seance))
            {
                MessageBox.Show("La seance est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (seance.Length > 10)
            {
                MessageBox.Show("La seance ne doit pas depasser 10 caracteres.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(contenu))
            {
                MessageBox.Show("Le contenu est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (dgDetails.CurrentRow != null &&
                dgDetails.CurrentRow.Cells["IdDetailsSyllabus"] != null &&
                int.TryParse(dgDetails.CurrentRow.Cells["IdDetailsSyllabus"].Value?.ToString(), out id))
            {
                return true;
            }

            id = 0;
            return false;
        }

    }
}
