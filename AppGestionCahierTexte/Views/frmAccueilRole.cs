using AppGestionCahierTexte.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace AppGestionCahierTexte.Views
{
    public partial class frmAccueilRole : Form
    {
        private readonly RoleUtilisateur _role;
        private readonly string _message;
        private readonly List<DashboardAction> _actions;

        public class DashboardAction
        {
            public string Label { get; set; }
            public Action Execute { get; set; }
        }

        public frmAccueilRole(RoleUtilisateur role, string message, List<DashboardAction> actions)
        {
            _role = role;
            _message = message ?? string.Empty;
            _actions = actions ?? new List<DashboardAction>();

            InitializeComponent();
            ConfigureDashboard();
        }

        public frmAccueilRole() : this(RoleUtilisateur.NonDefini, "Apercu designer", new List<DashboardAction>())
        {
        }

        private void ConfigureDashboard()
        {
            Text = "Accueil";
            ControlBox = false;
            BackColor = Color.FromArgb(238, 242, 248);

            lblRole.Text = $"Session active : {_role}";
            lblMessage.Text = _message;

            pnlButtons.SuspendLayout();
            pnlButtons.Controls.Clear();
            pnlButtons.BackColor = Color.White;

            int gapX = 22;
            int gapY = 22;
            int buttonHeight = 86;
            int buttonWidth = Math.Max(260, (pnlActionsHost.ClientSize.Width - gapX - 48) / 2);
            int rowHeight = buttonHeight + gapY;
            int rowCount = Math.Max((int)Math.Ceiling(Math.Max(_actions.Count, 1) / 2.0), 1);

            for (int index = 0; index < _actions.Count; index++)
            {
                DashboardAction action = _actions[index];
                var btn = new Button
                {
                    Text = action.Label,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    BackColor = Color.FromArgb(23, 43, 77),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };

                btn.FlatAppearance.BorderSize = 0;
                btn.Click += (s, e) => action.Execute?.Invoke();

                int column = index % 2;
                int row = index / 2;
                int x = column == 0 ? 0 : buttonWidth + gapX;
                int y = row * rowHeight;

                btn.SetBounds(x, y, buttonWidth, buttonHeight);
                pnlButtons.Controls.Add(btn);
            }

            if (_actions.Count == 0)
            {
                var emptyLabel = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 10.5F),
                    ForeColor = Color.FromArgb(115, 124, 143),
                    Text = "Aucune action n'est disponible pour cette session.",
                    TextAlign = ContentAlignment.MiddleLeft
                };

                emptyLabel.SetBounds(0, 0, Math.Max((buttonWidth * 2) + gapX, 560), buttonHeight);
                pnlButtons.Controls.Add(emptyLabel);
            }

            int contentWidth = (buttonWidth * 2) + gapX;
            int contentHeight = (rowCount * rowHeight) - gapY;
            pnlButtons.SetBounds(0, 0, contentWidth, Math.Max(contentHeight, buttonHeight));

            pnlButtons.ResumeLayout();
        }
    }
}
