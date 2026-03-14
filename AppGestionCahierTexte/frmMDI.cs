using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Views.Chef;
using AppGestionCahierTexte.Views;
using AppGestionCahierTexte.Views.Parametre;
using AppGestionCahierTexte.Views.Professeur;
using AppGestionCahierTexte.Views.Responsable;
using AppGestionCahierTexte.Shared;
using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace AppGestionCahierTexte
{
    public partial class frmMDI : Form
    {
        private readonly Utilisateur _utilisateurConnecte;
        private RoleUtilisateur _roleActuel = RoleUtilisateur.NonDefini;

        public frmMDI() : this(null)
        {
        }

        public frmMDI(Utilisateur utilisateurConnecte)
        {
            InitializeComponent();
            _utilisateurConnecte = utilisateurConnecte;
            ApplyShellTheme();
        }

        private void ApplyShellTheme()
        {
            menuStrip1.RenderMode = ToolStripRenderMode.Professional;
            menuStrip1.Renderer = new ToolStripProfessionalRenderer(new NavigationColorTable());

            var dropDownItems = new ToolStripItem[]
            {
                seDeconnecterToolStripMenuItem,
                quitterToolStripMenuItem,
                matiereToolStripMenuItem,
                classeToolStripMenuItem,
                anneeAcademiqueToolStripMenuItem,
                utilisateursToolStripMenuItem
            };

            foreach (ToolStripItem item in dropDownItems)
            {
                item.BackColor = Color.White;
                item.ForeColor = Color.FromArgb(32, 45, 68);
            }
        }

        private void matiereToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(new frmMatiere());
        }

        private void classeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(new frmClasse());
        }

        private void anneeAcademiqueToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(new frmAnneeAcademique());
        }

        private void utilisateursToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ShowChildForm(new frmUtilisateur());
        }

        private void seDeconnecterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var f = new frmConnexion();
            f.Show();
            Close();
        }

        private void quitterToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void fermer()
        {
            foreach (Form chform in MdiChildren)
            {
                chform.Close();
            }
        }

        private void ShowChildForm(Form form)
        {
            fermer();

            form.MdiParent = this;
            form.ControlBox = false;
            form.MinimizeBox = false;
            form.MaximizeBox = false;
            form.ShowIcon = false;
            form.ShowInTaskbar = false;
            form.WindowState = FormWindowState.Maximized;
            form.Show();
        }

        private void frmMDI_Load(object sender, EventArgs e)
        {
            Computer myComputer = new Computer();
            Width = myComputer.Screen.Bounds.Width;
            Height = myComputer.Screen.Bounds.Height;
            Location = new Point(0, 0);
            ApplyMdiClientTheme();

            AppliquerPermissionsRole();
            OuvrirAccueilRole();
        }

        private void ApplyMdiClientTheme()
        {
            var mdiClient = Controls.OfType<MdiClient>().FirstOrDefault();
            if (mdiClient != null)
            {
                mdiClient.BackColor = Color.FromArgb(238, 242, 248);
            }
        }

        private void AppliquerPermissionsRole()
        {
            if (_utilisateurConnecte == null)
            {
                _roleActuel = RoleUtilisateur.NonDefini;
                parametreToolStripMenuItem.Visible = false;
                Text = "Gestion Cahier de texte";
                return;
            }

            _roleActuel = ObtenirRoleEffectif(_utilisateurConnecte);
            bool peutGererParametres = RolePermissions.CanAccess(_roleActuel, AppFeature.GererParametres);

            parametreToolStripMenuItem.Visible = peutGererParametres;
            Text = $"Gestion Cahier de texte - {_utilisateurConnecte.PrenomUtilisateur} {_utilisateurConnecte.NomUtilisateur} ({_roleActuel})";
        }

        private void OuvrirAccueilRole()
        {
            fermer();

            string message = BuildAccueilMessage();
            List<frmAccueilRole.DashboardAction> actions = BuildDashboardActions();

            var home = new frmAccueilRole(_roleActuel, message, actions);
            ShowChildForm(home);
        }

        public void OuvrirTableauDeBord()
        {
            OuvrirAccueilRole();
        }

        private List<frmAccueilRole.DashboardAction> BuildDashboardActions()
        {
            var actions = new List<frmAccueilRole.DashboardAction>();

            if (_roleActuel == RoleUtilisateur.Professeur)
            {
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Mon syllabus", Execute = OuvrirSyllabusProfesseur });
            }

            if (_roleActuel == RoleUtilisateur.ChefDepartement && RolePermissions.CanAccess(_roleActuel, AppFeature.GererSyllabus))
            {
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Mon syllabus", Execute = OuvrirSyllabusProfesseur });
            }

            if (_roleActuel == RoleUtilisateur.Professeur)
            {
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Mon cahier de texte", Execute = OuvrirCahierProfesseur });
            }

            if (_roleActuel == RoleUtilisateur.ResponsableClasse)
            {
                actions.Add(new frmAccueilRole.DashboardAction
                {
                    Label = "Saisir cahier de texte",
                    Execute = OuvrirCahierResponsable
                });
                actions.Add(new frmAccueilRole.DashboardAction
                {
                    Label = "Controle cahier",
                    Execute = OuvrirValidationCahierResponsable
                });
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Consultation cahier", Execute = OuvrirConsultationRole });
            }

            if (_roleActuel == RoleUtilisateur.ChefDepartement)
            {
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Validation finale cahier", Execute = OuvrirValidationCahierChef });
            }

            if (RolePermissions.CanAccess(_roleActuel, AppFeature.GererUtilisateurs))
            {
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Utilisateurs", Execute = OuvrirUtilisateurs });
            }

            if (RolePermissions.CanAccess(_roleActuel, AppFeature.GererParametres))
            {
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Annees academiques", Execute = OuvrirAnnee });
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Classes", Execute = OuvrirClasse });
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Matieres", Execute = OuvrirMatiere });
            }

            if (RolePermissions.CanAccess(_roleActuel, AppFeature.ConsulterCahier))
            {
                actions.Add(new frmAccueilRole.DashboardAction { Label = "Consultation cahier", Execute = OuvrirConsultationRole });
            }

            return actions;
        }

        private void OuvrirSyllabusProfesseur()
        {
            ShowChildForm(new frmSyllabusProfesseur(_roleActuel, _utilisateurConnecte?.IdUtilisateur ?? 0));
        }

        private void OuvrirCahierProfesseur()
        {
            int idProfesseur = _utilisateurConnecte?.IdUtilisateur ?? 0;
            ShowChildForm(new frmCahierTexteProfesseur(idProfesseur));
        }

        private void OuvrirCahierResponsable()
        {
            int idResponsable = _utilisateurConnecte?.IdUtilisateur ?? 0;
            ShowChildForm(new frmCahierTexteProfesseur(0, idResponsable));
        }

        private void OuvrirConsultationRole()
        {
            ShowChildForm(new frmConsultationRole(_roleActuel, _utilisateurConnecte?.IdUtilisateur ?? 0));
        }

        private void OuvrirValidationCahierResponsable()
        {
            int idResponsable = _utilisateurConnecte?.IdUtilisateur ?? 0;
            ShowChildForm(new frmValidationCahierResponsable(idResponsable));
        }

        private void OuvrirValidationCahierChef()
        {
            ShowChildForm(new frmValidationCahierChef(_utilisateurConnecte?.IdUtilisateur ?? 0));
        }

        private void OuvrirUtilisateurs()
        {
            ShowChildForm(new frmUtilisateur());
        }

        private void OuvrirAnnee()
        {
            ShowChildForm(new frmAnneeAcademique());
        }

        private void OuvrirClasse()
        {
            ShowChildForm(new frmClasse());
        }

        private void OuvrirMatiere()
        {
            ShowChildForm(new frmMatiere());
        }

        private string BuildAccueilMessage()
        {
            return RolePermissions.GetRoleDescription(_roleActuel);
        }

        private static RoleUtilisateur ObtenirRoleEffectif(Utilisateur utilisateur)
        {
            if (utilisateur.RoleUtilisateur != RoleUtilisateur.NonDefini)
            {
                return utilisateur.RoleUtilisateur;
            }

            if (utilisateur is ChefDepartement)
            {
                return RoleUtilisateur.ChefDepartement;
            }

            if (utilisateur is ResponsableClasse)
            {
                return RoleUtilisateur.ResponsableClasse;
            }

            if (utilisateur is AppGestionCahierTexte.Models.Professeur)
            {
                return RoleUtilisateur.Professeur;
            }

            return RoleUtilisateur.NonDefini;
        }

        private sealed class NavigationColorTable : ProfessionalColorTable
        {
            private static readonly Color HeaderBlue = Color.FromArgb(23, 43, 77);
            private static readonly Color HoverBlue = Color.FromArgb(40, 65, 110);

            public override Color MenuItemSelected => HoverBlue;
            public override Color MenuItemSelectedGradientBegin => HoverBlue;
            public override Color MenuItemSelectedGradientEnd => HoverBlue;
            public override Color MenuItemBorder => HoverBlue;
            public override Color MenuBorder => Color.FromArgb(205, 213, 224);
            public override Color MenuItemPressedGradientBegin => HeaderBlue;
            public override Color MenuItemPressedGradientEnd => HeaderBlue;
            public override Color MenuItemPressedGradientMiddle => HeaderBlue;
            public override Color ToolStripDropDownBackground => Color.White;
            public override Color ImageMarginGradientBegin => Color.White;
            public override Color ImageMarginGradientMiddle => Color.White;
            public override Color ImageMarginGradientEnd => Color.White;
        }
    }
}
