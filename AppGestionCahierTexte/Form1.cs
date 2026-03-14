using AppGestionCahierTexte.Models;
using AppGestionCahierTexte.Services;
using System;
using System.Drawing;
using System.Windows.Forms;

namespace AppGestionCahierTexte
{
    public partial class frmConnexion : Form
    {
        private readonly AuthenticationService _authenticationService = new AuthenticationService();

        public frmConnexion()
        {
            InitializeComponent();
            AcceptButton = btnSeConnecter;
            CancelButton = btnQuitter;

            ConfigureForm();
        }

        private void ConfigureForm()
        {
            HideError();
            Shown += (_, __) => txtIdentifiant.Focus();
        }

        private void ShowError(string message)
        {
            lblError.Text = message;
            pnlError.Visible = true;
        }

        private void HideError()
        {
            lblError.Text = string.Empty;
            pnlError.Visible = false;
        }

        private string GetIdentifiantValue()
        {
            return txtIdentifiant.Text?.Trim();
        }

        private string GetMotDePasseValue()
        {
            return txtMotDePasse.Text;
        }

        private bool ValidateInputs(out string message)
        {
            if (string.IsNullOrWhiteSpace(GetIdentifiantValue()))
            {
                message = "Veuillez renseigner votre identifiant ou votre email.";
                txtIdentifiant.Focus();
                return false;
            }

            if (string.IsNullOrWhiteSpace(GetMotDePasseValue()))
            {
                message = "Veuillez renseigner votre mot de passe.";
                txtMotDePasse.Focus();
                return false;
            }

            message = string.Empty;
            return true;
        }

        private void btnSeConnecter_Click(object sender, EventArgs e)
        {
            HideError();

            if (!ValidateInputs(out string validationMessage))
            {
                ShowError(validationMessage);
                return;
            }

            string identifiant = GetIdentifiantValue();
            string motDePasse = GetMotDePasseValue();

            btnSeConnecter.Enabled = false;
            btnSeConnecter.Text = "Connexion...";
            Cursor = Cursors.WaitCursor;

            try
            {
                if (_authenticationService.TryAuthenticate(identifiant, motDePasse, out Utilisateur utilisateur, out string message))
                {
                    var mdi = new frmMDI(utilisateur);
                    mdi.Show();
                    Hide();
                    return;
                }

                ShowError(message);
            }
            catch (Exception ex)
            {
                ShowError("Une erreur est survenue lors de la connexion : " + ex.Message);
            }
            finally
            {
                btnSeConnecter.Enabled = true;
                btnSeConnecter.Text = "Se connecter";
                Cursor = Cursors.Default;
            }
        }

        private void btnQuitter_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void chkAfficherMotDePasse_CheckedChanged(object sender, EventArgs e)
        {
            txtMotDePasse.UseSystemPasswordChar = !chkAfficherMotDePasse.Checked;
        }

        private void txtMotDePasse_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter)
            {
                return;
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            btnSeConnecter.PerformClick();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            ActiveControl = txtIdentifiant;
        }
    }
}
