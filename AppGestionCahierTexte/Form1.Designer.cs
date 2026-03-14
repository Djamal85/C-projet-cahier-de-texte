namespace AppGestionCahierTexte
{
    partial class frmConnexion
    {
        /// <summary>
        /// Variable necessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisees.
        /// </summary>
        /// <param name="disposing">true si les ressources managees doivent etre supprimees; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Code genere par le Concepteur Windows Form

        /// <summary>
        /// Methode requise pour la prise en charge du concepteur.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlShell = new System.Windows.Forms.Panel();
            this.pnlLoginPanel = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.chkAfficherMotDePasse = new System.Windows.Forms.CheckBox();
            this.pnlError = new System.Windows.Forms.Panel();
            this.lblError = new System.Windows.Forms.Label();
            this.btnQuitter = new System.Windows.Forms.Button();
            this.btnSeConnecter = new System.Windows.Forms.Button();
            this.txtMotDePasse = new System.Windows.Forms.TextBox();
            this.lblMotDePasse = new System.Windows.Forms.Label();
            this.txtIdentifiant = new System.Windows.Forms.TextBox();
            this.lblIdentifiant = new System.Windows.Forms.Label();
            this.lblLoginSubtitle = new System.Windows.Forms.Label();
            this.lblLoginTitle = new System.Windows.Forms.Label();
            this.pnlBrand = new System.Windows.Forms.Panel();
            this.pnlInfo3 = new System.Windows.Forms.Panel();
            this.lblInfo3Text = new System.Windows.Forms.Label();
            this.lblInfo3Title = new System.Windows.Forms.Label();
            this.pnlInfo2 = new System.Windows.Forms.Panel();
            this.lblInfo2Text = new System.Windows.Forms.Label();
            this.lblInfo2Title = new System.Windows.Forms.Label();
            this.pnlInfo1 = new System.Windows.Forms.Panel();
            this.lblInfo1Text = new System.Windows.Forms.Label();
            this.lblInfo1Title = new System.Windows.Forms.Label();
            this.lblBrandNote = new System.Windows.Forms.Label();
            this.lblBrandDescription = new System.Windows.Forms.Label();
            this.lblBrandSubtitle = new System.Windows.Forms.Label();
            this.lblBrandTitle = new System.Windows.Forms.Label();
            this.pnlShell.SuspendLayout();
            this.pnlLoginPanel.SuspendLayout();
            this.pnlError.SuspendLayout();
            this.pnlBrand.SuspendLayout();
            this.pnlInfo3.SuspendLayout();
            this.pnlInfo2.SuspendLayout();
            this.pnlInfo1.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlShell
            // 
            this.pnlShell.BackColor = System.Drawing.Color.White;
            this.pnlShell.Controls.Add(this.pnlLoginPanel);
            this.pnlShell.Controls.Add(this.pnlBrand);
            this.pnlShell.Location = new System.Drawing.Point(36, 30);
            this.pnlShell.Name = "pnlShell";
            this.pnlShell.Size = new System.Drawing.Size(1128, 680);
            this.pnlShell.TabIndex = 0;
            // 
            // pnlLoginPanel
            // 
            this.pnlLoginPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(251)))), ((int)(((byte)(253)))));
            this.pnlLoginPanel.Controls.Add(this.lblFooter);
            this.pnlLoginPanel.Controls.Add(this.chkAfficherMotDePasse);
            this.pnlLoginPanel.Controls.Add(this.pnlError);
            this.pnlLoginPanel.Controls.Add(this.btnQuitter);
            this.pnlLoginPanel.Controls.Add(this.btnSeConnecter);
            this.pnlLoginPanel.Controls.Add(this.txtMotDePasse);
            this.pnlLoginPanel.Controls.Add(this.lblMotDePasse);
            this.pnlLoginPanel.Controls.Add(this.txtIdentifiant);
            this.pnlLoginPanel.Controls.Add(this.lblIdentifiant);
            this.pnlLoginPanel.Controls.Add(this.lblLoginSubtitle);
            this.pnlLoginPanel.Controls.Add(this.lblLoginTitle);
            this.pnlLoginPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlLoginPanel.Location = new System.Drawing.Point(430, 0);
            this.pnlLoginPanel.Name = "pnlLoginPanel";
            this.pnlLoginPanel.Size = new System.Drawing.Size(698, 680);
            this.pnlLoginPanel.TabIndex = 1;
            // 
            // lblFooter
            // 
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(124)))), ((int)(((byte)(143)))));
            this.lblFooter.Location = new System.Drawing.Point(123, 530);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(430, 42);
            this.lblFooter.TabIndex = 10;
            this.lblFooter.Text = "Acces reserve aux professeurs, responsables de classe et chefs de departement.";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // chkAfficherMotDePasse
            // 
            this.chkAfficherMotDePasse.AutoSize = true;
            this.chkAfficherMotDePasse.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.chkAfficherMotDePasse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(75)))), ((int)(((byte)(84)))), ((int)(((byte)(102)))));
            this.chkAfficherMotDePasse.Location = new System.Drawing.Point(126, 411);
            this.chkAfficherMotDePasse.Name = "chkAfficherMotDePasse";
            this.chkAfficherMotDePasse.Size = new System.Drawing.Size(176, 27);
            this.chkAfficherMotDePasse.TabIndex = 9;
            this.chkAfficherMotDePasse.Text = "Afficher le mot de passe";
            this.chkAfficherMotDePasse.UseVisualStyleBackColor = true;
            this.chkAfficherMotDePasse.CheckedChanged += new System.EventHandler(this.chkAfficherMotDePasse_CheckedChanged);
            // 
            // pnlError
            // 
            this.pnlError.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(237)))), ((int)(((byte)(237)))));
            this.pnlError.Controls.Add(this.lblError);
            this.pnlError.Location = new System.Drawing.Point(126, 160);
            this.pnlError.Name = "pnlError";
            this.pnlError.Size = new System.Drawing.Size(430, 52);
            this.pnlError.TabIndex = 8;
            this.pnlError.Visible = false;
            // 
            // lblError
            // 
            this.lblError.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblError.Font = new System.Drawing.Font("Segoe UI", 9.75F);
            this.lblError.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(156)))), ((int)(((byte)(36)))), ((int)(((byte)(36)))));
            this.lblError.Location = new System.Drawing.Point(0, 0);
            this.lblError.Name = "lblError";
            this.lblError.Padding = new System.Windows.Forms.Padding(12, 0, 12, 0);
            this.lblError.Size = new System.Drawing.Size(430, 52);
            this.lblError.TabIndex = 0;
            this.lblError.Text = "Message d'erreur";
            this.lblError.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // btnQuitter
            // 
            this.btnQuitter.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnQuitter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnQuitter.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnQuitter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnQuitter.Location = new System.Drawing.Point(348, 455);
            this.btnQuitter.Name = "btnQuitter";
            this.btnQuitter.Size = new System.Drawing.Size(208, 48);
            this.btnQuitter.TabIndex = 7;
            this.btnQuitter.Text = "Quitter";
            this.btnQuitter.UseVisualStyleBackColor = true;
            this.btnQuitter.Click += new System.EventHandler(this.btnQuitter_Click);
            // 
            // btnSeConnecter
            // 
            this.btnSeConnecter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.btnSeConnecter.FlatAppearance.BorderSize = 0;
            this.btnSeConnecter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSeConnecter.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.btnSeConnecter.ForeColor = System.Drawing.Color.White;
            this.btnSeConnecter.Location = new System.Drawing.Point(126, 455);
            this.btnSeConnecter.Name = "btnSeConnecter";
            this.btnSeConnecter.Size = new System.Drawing.Size(208, 48);
            this.btnSeConnecter.TabIndex = 6;
            this.btnSeConnecter.Text = "Se connecter";
            this.btnSeConnecter.UseVisualStyleBackColor = false;
            this.btnSeConnecter.Click += new System.EventHandler(this.btnSeConnecter_Click);
            // 
            // txtMotDePasse
            // 
            this.txtMotDePasse.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMotDePasse.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtMotDePasse.Location = new System.Drawing.Point(126, 362);
            this.txtMotDePasse.Name = "txtMotDePasse";
            this.txtMotDePasse.Size = new System.Drawing.Size(430, 34);
            this.txtMotDePasse.TabIndex = 5;
            this.txtMotDePasse.UseSystemPasswordChar = true;
            this.txtMotDePasse.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtMotDePasse_KeyDown);
            // 
            // lblMotDePasse
            // 
            this.lblMotDePasse.AutoSize = true;
            this.lblMotDePasse.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblMotDePasse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.lblMotDePasse.Location = new System.Drawing.Point(122, 334);
            this.lblMotDePasse.Name = "lblMotDePasse";
            this.lblMotDePasse.Size = new System.Drawing.Size(113, 23);
            this.lblMotDePasse.TabIndex = 4;
            this.lblMotDePasse.Text = "Mot de passe";
            // 
            // txtIdentifiant
            // 
            this.txtIdentifiant.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtIdentifiant.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.txtIdentifiant.Location = new System.Drawing.Point(126, 272);
            this.txtIdentifiant.Name = "txtIdentifiant";
            this.txtIdentifiant.Size = new System.Drawing.Size(430, 34);
            this.txtIdentifiant.TabIndex = 3;
            // 
            // lblIdentifiant
            // 
            this.lblIdentifiant.AutoSize = true;
            this.lblIdentifiant.Font = new System.Drawing.Font("Segoe UI Semibold", 10F, System.Drawing.FontStyle.Bold);
            this.lblIdentifiant.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(54)))), ((int)(((byte)(63)))), ((int)(((byte)(81)))));
            this.lblIdentifiant.Location = new System.Drawing.Point(122, 244);
            this.lblIdentifiant.Name = "lblIdentifiant";
            this.lblIdentifiant.Size = new System.Drawing.Size(158, 23);
            this.lblIdentifiant.TabIndex = 2;
            this.lblIdentifiant.Text = "Identifiant ou email";
            // 
            // lblLoginSubtitle
            // 
            this.lblLoginSubtitle.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblLoginSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(124)))), ((int)(((byte)(143)))));
            this.lblLoginSubtitle.Location = new System.Drawing.Point(121, 104);
            this.lblLoginSubtitle.Name = "lblLoginSubtitle";
            this.lblLoginSubtitle.Size = new System.Drawing.Size(435, 48);
            this.lblLoginSubtitle.TabIndex = 1;
            this.lblLoginSubtitle.Text = "Connectez-vous pour acceder au suivi pedagogique, au cahier de texte et aux valid" +
    "ations.";
            // 
            // lblLoginTitle
            // 
            this.lblLoginTitle.AutoSize = true;
            this.lblLoginTitle.Font = new System.Drawing.Font("Segoe UI", 26F, System.Drawing.FontStyle.Bold);
            this.lblLoginTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblLoginTitle.Location = new System.Drawing.Point(117, 46);
            this.lblLoginTitle.Name = "lblLoginTitle";
            this.lblLoginTitle.Size = new System.Drawing.Size(222, 60);
            this.lblLoginTitle.TabIndex = 0;
            this.lblLoginTitle.Text = "Connexion";
            // 
            // pnlBrand
            // 
            this.pnlBrand.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.pnlBrand.Controls.Add(this.pnlInfo3);
            this.pnlBrand.Controls.Add(this.pnlInfo2);
            this.pnlBrand.Controls.Add(this.pnlInfo1);
            this.pnlBrand.Controls.Add(this.lblBrandNote);
            this.pnlBrand.Controls.Add(this.lblBrandDescription);
            this.pnlBrand.Controls.Add(this.lblBrandSubtitle);
            this.pnlBrand.Controls.Add(this.lblBrandTitle);
            this.pnlBrand.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlBrand.Location = new System.Drawing.Point(0, 0);
            this.pnlBrand.Name = "pnlBrand";
            this.pnlBrand.Size = new System.Drawing.Size(430, 680);
            this.pnlBrand.TabIndex = 0;
            // 
            // pnlInfo3
            // 
            this.pnlInfo3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(55)))), ((int)(((byte)(96)))));
            this.pnlInfo3.Controls.Add(this.lblInfo3Text);
            this.pnlInfo3.Controls.Add(this.lblInfo3Title);
            this.pnlInfo3.Location = new System.Drawing.Point(38, 466);
            this.pnlInfo3.Name = "pnlInfo3";
            this.pnlInfo3.Size = new System.Drawing.Size(353, 78);
            this.pnlInfo3.TabIndex = 6;
            // 
            // lblInfo3Text
            // 
            this.lblInfo3Text.AutoSize = true;
            this.lblInfo3Text.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo3Text.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblInfo3Text.Location = new System.Drawing.Point(18, 42);
            this.lblInfo3Text.Name = "lblInfo3Text";
            this.lblInfo3Text.Size = new System.Drawing.Size(215, 21);
            this.lblInfo3Text.TabIndex = 1;
            this.lblInfo3Text.Text = "Recherche, historique et suivi";
            // 
            // lblInfo3Title
            // 
            this.lblInfo3Title.AutoSize = true;
            this.lblInfo3Title.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblInfo3Title.ForeColor = System.Drawing.Color.White;
            this.lblInfo3Title.Location = new System.Drawing.Point(18, 14);
            this.lblInfo3Title.Name = "lblInfo3Title";
            this.lblInfo3Title.Size = new System.Drawing.Size(164, 25);
            this.lblInfo3Title.TabIndex = 0;
            this.lblInfo3Title.Text = "Consultation globale";
            // 
            // pnlInfo2
            // 
            this.pnlInfo2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(55)))), ((int)(((byte)(96)))));
            this.pnlInfo2.Controls.Add(this.lblInfo2Text);
            this.pnlInfo2.Controls.Add(this.lblInfo2Title);
            this.pnlInfo2.Location = new System.Drawing.Point(38, 376);
            this.pnlInfo2.Name = "pnlInfo2";
            this.pnlInfo2.Size = new System.Drawing.Size(353, 78);
            this.pnlInfo2.TabIndex = 5;
            // 
            // lblInfo2Text
            // 
            this.lblInfo2Text.AutoSize = true;
            this.lblInfo2Text.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo2Text.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblInfo2Text.Location = new System.Drawing.Point(18, 42);
            this.lblInfo2Text.Name = "lblInfo2Text";
            this.lblInfo2Text.Size = new System.Drawing.Size(228, 21);
            this.lblInfo2Text.TabIndex = 1;
            this.lblInfo2Text.Text = "Controle, validation et supervision";
            // 
            // lblInfo2Title
            // 
            this.lblInfo2Title.AutoSize = true;
            this.lblInfo2Title.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblInfo2Title.ForeColor = System.Drawing.Color.White;
            this.lblInfo2Title.Location = new System.Drawing.Point(18, 14);
            this.lblInfo2Title.Name = "lblInfo2Title";
            this.lblInfo2Title.Size = new System.Drawing.Size(159, 25);
            this.lblInfo2Title.TabIndex = 0;
            this.lblInfo2Title.Text = "Workflow pedagogique";
            // 
            // pnlInfo1
            // 
            this.pnlInfo1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(55)))), ((int)(((byte)(96)))));
            this.pnlInfo1.Controls.Add(this.lblInfo1Text);
            this.pnlInfo1.Controls.Add(this.lblInfo1Title);
            this.pnlInfo1.Location = new System.Drawing.Point(38, 286);
            this.pnlInfo1.Name = "pnlInfo1";
            this.pnlInfo1.Size = new System.Drawing.Size(353, 78);
            this.pnlInfo1.TabIndex = 4;
            // 
            // lblInfo1Text
            // 
            this.lblInfo1Text.AutoSize = true;
            this.lblInfo1Text.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblInfo1Text.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblInfo1Text.Location = new System.Drawing.Point(18, 42);
            this.lblInfo1Text.Name = "lblInfo1Text";
            this.lblInfo1Text.Size = new System.Drawing.Size(247, 21);
            this.lblInfo1Text.TabIndex = 1;
            this.lblInfo1Text.Text = "Annee, classes, matieres et syllabus";
            // 
            // lblInfo1Title
            // 
            this.lblInfo1Title.AutoSize = true;
            this.lblInfo1Title.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblInfo1Title.ForeColor = System.Drawing.Color.White;
            this.lblInfo1Title.Location = new System.Drawing.Point(18, 14);
            this.lblInfo1Title.Name = "lblInfo1Title";
            this.lblInfo1Title.Size = new System.Drawing.Size(114, 25);
            this.lblInfo1Title.TabIndex = 0;
            this.lblInfo1Title.Text = "Organisation";
            // 
            // lblBrandNote
            // 
            this.lblBrandNote.AutoSize = true;
            this.lblBrandNote.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblBrandNote.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(198)))), ((int)(((byte)(224)))));
            this.lblBrandNote.Location = new System.Drawing.Point(39, 601);
            this.lblBrandNote.Name = "lblBrandNote";
            this.lblBrandNote.Size = new System.Drawing.Size(228, 21);
            this.lblBrandNote.TabIndex = 3;
            this.lblBrandNote.Text = "Plateforme universitaire securisee";
            // 
            // lblBrandDescription
            // 
            this.lblBrandDescription.Font = new System.Drawing.Font("Segoe UI", 11.5F);
            this.lblBrandDescription.ForeColor = System.Drawing.Color.WhiteSmoke;
            this.lblBrandDescription.Location = new System.Drawing.Point(38, 131);
            this.lblBrandDescription.Name = "lblBrandDescription";
            this.lblBrandDescription.Size = new System.Drawing.Size(351, 95);
            this.lblBrandDescription.TabIndex = 2;
            this.lblBrandDescription.Text = "Une interface dediee au suivi du cahier de texte universitaire, a la gestion des" +
    " contenus pedagogiques et aux validations par role.";
            // 
            // lblBrandSubtitle
            // 
            this.lblBrandSubtitle.AutoSize = true;
            this.lblBrandSubtitle.Font = new System.Drawing.Font("Segoe UI Semibold", 11F, System.Drawing.FontStyle.Bold);
            this.lblBrandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(198)))), ((int)(((byte)(224)))));
            this.lblBrandSubtitle.Location = new System.Drawing.Point(38, 83);
            this.lblBrandSubtitle.Name = "lblBrandSubtitle";
            this.lblBrandSubtitle.Size = new System.Drawing.Size(229, 25);
            this.lblBrandSubtitle.TabIndex = 1;
            this.lblBrandSubtitle.Text = "Cahier de texte universitaire";
            // 
            // lblBrandTitle
            // 
            this.lblBrandTitle.AutoSize = true;
            this.lblBrandTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblBrandTitle.ForeColor = System.Drawing.Color.White;
            this.lblBrandTitle.Location = new System.Drawing.Point(34, 31);
            this.lblBrandTitle.Name = "lblBrandTitle";
            this.lblBrandTitle.Size = new System.Drawing.Size(208, 54);
            this.lblBrandTitle.TabIndex = 0;
            this.lblBrandTitle.Text = "Faculte";
            // 
            // frmConnexion
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.ControlBox = false;
            this.Controls.Add(this.pnlShell);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "frmConnexion";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Gestion Cahier de texte";
            this.pnlShell.ResumeLayout(false);
            this.pnlLoginPanel.ResumeLayout(false);
            this.pnlLoginPanel.PerformLayout();
            this.pnlError.ResumeLayout(false);
            this.pnlBrand.ResumeLayout(false);
            this.pnlBrand.PerformLayout();
            this.pnlInfo3.ResumeLayout(false);
            this.pnlInfo3.PerformLayout();
            this.pnlInfo2.ResumeLayout(false);
            this.pnlInfo2.PerformLayout();
            this.pnlInfo1.ResumeLayout(false);
            this.pnlInfo1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlShell;
        private System.Windows.Forms.Panel pnlLoginPanel;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.CheckBox chkAfficherMotDePasse;
        private System.Windows.Forms.Panel pnlError;
        private System.Windows.Forms.Label lblError;
        private System.Windows.Forms.Button btnQuitter;
        private System.Windows.Forms.Button btnSeConnecter;
        private System.Windows.Forms.TextBox txtMotDePasse;
        private System.Windows.Forms.Label lblMotDePasse;
        private System.Windows.Forms.TextBox txtIdentifiant;
        private System.Windows.Forms.Label lblIdentifiant;
        private System.Windows.Forms.Label lblLoginSubtitle;
        private System.Windows.Forms.Label lblLoginTitle;
        private System.Windows.Forms.Panel pnlBrand;
        private System.Windows.Forms.Panel pnlInfo3;
        private System.Windows.Forms.Label lblInfo3Text;
        private System.Windows.Forms.Label lblInfo3Title;
        private System.Windows.Forms.Panel pnlInfo2;
        private System.Windows.Forms.Label lblInfo2Text;
        private System.Windows.Forms.Label lblInfo2Title;
        private System.Windows.Forms.Panel pnlInfo1;
        private System.Windows.Forms.Label lblInfo1Text;
        private System.Windows.Forms.Label lblInfo1Title;
        private System.Windows.Forms.Label lblBrandNote;
        private System.Windows.Forms.Label lblBrandDescription;
        private System.Windows.Forms.Label lblBrandSubtitle;
        private System.Windows.Forms.Label lblBrandTitle;
    }
}
