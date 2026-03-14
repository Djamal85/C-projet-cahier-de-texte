using AppGestionCahierTexte.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Diagnostics;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Parametre
{
    public partial class frmClasse : Form
    {
        private sealed class AnneeLookupRow
        {
            public int IdAnneeAcademique { get; set; }
            public int ValueAnneeAcademique { get; set; }
            public string LibelleAnneeAcademique { get; set; }
        }

        private readonly BdCahierTexteContext db = new BdCahierTexteContext();

        private int? selectedId;

        public frmClasse()
        {
            InitializeComponent();
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);
        }

        private void frmClasse_Load(object sender, EventArgs e)
        {
            NormalizeClasseAnneeReferences();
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
            if (!ValidateInput(out string libelle, out int annee))
            {
                return;
            }

            bool doublon = db.LaClasses.Any(c => c.LibelleClasse.ToUpper() == libelle.ToUpper() && c.IdAnneeAcademique == annee);
            if (doublon)
            {
                MessageBox.Show("Cette classe existe deja pour cette annee.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            db.LaClasses.Add(new LaClasse
            {
                LibelleClasse = libelle,
                IdAnneeAcademique = annee
            });
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            btnAdd_Click(sender, e);
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une classe a modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(out string libelle, out int annee))
            {
                return;
            }

            bool doublon = db.LaClasses.Any(c => c.IdClasse != id && c.LibelleClasse.ToUpper() == libelle.ToUpper() && c.IdAnneeAcademique == annee);
            if (doublon)
            {
                MessageBox.Show("Une classe identique existe deja pour cette annee.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            LaClasse item = db.LaClasses.Find(id);
            if (item == null)
            {
                MessageBox.Show("Classe introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            item.LibelleClasse = libelle;
            item.IdAnneeAcademique = annee;
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez une classe a supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Confirmer la suppression ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            LaClasse item = db.LaClasses.Find(id);
            if (item == null)
            {
                MessageBox.Show("Classe introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.LaClasses.Remove(item);
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgClasses.CurrentRow == null || dgClasses.CurrentRow.Cells["IdClasse"] == null)
            {
                MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgClasses.CurrentRow.Cells["IdClasse"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Ligne invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            LaClasse item = db.LaClasses.AsNoTracking().FirstOrDefault(c => c.IdClasse == id);
            if (item == null)
            {
                MessageBox.Show("Classe introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedId = id;
            txtLibelleClasse.Text = item.LibelleClasse ?? string.Empty;
            cbbAnneeClasse.SelectedValue = item.IdAnneeAcademique.ToString();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchClasse = (txtSearchClasse.Text ?? string.Empty).Trim().ToUpperInvariant();
            int searchAnnee = (int)nudSearchAnnee.Value;

            List<AnneeLookupRow> annees = GetAnneeLookupRows();
            Dictionary<int, string> labelsById = BuildAnneeLabelsById(annees);
            Dictionary<int, string> labelsByValue = BuildAnneeLabelsByValue(annees);

            var query = db.LaClasses.AsNoTracking().AsQueryable();
            if (!string.IsNullOrWhiteSpace(searchClasse))
            {
                query = query.Where(c => c.LibelleClasse.ToUpper().Contains(searchClasse));
            }

            if (searchAnnee > 0)
            {
                var matchedIds = annees
                    .Where(a => a.ValueAnneeAcademique == searchAnnee)
                    .Select(a => a.IdAnneeAcademique)
                    .ToList();

                query = query.Where(c => c.IdAnneeAcademique == searchAnnee || matchedIds.Contains(c.IdAnneeAcademique));
            }

            dgClasses.DataSource = query
                .OrderBy(c => c.IdClasse)
                .ToList()
                .Select(c => new
                {
                    c.IdClasse,
                    c.LibelleClasse,
                    AnneeAcademique = ResolveAnneeLabel(c.IdAnneeAcademique, labelsById, labelsByValue)
                })
                .ToList();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearchClasse.Text = string.Empty;
            nudSearchAnnee.Value = 0;
            ResetForm();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            List<AnneeLookupRow> annees = GetAnneeLookupRows();
            Dictionary<int, string> labelsById = BuildAnneeLabelsById(annees);
            Dictionary<int, string> labelsByValue = BuildAnneeLabelsByValue(annees);

            dgClasses.DataSource = db.LaClasses
                .AsNoTracking()
                .OrderBy(c => c.IdClasse)
                .ToList()
                .Select(c => new
                {
                    c.IdClasse,
                    c.LibelleClasse,
                    AnneeAcademique = ResolveAnneeLabel(c.IdAnneeAcademique, labelsById, labelsByValue)
                })
                .ToList();

            LoadAnneeOptions();
        }

        private void LoadAnneeOptions()
        {
            var items = GetAnneeLookupRows()
                .OrderByDescending(a => a.ValueAnneeAcademique)
                .Select(a => new ListItem
                {
                    Value = a.IdAnneeAcademique.ToString(),
                    Text = !string.IsNullOrWhiteSpace(a.LibelleAnneeAcademique)
                        ? a.LibelleAnneeAcademique
                        : a.ValueAnneeAcademique.ToString()
                })
                .ToList();

            items.Insert(0, new ListItem
            {
                Value = string.Empty,
                Text = "Selectionner"
            });

            cbbAnneeClasse.DataSource = items;
            cbbAnneeClasse.DisplayMember = "Text";
            cbbAnneeClasse.ValueMember = "Value";
            cbbAnneeClasse.SelectedIndex = 0;
        }

        private void ResetForm()
        {
            selectedId = null;
            txtLibelleClasse.Text = string.Empty;
            LoadAnneeOptions();
            txtLibelleClasse.Focus();
        }

        private bool ValidateInput(out string libelle, out int annee)
        {
            libelle = (txtLibelleClasse.Text ?? string.Empty).Trim();
            annee = 0;

            if (string.IsNullOrWhiteSpace(libelle))
            {
                MessageBox.Show("Le libelle est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            object selectedValue = cbbAnneeClasse.SelectedValue;
            if (selectedValue == null || !int.TryParse(selectedValue.ToString(), out annee))
            {
                MessageBox.Show("Selectionnez une annee academique valide.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

            if (dgClasses.CurrentRow != null &&
                dgClasses.CurrentRow.Cells["IdClasse"] != null &&
                int.TryParse(dgClasses.CurrentRow.Cells["IdClasse"].Value?.ToString(), out id))
            {
                return true;
            }

            id = 0;
            return false;
        }

        private void NormalizeClasseAnneeReferences()
        {
            try
            {
                List<AnneeLookupRow> annees = GetAnneeLookupRows();
                if (!annees.Any())
                {
                    return;
                }

                var validIds = new HashSet<int>(annees.Select(a => a.IdAnneeAcademique));
                var idByValue = annees
                    .GroupBy(a => a.ValueAnneeAcademique)
                    .ToDictionary(g => g.Key, g => g.OrderByDescending(x => x.IdAnneeAcademique).First().IdAnneeAcademique);

                List<LaClasse> classes = db.LaClasses.ToList();
                bool hasChanges = false;

                foreach (LaClasse classe in classes)
                {
                    if (validIds.Contains(classe.IdAnneeAcademique))
                    {
                        continue;
                    }

                    if (!idByValue.TryGetValue(classe.IdAnneeAcademique, out int newId))
                    {
                        continue;
                    }

                    classe.IdAnneeAcademique = newId;
                    hasChanges = true;
                }

                if (hasChanges)
                {
                    db.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine("NormalizeClasseAnneeReferences error: " + ex);
            }
        }

        private static string ResolveAnneeLabel(
            int idAnneeAcademique,
            IDictionary<int, string> labelsById,
            IDictionary<int, string> labelsByValue)
        {
            if (labelsById.TryGetValue(idAnneeAcademique, out string labelById))
            {
                return labelById;
            }

            if (labelsByValue.TryGetValue(idAnneeAcademique, out string labelByValue))
            {
                return labelByValue;
            }

            return string.Empty;
        }

        private static Dictionary<int, string> BuildAnneeLabelsById(IEnumerable<AnneeLookupRow> annees)
        {
            return annees
                .GroupBy(a => a.IdAnneeAcademique)
                .ToDictionary(g => g.Key, g => g.First().LibelleAnneeAcademique ?? string.Empty);
        }

        private static Dictionary<int, string> BuildAnneeLabelsByValue(IEnumerable<AnneeLookupRow> annees)
        {
            return annees
                .GroupBy(a => a.ValueAnneeAcademique)
                .ToDictionary(g => g.Key, g => g.First().LibelleAnneeAcademique ?? string.Empty);
        }

        private List<AnneeLookupRow> GetAnneeLookupRows()
        {
            const string sql = @"
SELECT
    CAST(`IdAnneeAcademique` AS SIGNED) AS IdAnneeAcademique,
    CAST(`ValueAnneeAcademique` AS SIGNED) AS ValueAnneeAcademique,
    CAST(`LibelleAnneeAcademique` AS CHAR(50)) AS LibelleAnneeAcademique
FROM `AnneeAcademiques`;";

            return db.Database.SqlQuery<AnneeLookupRow>(sql).ToList();
        }
    }
}
