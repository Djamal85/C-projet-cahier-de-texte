using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Shared;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Professeur
{
    public partial class frmSyllabusProfesseur : Form
    {
        private readonly BdCahierTexteContext db = new BdCahierTexteContext();
        private readonly RoleUtilisateur _roleActuel;
        private readonly int _idUtilisateurConnecte;
        private int? selectedId;
        private bool _isLoadingOptions;
        private int _idMatiereAssignee;

        public frmSyllabusProfesseur(RoleUtilisateur roleActuel = RoleUtilisateur.Professeur, int idUtilisateurConnecte = 0)
        {
            _roleActuel = roleActuel;
            _idUtilisateurConnecte = idUtilisateurConnecte;
            InitializeComponent();
            Text = _roleActuel == RoleUtilisateur.ChefDepartement ? "Gestion des syllabus" : "Mon syllabus";
            ControlBox = false;
            GridTheme.ApplyToAll(this);
            Load += frmSyllabusProfesseur_Load;
            Resize += (s, e) => ApplyResponsiveLayout();
        }

        private void frmSyllabusProfesseur_Load(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            LoadSelectors();
            RefreshGrid();
            ResetForm();
        }

        private void ApplyResponsiveLayout()
        {
            const int margin = 20;
            const int gap = 30;
            const int topGrid = 140;

            int formWidth = Math.Max(320, Math.Min(360, (int)(ClientSize.Width * 0.24)));
            int rightLeft = margin + formWidth + gap;
            int rightWidth = ClientSize.Width - rightLeft - margin;

            if (rightWidth < 760)
            {
                rightWidth = 760;
                formWidth = Math.Max(300, ClientSize.Width - rightWidth - gap - (margin * 2));
                rightLeft = margin + formWidth + gap;
            }

            cbbProfesseur.Width = formWidth;
            cbbMatiere.Width = formWidth;
            cbbNiveau.Width = formWidth;
            txtLibelle.Width = formWidth;
            txtDescription.Width = formWidth;
            nudVolume.Width = formWidth;
            btnSelect.Width = formWidth;
            btnDetails.Width = formWidth;

            int actionWidth = (formWidth - 20) / 3;
            btnAdd.SetBounds(margin, btnAdd.Top, actionWidth, btnAdd.Height);
            btnEdit.SetBounds(btnAdd.Right + 10, btnEdit.Top, actionWidth, btnEdit.Height);
            btnDelete.SetBounds(btnEdit.Right + 10, btnDelete.Top, formWidth - btnAdd.Width - btnEdit.Width - 20, btnDelete.Height);

            lblSearch.Left = rightLeft;
            txtSearch.Left = rightLeft;
            txtSearch.Width = Math.Max(360, rightWidth - 230);
            btnSearch.Left = txtSearch.Right + 10;
            btnRefresh.Left = btnSearch.Right + 10;

            dgSyllabus.SetBounds(rightLeft, topGrid, rightWidth, ClientSize.Height - topGrid - margin);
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
            if (!ValidateInput(out string libelle, out string description, out string niveau, out int idClasse, out int idProfesseur, out int idMatiere))
            {
                return;
            }

            db.Syllabus.Add(new Syllabus
            {
                LibelleSyllabus = libelle,
                DescriptionSyllabus = description,
                VolumeHoraireSyllabus = (int)nudVolume.Value,
                NiveauSyllabus = niveau,
                IdClasse = idClasse,
                IdProfesseur = idProfesseur,
                IdMatiere = idMatiere
            });
            db.SaveChanges();
            ResetForm();
            RefreshGrid();
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez un syllabus a modifier.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!ValidateInput(out string libelle, out string description, out string niveau, out int idClasse, out int idProfesseur, out int idMatiere))
            {
                return;
            }

            Syllabus item = db.Syllabus.Find(id);
            if (item == null || !CanManageSyllabus(item))
            {
                MessageBox.Show("Syllabus introuvable ou non autorise.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            item.LibelleSyllabus = libelle;
            item.DescriptionSyllabus = description;
            item.VolumeHoraireSyllabus = (int)nudVolume.Value;
            item.NiveauSyllabus = niveau;
            item.IdClasse = idClasse;
            item.IdProfesseur = idProfesseur;
            item.IdMatiere = idMatiere;
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez un syllabus a supprimer.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (MessageBox.Show("Confirmer la suppression ?", "Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            Syllabus item = db.Syllabus.Find(id);
            if (item == null || !CanManageSyllabus(item))
            {
                MessageBox.Show("Syllabus introuvable ou non autorise.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.Syllabus.Remove(item);
            db.SaveChanges();
            ResetForm();
            RefreshGrid();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgSyllabus.CurrentRow == null || dgSyllabus.CurrentRow.Cells["SyllabusId"] == null)
            {
                MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgSyllabus.CurrentRow.Cells["SyllabusId"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Ligne invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Syllabus item = db.Syllabus.AsNoTracking().FirstOrDefault(s => s.SyllabusId == id);
            if (item == null || !CanManageSyllabus(item))
            {
                MessageBox.Show("Syllabus introuvable ou non autorise.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedId = id;
            txtLibelle.Text = item.LibelleSyllabus;
            txtDescription.Text = item.DescriptionSyllabus;
            nudVolume.Value = item.VolumeHoraireSyllabus.HasValue ? item.VolumeHoraireSyllabus.Value : 1;

            LoadSelectors(item.IdProfesseur, item.IdClasse, item.IdMatiere);
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = (txtSearch.Text ?? string.Empty).Trim().ToUpperInvariant();
            var query = ApplyCurrentScope(db.Syllabus.AsNoTracking().AsQueryable())
                .Include(s => s.Professeur)
                .Include(s => s.Matiere)
                .Include(s => s.Classe);

            var data = query.ToList();
            if (!string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(s =>
                        (s.LibelleSyllabus ?? string.Empty).ToUpperInvariant().Contains(search) ||
                        (s.NiveauSyllabus ?? string.Empty).ToUpperInvariant().Contains(search) ||
                        (s.DescriptionSyllabus ?? string.Empty).ToUpperInvariant().Contains(search) ||
                        (s.Matiere != null ? s.Matiere.LibelleMatire : string.Empty).ToUpperInvariant().Contains(search))
                    .ToList();
            }

            BindGrid(data);
        }

        private void btnDetails_Click(object sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id))
            {
                MessageBox.Show("Selectionnez un syllabus.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string libelle = txtLibelle.Text;
            if (string.IsNullOrWhiteSpace(libelle))
            {
                libelle = db.Syllabus.AsNoTracking()
                    .Where(s => s.SyllabusId == id)
                    .Select(s => s.LibelleSyllabus)
                    .FirstOrDefault() ?? $"#{id}";
            }

            using (var f = new frmSyllabusDetailsProfesseur(id, libelle))
            {
                f.StartPosition = FormStartPosition.CenterParent;
                f.ShowDialog(this);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ResetForm();
            RefreshGrid();
        }

        private void cbbProfesseur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingOptions)
            {
                return;
            }

            LoadMatieres(null);
        }

        private void cbbNiveau_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingOptions)
            {
                return;
            }

            LoadMatieres(null);
        }

        private void RefreshGrid()
        {
            var data = ApplyCurrentScope(db.Syllabus.AsNoTracking().AsQueryable())
                .Include(s => s.Professeur)
                .Include(s => s.Matiere)
                .Include(s => s.Classe)
                .OrderBy(s => s.LibelleSyllabus)
                .ToList();

            BindGrid(data);
        }

        private void BindGrid(System.Collections.Generic.List<Syllabus> data)
        {
            dgSyllabus.DataSource = data.Select(s => new
            {
                s.SyllabusId,
                s.LibelleSyllabus,
                s.DescriptionSyllabus,
                s.VolumeHoraireSyllabus,
                Classe = s.Classe != null ? s.Classe.LibelleClasse : s.NiveauSyllabus,
                Matiere = s.Matiere != null ? s.Matiere.LibelleMatire : string.Empty,
                Professeur = s.Professeur != null ? (s.Professeur.PrenomUtilisateur + " " + s.Professeur.NomUtilisateur).Trim() : string.Empty
            }).ToList();
        }

        private void ResetForm()
        {
            selectedId = null;
            txtLibelle.Text = string.Empty;
            txtDescription.Text = string.Empty;
            nudVolume.Value = 30;
            LoadSelectors();
            txtLibelle.Focus();
        }

        private bool ValidateInput(out string libelle, out string description, out string niveau, out int idClasse, out int idProfesseur, out int idMatiere)
        {
            libelle = (txtLibelle.Text ?? string.Empty).Trim();
            description = (txtDescription.Text ?? string.Empty).Trim();
            idClasse = GetSelectedId(cbbNiveau);
            idProfesseur = GetSelectedId(cbbProfesseur);
            idMatiere = GetSelectedId(cbbMatiere);
            niveau = GetSelectedLabel(cbbNiveau);

            if (_roleActuel == RoleUtilisateur.Professeur && _idUtilisateurConnecte > 0)
            {
                idProfesseur = _idUtilisateurConnecte;
            }

            if (idMatiere <= 0 && _idMatiereAssignee > 0)
            {
                idMatiere = _idMatiereAssignee;
            }

            if (string.IsNullOrWhiteSpace(libelle))
            {
                MessageBox.Show("Le libelle est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (string.IsNullOrWhiteSpace(description))
            {
                MessageBox.Show("La description est obligatoire.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (idClasse <= 0 || string.IsNullOrWhiteSpace(niveau))
            {
                MessageBox.Show("Selectionnez une classe.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (idProfesseur <= 0)
            {
                MessageBox.Show("Selectionnez un professeur.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (idMatiere <= 0)
            {
                MessageBox.Show("Selectionnez une matiere.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private void LoadSelectors(int? selectedProfesseurId = null, int? selectedClasseId = null, int? selectedMatiereId = null)
        {
            _isLoadingOptions = true;
            try
            {
                LoadProfesseurs(selectedProfesseurId);
                LoadClasses(selectedClasseId);
                LoadMatieres(selectedMatiereId);
            }
            finally
            {
                _isLoadingOptions = false;
            }
        }

        private void LoadProfesseurs(int? selectedProfesseurId = null)
        {
            var items = db.Utilisateurs
                .AsNoTracking()
                .Where(u => u.RoleUtilisateur == RoleUtilisateur.Professeur && u.IsActif)
                .OrderBy(u => u.NomUtilisateur)
                .ThenBy(u => u.PrenomUtilisateur)
                .Select(u => new
                {
                    Id = u.IdUtilisateur,
                    Label = (u.PrenomUtilisateur + " " + u.NomUtilisateur).Trim()
                })
                .ToList();

            items.Insert(0, new { Id = 0, Label = "Selectionner un professeur" });
            cbbProfesseur.DataSource = items;
            cbbProfesseur.DisplayMember = "Label";
            cbbProfesseur.ValueMember = "Id";

            int idAAppliquer = selectedProfesseurId ?? (_roleActuel == RoleUtilisateur.Professeur ? _idUtilisateurConnecte : 0);
            if (idAAppliquer > 0 && items.Any(i => i.Id == idAAppliquer))
            {
                cbbProfesseur.SelectedValue = idAAppliquer;
            }
            else
            {
                cbbProfesseur.SelectedIndex = 0;
            }

            cbbProfesseur.Enabled = _roleActuel == RoleUtilisateur.ChefDepartement;
        }

        private void LoadClasses(int? selectedClasseId = null)
        {
            var items = db.LaClasses
                .AsNoTracking()
                .OrderBy(c => c.LibelleClasse)
                .Select(c => new
                {
                    Id = c.IdClasse,
                    Label = c.LibelleClasse
                })
                .ToList();

            items.Insert(0, new { Id = 0, Label = "Selectionner une classe" });
            cbbNiveau.DataSource = items;
            cbbNiveau.DisplayMember = "Label";
            cbbNiveau.ValueMember = "Id";

            if (selectedClasseId.HasValue && items.Any(i => i.Id == selectedClasseId.Value))
            {
                cbbNiveau.SelectedValue = selectedClasseId.Value;
            }
            else
            {
                cbbNiveau.SelectedIndex = 0;
            }
        }

        private void LoadMatieres(int? selectedMatiereId = null)
        {
            _idMatiereAssignee = 0;

            int idProfesseur = GetSelectedId(cbbProfesseur);
            int idClasse = GetSelectedId(cbbNiveau);
            int idMatiereProf = ResolveAssignedMatiereForProfesseur(idProfesseur);

            if (idMatiereProf > 0)
            {
                _idMatiereAssignee = idMatiereProf;
                var assigned = db.Matieres
                    .AsNoTracking()
                    .Where(m => m.IdMatiere == idMatiereProf)
                    .Select(m => new
                    {
                        Id = m.IdMatiere,
                        Label = m.LibelleMatire
                    })
                    .ToList();

                cbbMatiere.DataSource = assigned;
                cbbMatiere.DisplayMember = "Label";
                cbbMatiere.ValueMember = "Id";
                cbbMatiere.SelectedValue = idMatiereProf;
                cbbMatiere.Enabled = false;
                return;
            }

            var query = db.Matieres.AsNoTracking().AsQueryable();
            if (idClasse > 0)
            {
                string niveau = db.LaClasses.AsNoTracking()
                    .Where(c => c.IdClasse == idClasse)
                    .Select(c => c.LibelleClasse)
                    .FirstOrDefault();

                if (!string.IsNullOrWhiteSpace(niveau))
                {
                    query = query.Where(m => m.Niveau == niveau);
                }
            }

            var items = query
                .OrderBy(m => m.LibelleMatire)
                .Select(m => new
                {
                    Id = m.IdMatiere,
                    Label = m.LibelleMatire
                })
                .ToList();

            items.Insert(0, new { Id = 0, Label = "Selectionner une matiere" });
            cbbMatiere.DataSource = items;
            cbbMatiere.DisplayMember = "Label";
            cbbMatiere.ValueMember = "Id";
            cbbMatiere.Enabled = true;

            if (selectedMatiereId.HasValue && items.Any(i => i.Id == selectedMatiereId.Value))
            {
                cbbMatiere.SelectedValue = selectedMatiereId.Value;
            }
            else
            {
                cbbMatiere.SelectedIndex = 0;
            }
        }

        private int ResolveAssignedMatiereForProfesseur(int idProfesseur)
        {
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

            string libelle = specialite.Trim();
            Matiere matiere = db.Matieres
                .AsNoTracking()
                .FirstOrDefault(m => m.LibelleMatire == libelle);

            if (matiere != null)
            {
                return matiere.IdMatiere;
            }

            string upper = libelle.ToUpperInvariant();
            return db.Matieres
                .AsNoTracking()
                .ToList()
                .Where(m => (m.LibelleMatire ?? string.Empty).ToUpperInvariant() == upper)
                .Select(m => m.IdMatiere)
                .FirstOrDefault();
        }

        private IQueryable<Syllabus> ApplyCurrentScope(IQueryable<Syllabus> query)
        {
            return AccessScopeService.ApplySyllabusScope(db, query, _roleActuel, _idUtilisateurConnecte);
        }

        private bool CanManageSyllabus(Syllabus item)
        {
            if (item == null)
            {
                return false;
            }

            if (_roleActuel == RoleUtilisateur.ChefDepartement)
            {
                return true;
            }

            return item.IdProfesseur == _idUtilisateurConnecte;
        }

        private static int GetSelectedId(ComboBox comboBox)
        {
            if (comboBox?.SelectedValue == null)
            {
                return 0;
            }

            return int.TryParse(comboBox.SelectedValue.ToString(), out int id) ? id : 0;
        }

        private static string GetSelectedLabel(ComboBox comboBox)
        {
            if (comboBox?.SelectedItem == null)
            {
                return string.Empty;
            }

            var property = comboBox.SelectedItem.GetType().GetProperty("Label");
            return property != null ? (property.GetValue(comboBox.SelectedItem)?.ToString() ?? string.Empty) : comboBox.SelectedItem.ToString();
        }

        private bool TryGetSelectedId(out int id)
        {
            if (selectedId.HasValue)
            {
                id = selectedId.Value;
                return true;
            }

            if (dgSyllabus.CurrentRow != null &&
                dgSyllabus.CurrentRow.Cells["SyllabusId"] != null &&
                int.TryParse(dgSyllabus.CurrentRow.Cells["SyllabusId"].Value?.ToString(), out id))
            {
                return true;
            }

            id = 0;
            return false;
        }
    }
}
