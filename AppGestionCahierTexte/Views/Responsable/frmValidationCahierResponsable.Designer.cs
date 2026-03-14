namespace AppGestionCahierTexte.Views.Responsable
{
    partial class frmValidationCahierResponsable
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnRetour = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblStatut = new System.Windows.Forms.Label();
            this.cbbStatutFilter = new System.Windows.Forms.ComboBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgCahier = new System.Windows.Forms.DataGridView();
            this.lblTitre = new System.Windows.Forms.Label();
            this.txtTitre = new System.Windows.Forms.TextBox();
            this.lblContenu = new System.Windows.Forms.Label();
            this.txtContenu = new System.Windows.Forms.TextBox();
            this.lblComment = new System.Windows.Forms.Label();
            this.txtCommentaire = new System.Windows.Forms.TextBox();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnConfirmer = new System.Windows.Forms.Button();
            this.btnSignaler = new System.Windows.Forms.Button();
            this.btnSoumis = new System.Windows.Forms.Button();
            this.btnExportPdf = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgCahier)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRetour
            // 
            this.btnRetour.Location = new System.Drawing.Point(20, 20);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(220, 34);
            this.btnRetour.TabIndex = 0;
            this.btnRetour.Text = "Retour tableau de bord";
            this.btnRetour.UseVisualStyleBackColor = true;
            this.btnRetour.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(20, 80);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(97, 16);
            this.lblSearch.TabIndex = 1;
            this.lblSearch.Text = "Recherche cahier";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(20, 102);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(340, 22);
            this.txtSearch.TabIndex = 2;
            // 
            // lblStatut
            // 
            this.lblStatut.AutoSize = true;
            this.lblStatut.Location = new System.Drawing.Point(380, 80);
            this.lblStatut.Name = "lblStatut";
            this.lblStatut.Size = new System.Drawing.Size(66, 16);
            this.lblStatut.TabIndex = 3;
            this.lblStatut.Text = "Filtre statut";
            // 
            // cbbStatutFilter
            // 
            this.cbbStatutFilter.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbStatutFilter.FormattingEnabled = true;
            this.cbbStatutFilter.Items.AddRange(new object[] {
            "Tous",
            "En attente de validation",
            "Confirme par classe",
            "Signale par classe"});
            this.cbbStatutFilter.Location = new System.Drawing.Point(380, 102);
            this.cbbStatutFilter.Name = "cbbStatutFilter";
            this.cbbStatutFilter.Size = new System.Drawing.Size(250, 24);
            this.cbbStatutFilter.TabIndex = 4;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(646, 100);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 30);
            this.btnSearch.TabIndex = 5;
            this.btnSearch.Text = "&Rechercher";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(766, 100);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "&Actualiser";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgCahier
            // 
            this.dgCahier.AllowUserToAddRows = false;
            this.dgCahier.AllowUserToDeleteRows = false;
            this.dgCahier.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgCahier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgCahier.Location = new System.Drawing.Point(20, 140);
            this.dgCahier.MultiSelect = false;
            this.dgCahier.Name = "dgCahier";
            this.dgCahier.ReadOnly = true;
            this.dgCahier.RowHeadersWidth = 51;
            this.dgCahier.RowTemplate.Height = 24;
            this.dgCahier.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgCahier.Size = new System.Drawing.Size(1120, 620);
            this.dgCahier.TabIndex = 7;
            this.dgCahier.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgCahier.SelectionChanged += new System.EventHandler(this.dgCahier_SelectionChanged);
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Location = new System.Drawing.Point(1165, 140);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(89, 16);
            this.lblTitre.TabIndex = 8;
            this.lblTitre.Text = "Titre selectionne";
            // 
            // txtTitre
            // 
            this.txtTitre.Location = new System.Drawing.Point(1165, 162);
            this.txtTitre.Name = "txtTitre";
            this.txtTitre.ReadOnly = true;
            this.txtTitre.Size = new System.Drawing.Size(360, 22);
            this.txtTitre.TabIndex = 9;
            this.txtTitre.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblContenu
            // 
            this.lblContenu.AutoSize = true;
            this.lblContenu.Location = new System.Drawing.Point(1165, 198);
            this.lblContenu.Name = "lblContenu";
            this.lblContenu.Size = new System.Drawing.Size(103, 16);
            this.lblContenu.TabIndex = 10;
            this.lblContenu.Text = "Contenu du cours";
            // 
            // txtContenu
            // 
            this.txtContenu.Location = new System.Drawing.Point(1165, 220);
            this.txtContenu.Multiline = true;
            this.txtContenu.Name = "txtContenu";
            this.txtContenu.ReadOnly = true;
            this.txtContenu.Size = new System.Drawing.Size(360, 140);
            this.txtContenu.TabIndex = 11;
            this.txtContenu.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // lblComment
            // 
            this.lblComment.AutoSize = true;
            this.lblComment.Location = new System.Drawing.Point(1165, 370);
            this.lblComment.Name = "lblComment";
            this.lblComment.Size = new System.Drawing.Size(153, 16);
            this.lblComment.TabIndex = 12;
            this.lblComment.Text = "Commentaire du responsable";
            // 
            // txtCommentaire
            // 
            this.txtCommentaire.Location = new System.Drawing.Point(1165, 392);
            this.txtCommentaire.Multiline = true;
            this.txtCommentaire.Name = "txtCommentaire";
            this.txtCommentaire.Size = new System.Drawing.Size(360, 140);
            this.txtCommentaire.TabIndex = 13;
            this.txtCommentaire.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(1165, 548);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(360, 34);
            this.btnSelect.TabIndex = 14;
            this.btnSelect.Text = "&Selectionner";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnConfirmer
            // 
            this.btnConfirmer.Location = new System.Drawing.Point(1165, 590);
            this.btnConfirmer.Name = "btnConfirmer";
            this.btnConfirmer.Size = new System.Drawing.Size(360, 34);
            this.btnConfirmer.TabIndex = 15;
            this.btnConfirmer.Text = "&Confirmer presence cours";
            this.btnConfirmer.UseVisualStyleBackColor = true;
            this.btnConfirmer.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnConfirmer.Click += new System.EventHandler(this.btnConfirmer_Click);
            // 
            // btnSignaler
            // 
            this.btnSignaler.Location = new System.Drawing.Point(1165, 632);
            this.btnSignaler.Name = "btnSignaler";
            this.btnSignaler.Size = new System.Drawing.Size(360, 34);
            this.btnSignaler.TabIndex = 16;
            this.btnSignaler.Text = "S&ignaler incoherence";
            this.btnSignaler.UseVisualStyleBackColor = true;
            this.btnSignaler.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSignaler.Click += new System.EventHandler(this.btnSignaler_Click);
            // 
            // btnSoumis
            // 
            this.btnSoumis.Location = new System.Drawing.Point(1165, 674);
            this.btnSoumis.Name = "btnSoumis";
            this.btnSoumis.Size = new System.Drawing.Size(360, 34);
            this.btnSoumis.TabIndex = 17;
            this.btnSoumis.Text = "Remettre &En attente";
            this.btnSoumis.UseVisualStyleBackColor = true;
            this.btnSoumis.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSoumis.Click += new System.EventHandler(this.btnSoumis_Click);
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.Location = new System.Drawing.Point(1165, 716);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(360, 34);
            this.btnExportPdf.TabIndex = 18;
            this.btnExportPdf.Text = "Telecharger &PDF";
            this.btnExportPdf.UseVisualStyleBackColor = true;
            this.btnExportPdf.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportPdf_Click);
            // 
            // frmValidationCahierResponsable
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1550, 820);
            this.Controls.Add(this.btnExportPdf);
            this.Controls.Add(this.btnSoumis);
            this.Controls.Add(this.btnSignaler);
            this.Controls.Add(this.btnConfirmer);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.txtCommentaire);
            this.Controls.Add(this.lblComment);
            this.Controls.Add(this.txtContenu);
            this.Controls.Add(this.lblContenu);
            this.Controls.Add(this.txtTitre);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.dgCahier);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.cbbStatutFilter);
            this.Controls.Add(this.lblStatut);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnRetour);
            this.Name = "frmValidationCahierResponsable";
            this.Text = "Controle cahier (responsable de classe)";
            ((System.ComponentModel.ISupportInitialize)(this.dgCahier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblStatut;
        private System.Windows.Forms.ComboBox cbbStatutFilter;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgCahier;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.Label lblContenu;
        private System.Windows.Forms.TextBox txtContenu;
        private System.Windows.Forms.Label lblComment;
        private System.Windows.Forms.TextBox txtCommentaire;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnConfirmer;
        private System.Windows.Forms.Button btnSignaler;
        private System.Windows.Forms.Button btnSoumis;
        private System.Windows.Forms.Button btnExportPdf;
    }
}
