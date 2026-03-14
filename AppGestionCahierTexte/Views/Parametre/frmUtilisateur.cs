using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Security;
using AppGestionCahierTexte.Services;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views.Parametre
{
    public partial class frmUtilisateur : Form
    {
        private sealed class LookupItem
        {
            public int Id { get; set; }
            public string Label { get; set; }
        }

        private readonly BdCahierTexteContext db = new BdCahierTexteContext();
        private readonly UtilisateurService utilisateurService = new UtilisateurService();

        private int? selectedId;
        private const string SpecialitePlaceholder = "Selectionner une matiere";
        private const string ClassePlaceholder = "Selectionner une classe";

        public frmUtilisateur()
        {
            InitializeComponent();
            Text = "Gestion des utilisateurs";
            ControlBox = false;
            AppGestionCahierTexte.Shared.GridTheme.ApplyToAll(this);
            Load += frmUtilisateur_Load;
            Resize += (s, e) => ApplyResponsiveLayout();
        }

        private void frmUtilisateur_Load(object sender, EventArgs e)
        {
            ApplyResponsiveLayout();
            RefreshGrid();
            ResetForm();
        }

        private void ApplyResponsiveLayout()
        {
            const int margin = 20;
            const int gap = 30;
            const int topGrid = 140;

            int formWidth = Math.Max(260, Math.Min(300, (int)(ClientSize.Width * 0.22)));
            int rightLeft = margin + formWidth + gap;
            int rightWidth = ClientSize.Width - rightLeft - margin;

            if (rightWidth < 780)
            {
                rightWidth = 780;
                formWidth = Math.Max(250, ClientSize.Width - rightWidth - gap - (margin * 2));
                rightLeft = margin + formWidth + gap;
            }

            txtNom.Width = formWidth;
            txtPrenom.Width = formWidth;
            txtAdresse.Width = formWidth;
            txtEmail.Width = formWidth;
            txtTelephone.Width = formWidth;
            cbbRole.Width = formWidth;
            txtRoleDetail.Width = formWidth;
            cbbSpecialite.Width = formWidth;
            cbbClasseResponsable.Width = formWidth;
            txtIdentifiant.Width = formWidth;
            btnGenId.Width = formWidth;
            txtMotDePasse.Width = formWidth;
            lblMotDePasse.Width = formWidth;

            int actionWidth = (formWidth - 10) / 2;
            btnAdd.SetBounds(margin, btnAdd.Top, actionWidth, btnAdd.Height);
            btnEdit.SetBounds(btnAdd.Right + 10, btnEdit.Top, formWidth - actionWidth - 10, btnEdit.Height);
            btnDelete.SetBounds(margin, btnDelete.Top, actionWidth, btnDelete.Height);
            btnSelect.SetBounds(btnDelete.Right + 10, btnSelect.Top, formWidth - actionWidth - 10, btnSelect.Height);

            lblSearch.Left = rightLeft;
            txtSearch.Left = rightLeft;
            txtSearch.Width = Math.Max(380, rightWidth - 280);
            btnSearch.Left = txtSearch.Right + 10;
            btnRefresh.Left = btnSearch.Right + 10;

            dgUsers.SetBounds(rightLeft, topGrid, rightWidth, ClientSize.Height - topGrid - margin);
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

        private void cbbRole_SelectedIndexChanged(object sender, EventArgs e)
        {
            UpdateRoleLabel();
            UpdateRoleDetailEditor();
        }

        private void UpdateRoleLabel()
        {
            RoleUtilisateur role = GetSelectedRole();
            switch (role)
            {
                case RoleUtilisateur.Professeur:
                    lblRoleDetail.Text = "Specialite";
                    break;
                case RoleUtilisateur.ResponsableClasse:
                    lblRoleDetail.Text = "Matricule";
                    break;
                case RoleUtilisateur.ChefDepartement:
                    lblRoleDetail.Text = "Departement";
                    break;
                default:
                    lblRoleDetail.Text = "Detail role";
                    break;
            }
        }

        private void btnGenId_Click(object sender, EventArgs e)
        {
            txtIdentifiant.Text = utilisateurService.GenererIdentifiantDisponible(txtNom.Text, txtPrenom.Text);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput(isCreate: true, out string message))
            {
                MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string identifiant = txtIdentifiant.Text.Trim();
            if (db.Utilisateurs.Any(u => u.IdentifiantUtilisateur == identifiant))
            {
                MessageBox.Show("Cet identifiant existe deja.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            RoleUtilisateur role = GetSelectedRole();
            Utilisateur entity = BuildEntityForRole(role, GetRoleDetailInput());
            entity.NomUtilisateur = txtNom.Text.Trim();
            entity.PrenomUtilisateur = txtPrenom.Text.Trim();
            entity.AdresseUtilisateur = txtAdresse.Text.Trim();
            entity.EmailUtilisateur = txtEmail.Text.Trim();
            entity.TelephoneUtilisateur = txtTelephone.Text.Trim();
            entity.IdentifiantUtilisateur = identifiant;
            entity.MotDePasse = PasswordHasher.Hash(txtMotDePasse.Text);
            entity.IsActif = chkActif.Checked;
            entity.RoleUtilisateur = role;

            db.Utilisateurs.Add(entity);
            db.SaveChanges();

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

            if (!ValidateInput(isCreate: false, out string message))
            {
                MessageBox.Show(message, "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string identifiant = txtIdentifiant.Text.Trim();
            if (db.Utilisateurs.Any(u => u.IdUtilisateur != id && u.IdentifiantUtilisateur == identifiant))
            {
                MessageBox.Show("Cet identifiant existe deja.", "Doublon", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Utilisateur current = db.Utilisateurs.AsNoTracking().FirstOrDefault(u => u.IdUtilisateur == id);
            if (current == null)
            {
                MessageBox.Show("Utilisateur introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            RoleUtilisateur targetRole = GetSelectedRole();
            string passwordValue = string.IsNullOrWhiteSpace(txtMotDePasse.Text)
                ? current.MotDePasse
                : PasswordHasher.Hash(txtMotDePasse.Text);

            UpdateUtilisateurRawSql(id, targetRole, passwordValue);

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

            Utilisateur entity = db.Utilisateurs.Find(id);
            if (entity == null)
            {
                MessageBox.Show("Utilisateur introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            db.Utilisateurs.Remove(entity);
            db.SaveChanges();

            ResetForm();
            RefreshGrid();
        }

        private void btnSelect_Click(object sender, EventArgs e)
        {
            if (dgUsers.CurrentRow == null || dgUsers.CurrentRow.Cells["IdUtilisateur"] == null)
            {
                MessageBox.Show("Selectionnez une ligne.", "Information", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(dgUsers.CurrentRow.Cells["IdUtilisateur"].Value?.ToString(), out int id))
            {
                MessageBox.Show("Ligne invalide.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Utilisateur entity = db.Utilisateurs.AsNoTracking().FirstOrDefault(u => u.IdUtilisateur == id);
            if (entity == null)
            {
                MessageBox.Show("Utilisateur introuvable.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            selectedId = id;
            txtNom.Text = entity.NomUtilisateur ?? string.Empty;
            txtPrenom.Text = entity.PrenomUtilisateur ?? string.Empty;
            txtAdresse.Text = entity.AdresseUtilisateur ?? string.Empty;
            txtEmail.Text = entity.EmailUtilisateur ?? string.Empty;
            txtTelephone.Text = entity.TelephoneUtilisateur ?? string.Empty;
            txtIdentifiant.Text = entity.IdentifiantUtilisateur ?? string.Empty;
            txtMotDePasse.Text = string.Empty;
            chkActif.Checked = entity.IsActif;
            cbbRole.SelectedItem = ResolveRole(entity);
            SetRoleDetailValue(GetRoleDetail(entity));
            SetClasseResponsableValue(GetClasseResponsableId(entity));
            UpdateRoleLabel();
            UpdateRoleDetailEditor();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = (txtSearch.Text ?? string.Empty).Trim().ToUpperInvariant();
            List<Utilisateur> data = db.Utilisateurs.AsNoTracking().ToList();

            if (!string.IsNullOrWhiteSpace(search))
            {
                data = data.Where(u =>
                        (u.NomUtilisateur ?? string.Empty).ToUpper().Contains(search) ||
                        (u.PrenomUtilisateur ?? string.Empty).ToUpper().Contains(search) ||
                        (u.EmailUtilisateur ?? string.Empty).ToUpper().Contains(search) ||
                        (u.IdentifiantUtilisateur ?? string.Empty).ToUpper().Contains(search))
                    .ToList();
            }

            BindGrid(data);
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ResetForm();
            RefreshGrid();
        }

        private void RefreshGrid()
        {
            List<Utilisateur> data = db.Utilisateurs.AsNoTracking().OrderBy(u => u.NomUtilisateur).ThenBy(u => u.PrenomUtilisateur).ToList();
            BindGrid(data);
        }

        private void BindGrid(List<Utilisateur> users)
        {
            var classes = db.LaClasses
                .AsNoTracking()
                .ToDictionary(c => c.IdClasse, c => c.LibelleClasse);

            dgUsers.DataSource = users.Select(u => new
            {
                u.IdUtilisateur,
                u.NomUtilisateur,
                u.PrenomUtilisateur,
                u.EmailUtilisateur,
                u.TelephoneUtilisateur,
                u.IdentifiantUtilisateur,
                Role = ResolveRole(u).ToString(),
                DetailRole = GetRoleDetail(u, classes),
                Actif = u.IsActif
            }).ToList();
        }

        private void ResetForm()
        {
            selectedId = null;
            txtNom.Text = string.Empty;
            txtPrenom.Text = string.Empty;
            txtAdresse.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtTelephone.Text = string.Empty;
            txtIdentifiant.Text = string.Empty;
            txtMotDePasse.Text = string.Empty;
            txtRoleDetail.Text = string.Empty;
            LoadSpecialites();
            LoadClassesResponsable();
            chkActif.Checked = true;
            if (cbbRole.Items.Count > 0)
            {
                cbbRole.SelectedIndex = 0;
            }

            UpdateRoleLabel();
            UpdateRoleDetailEditor();
            txtNom.Focus();
        }

        private bool ValidateInput(bool isCreate, out string message)
        {
            message = string.Empty;

            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                message = "Le nom est obligatoire.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtPrenom.Text))
            {
                message = "Le prenom est obligatoire.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtEmail.Text) || !txtEmail.Text.Contains("@"))
            {
                message = "Email invalide.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtTelephone.Text))
            {
                message = "Le telephone est obligatoire.";
                return false;
            }

            if (string.IsNullOrWhiteSpace(txtIdentifiant.Text))
            {
                message = "L'identifiant est obligatoire.";
                return false;
            }

            if (isCreate && string.IsNullOrWhiteSpace(txtMotDePasse.Text))
            {
                message = "Le mot de passe est obligatoire a la creation.";
                return false;
            }

            RoleUtilisateur role = GetSelectedRole();
            if (role == RoleUtilisateur.NonDefini)
            {
                message = "Selectionnez un role.";
                return false;
            }

            string roleDetail = GetRoleDetailInput();
            if (role == RoleUtilisateur.Professeur && cbbSpecialite.Items.Count <= 1)
            {
                message = "Aucune matiere disponible. Creez d'abord une matiere.";
                return false;
            }

            if (role == RoleUtilisateur.Professeur && string.IsNullOrWhiteSpace(roleDetail))
            {
                message = "La specialite est obligatoire pour un professeur.";
                return false;
            }

            if (role == RoleUtilisateur.ResponsableClasse && string.IsNullOrWhiteSpace(roleDetail))
            {
                message = "Le matricule est obligatoire pour un responsable de classe.";
                return false;
            }

            if (role == RoleUtilisateur.ResponsableClasse && GetSelectedClasseResponsableId() <= 0)
            {
                message = "Selectionnez la classe du responsable.";
                return false;
            }

            return true;
        }

        private RoleUtilisateur GetSelectedRole()
        {
            if (cbbRole.SelectedItem is RoleUtilisateur role)
            {
                return role;
            }

            return RoleUtilisateur.NonDefini;
        }

        private Utilisateur BuildEntityForRole(RoleUtilisateur role, string detail)
        {
            switch (role)
            {
                case RoleUtilisateur.Professeur:
                    return new AppGestionCahierTexte.Models.Professeur
                    {
                        RoleUtilisateur = RoleUtilisateur.Professeur,
                        SpecialiteProfesseur = detail
                    };

                case RoleUtilisateur.ResponsableClasse:
                    return new ResponsableClasse
                    {
                        RoleUtilisateur = RoleUtilisateur.ResponsableClasse,
                        MatriculeResponsable = detail,
                        IdClasseResponsable = GetSelectedClasseResponsableId()
                    };

                case RoleUtilisateur.ChefDepartement:
                    return new ChefDepartement
                    {
                        RoleUtilisateur = RoleUtilisateur.ChefDepartement,
                        Departement = detail
                    };

                default:
                    return new Utilisateur
                    {
                        RoleUtilisateur = role
                    };
            }
        }

        private void UpdateUtilisateurRawSql(int id, RoleUtilisateur role, string passwordValue)
        {
            string detail = GetRoleDetailInput();
            string specialite = role == RoleUtilisateur.Professeur ? detail : null;
            string matricule = role == RoleUtilisateur.ResponsableClasse ? detail : null;
            string departement = role == RoleUtilisateur.ChefDepartement ? detail : null;
            int? idClasseResponsable = role == RoleUtilisateur.ResponsableClasse ? (int?)GetSelectedClasseResponsableId() : null;

            string discriminator = GetDiscriminatorForRole(role);

            string sql = @"
UPDATE Utilisateurs
SET Discriminator = @discriminator,
    NomUtilisateur = @nom,
    PrenomUtilisateur = @prenom,
    AdresseUtilisateur = @adresse,
    EmailUtilisateur = @email,
    TelephoneUtilisateur = @telephone,
    IdentifiantUtilisateur = @identifiant,
    MotDePasse = @motDePasse,
    IsActif = @isActif,
    RoleUtilisateur = @roleUtilisateur,
    SpecialiteProfesseur = @specialiteProfesseur,
    MatriculeResponsable = @matriculeResponsable,
    IdClasseResponsable = @idClasseResponsable,
    Departement = @departement
WHERE IdUtilisateur = @id";

            var parameters = new List<MySqlParameter>
            {
                new MySqlParameter("@discriminator", discriminator),
                new MySqlParameter("@nom", txtNom.Text.Trim()),
                new MySqlParameter("@prenom", txtPrenom.Text.Trim()),
                new MySqlParameter("@adresse", txtAdresse.Text.Trim()),
                new MySqlParameter("@email", txtEmail.Text.Trim()),
                new MySqlParameter("@telephone", txtTelephone.Text.Trim()),
                new MySqlParameter("@identifiant", txtIdentifiant.Text.Trim()),
                new MySqlParameter("@motDePasse", passwordValue),
                new MySqlParameter("@isActif", chkActif.Checked),
                new MySqlParameter("@roleUtilisateur", (int)role),
                new MySqlParameter("@specialiteProfesseur", (object)specialite ?? DBNull.Value),
                new MySqlParameter("@matriculeResponsable", (object)matricule ?? DBNull.Value),
                new MySqlParameter("@idClasseResponsable", (object)idClasseResponsable ?? DBNull.Value),
                new MySqlParameter("@departement", (object)departement ?? DBNull.Value),
                new MySqlParameter("@id", id)
            };

            db.Database.ExecuteSqlCommand(sql, parameters.ToArray());
        }

        private void UpdateRoleDetailEditor()
        {
            RoleUtilisateur role = GetSelectedRole();
            bool isProfesseur = role == RoleUtilisateur.Professeur;
            bool isResponsable = role == RoleUtilisateur.ResponsableClasse;

            txtRoleDetail.Visible = !isProfesseur;
            cbbSpecialite.Visible = isProfesseur;
            if (lblClasseResponsable != null) lblClasseResponsable.Visible = isResponsable;
            if (cbbClasseResponsable != null) cbbClasseResponsable.Visible = isResponsable;

            if (isProfesseur)
            {
                LoadSpecialites();
            }
        }

        private void LoadClassesResponsable(int? selectedId = null)
        {
            var items = db.LaClasses
                .AsNoTracking()
                .OrderBy(c => c.LibelleClasse)
                .Select(c => new LookupItem
                {
                    Id = c.IdClasse,
                    Label = c.LibelleClasse
                })
                .ToList();

            items.Insert(0, new LookupItem { Id = 0, Label = ClassePlaceholder });
            cbbClasseResponsable.DataSource = items;
            cbbClasseResponsable.DisplayMember = "Label";
            cbbClasseResponsable.ValueMember = "Id";

            if (selectedId.HasValue && items.Any(i => i.Id == selectedId.Value))
            {
                cbbClasseResponsable.SelectedValue = selectedId.Value;
            }
            else
            {
                cbbClasseResponsable.SelectedIndex = 0;
            }
        }

        private void LoadSpecialites(string selectedValue = null)
        {
            List<string> matieres = db.Matieres
                .AsNoTracking()
                .Select(m => m.LibelleMatire)
                .Where(m => m != null && m.Trim() != string.Empty)
                .Distinct()
                .OrderBy(m => m)
                .ToList();

            matieres.Insert(0, SpecialitePlaceholder);

            string currentSelection = (selectedValue ?? string.Empty).Trim();
            if (!string.IsNullOrWhiteSpace(currentSelection) &&
                !string.Equals(currentSelection, SpecialitePlaceholder, StringComparison.OrdinalIgnoreCase) &&
                !matieres.Any(m => string.Equals(m, currentSelection, StringComparison.OrdinalIgnoreCase)))
            {
                matieres.Add(currentSelection);
            }

            cbbSpecialite.DataSource = matieres;

            if (!string.IsNullOrWhiteSpace(currentSelection))
            {
                string matched = matieres.FirstOrDefault(m => string.Equals(m, currentSelection, StringComparison.OrdinalIgnoreCase));
                cbbSpecialite.SelectedItem = matched ?? SpecialitePlaceholder;
            }
            else
            {
                cbbSpecialite.SelectedIndex = 0;
            }
        }

        private string GetRoleDetailInput()
        {
            if (GetSelectedRole() == RoleUtilisateur.Professeur)
            {
                string selected = (cbbSpecialite.SelectedItem?.ToString() ?? string.Empty).Trim();
                if (string.Equals(selected, SpecialitePlaceholder, StringComparison.OrdinalIgnoreCase))
                {
                    return string.Empty;
                }

                return selected;
            }

            return (txtRoleDetail.Text ?? string.Empty).Trim();
        }

        private void SetRoleDetailValue(string value)
        {
            string detail = (value ?? string.Empty).Trim();

            if (GetSelectedRole() == RoleUtilisateur.Professeur)
            {
                LoadSpecialites(detail);
                return;
            }

            txtRoleDetail.Text = detail;
        }

        private static string GetDiscriminatorForRole(RoleUtilisateur role)
        {
            switch (role)
            {
                case RoleUtilisateur.Professeur:
                    return nameof(AppGestionCahierTexte.Models.Professeur);
                case RoleUtilisateur.ResponsableClasse:
                    return nameof(ResponsableClasse);
                case RoleUtilisateur.ChefDepartement:
                    return nameof(ChefDepartement);
                default:
                    return nameof(Utilisateur);
            }
        }

        private static RoleUtilisateur ResolveRole(Utilisateur user)
        {
            if (user.RoleUtilisateur != RoleUtilisateur.NonDefini)
            {
                return user.RoleUtilisateur;
            }

            if (user is ChefDepartement)
            {
                return RoleUtilisateur.ChefDepartement;
            }

            if (user is ResponsableClasse)
            {
                return RoleUtilisateur.ResponsableClasse;
            }

            if (user is AppGestionCahierTexte.Models.Professeur)
            {
                return RoleUtilisateur.Professeur;
            }

            return RoleUtilisateur.NonDefini;
        }

        private static string GetRoleDetail(Utilisateur user, System.Collections.Generic.IReadOnlyDictionary<int, string> classes = null)
        {
            if (user is AppGestionCahierTexte.Models.Professeur professeur)
            {
                return professeur.SpecialiteProfesseur ?? string.Empty;
            }

            if (user is ResponsableClasse responsable)
            {
                string libelleClasse = string.Empty;
                if (classes != null && responsable.IdClasseResponsable.HasValue)
                {
                    classes.TryGetValue(responsable.IdClasseResponsable.Value, out libelleClasse);
                }

                if (!string.IsNullOrWhiteSpace(libelleClasse))
                {
                    return $"{responsable.MatriculeResponsable} | {libelleClasse}";
                }

                return responsable.MatriculeResponsable ?? string.Empty;
            }

            if (user is ChefDepartement chef)
            {
                return chef.Departement ?? string.Empty;
            }

            return string.Empty;
        }

        private int GetSelectedClasseResponsableId()
        {
            if (cbbClasseResponsable?.SelectedValue == null)
            {
                return 0;
            }

            return int.TryParse(cbbClasseResponsable.SelectedValue.ToString(), out int idClasse) ? idClasse : 0;
        }

        private void SetClasseResponsableValue(int? idClasse)
        {
            LoadClassesResponsable(idClasse);
        }

        private static int? GetClasseResponsableId(Utilisateur user)
        {
            if (user is ResponsableClasse responsable)
            {
                return responsable.IdClasseResponsable;
            }

            return null;
        }

        private bool TryGetSelectedId(out int id)
        {
            if (selectedId.HasValue)
            {
                id = selectedId.Value;
                return true;
            }

            if (dgUsers.CurrentRow != null &&
                dgUsers.CurrentRow.Cells["IdUtilisateur"] != null &&
                int.TryParse(dgUsers.CurrentRow.Cells["IdUtilisateur"].Value?.ToString(), out id))
            {
                return true;
            }

            id = 0;
            return false;
        }
    }
}
