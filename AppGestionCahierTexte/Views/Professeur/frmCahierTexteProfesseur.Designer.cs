namespace AppGestionCahierTexte.Views.Professeur
{
    partial class frmCahierTexteProfesseur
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
            this.lblTitre = new System.Windows.Forms.Label();
            this.txtTitre = new System.Windows.Forms.TextBox();
            this.lblContenu = new System.Windows.Forms.Label();
            this.txtContenu = new System.Windows.Forms.TextBox();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblObservations = new System.Windows.Forms.Label();
            this.txtObservations = new System.Windows.Forms.TextBox();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.nudAnnee = new System.Windows.Forms.NumericUpDown();
            this.lblProfesseur = new System.Windows.Forms.Label();
            this.cbbProfesseur = new System.Windows.Forms.ComboBox();
            this.lblClasse = new System.Windows.Forms.Label();
            this.cbbClasse = new System.Windows.Forms.ComboBox();
            this.lblMatiere = new System.Windows.Forms.Label();
            this.cbbMatiere = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgCahier = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgCahier)).BeginInit();
            this.SuspendLayout();
            // 
            // btnRetour
            // 
            this.btnRetour.Location = new System.Drawing.Point(20, 22);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(220, 34);
            this.btnRetour.TabIndex = 0;
            this.btnRetour.Text = "Retour tableau de bord";
            this.btnRetour.UseVisualStyleBackColor = true;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // lblTitre
            // 
            this.lblTitre.AutoSize = true;
            this.lblTitre.Location = new System.Drawing.Point(20, 80);
            this.lblTitre.Name = "lblTitre";
            this.lblTitre.Size = new System.Drawing.Size(84, 16);
            this.lblTitre.TabIndex = 1;
            this.lblTitre.Text = "Titre / chapitre";
            // 
            // txtTitre
            // 
            this.txtTitre.Location = new System.Drawing.Point(20, 102);
            this.txtTitre.Name = "txtTitre";
            this.txtTitre.Size = new System.Drawing.Size(330, 22);
            this.txtTitre.TabIndex = 2;
            // 
            // lblContenu
            // 
            this.lblContenu.AutoSize = true;
            this.lblContenu.Location = new System.Drawing.Point(20, 138);
            this.lblContenu.Name = "lblContenu";
            this.lblContenu.Size = new System.Drawing.Size(103, 16);
            this.lblContenu.TabIndex = 3;
            this.lblContenu.Text = "Contenu du cours";
            // 
            // txtContenu
            // 
            this.txtContenu.Location = new System.Drawing.Point(20, 160);
            this.txtContenu.Multiline = true;
            this.txtContenu.Name = "txtContenu";
            this.txtContenu.Size = new System.Drawing.Size(330, 80);
            this.txtContenu.TabIndex = 4;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(20, 248);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(87, 16);
            this.lblDate.TabIndex = 5;
            this.lblDate.Text = "Date de seance";
            // 
            // dtpDate
            // 
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(20, 270);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(330, 22);
            this.dtpDate.TabIndex = 6;
            // 
            // lblObservations
            // 
            this.lblObservations.AutoSize = true;
            this.lblObservations.Location = new System.Drawing.Point(20, 422);
            this.lblObservations.Name = "lblObservations";
            this.lblObservations.Size = new System.Drawing.Size(78, 16);
            this.lblObservations.TabIndex = 7;
            this.lblObservations.Text = "Observations";
            // 
            // txtObservations
            // 
            this.txtObservations.Location = new System.Drawing.Point(20, 444);
            this.txtObservations.Multiline = true;
            this.txtObservations.Name = "txtObservations";
            this.txtObservations.Size = new System.Drawing.Size(330, 70);
            this.txtObservations.TabIndex = 8;
            // 
            // lblAnnee
            // 
            this.lblAnnee.AutoSize = true;
            this.lblAnnee.Location = new System.Drawing.Point(20, 522);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(44, 16);
            this.lblAnnee.TabIndex = 9;
            this.lblAnnee.Text = "Annee";
            // 
            // nudAnnee
            // 
            this.nudAnnee.Location = new System.Drawing.Point(20, 544);
            this.nudAnnee.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudAnnee.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.nudAnnee.Name = "nudAnnee";
            this.nudAnnee.Size = new System.Drawing.Size(330, 22);
            this.nudAnnee.TabIndex = 10;
            this.nudAnnee.Value = new decimal(new int[] {
            2026,
            0,
            0,
            0});
            // 
            // lblProfesseur
            // 
            this.lblProfesseur.AutoSize = true;
            this.lblProfesseur.Location = new System.Drawing.Point(20, 580);
            this.lblProfesseur.Name = "lblProfesseur";
            this.lblProfesseur.Size = new System.Drawing.Size(70, 16);
            this.lblProfesseur.TabIndex = 11;
            this.lblProfesseur.Text = "Professeur";
            // 
            // cbbProfesseur
            // 
            this.cbbProfesseur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbProfesseur.FormattingEnabled = true;
            this.cbbProfesseur.Location = new System.Drawing.Point(20, 602);
            this.cbbProfesseur.Name = "cbbProfesseur";
            this.cbbProfesseur.Size = new System.Drawing.Size(330, 24);
            this.cbbProfesseur.TabIndex = 12;
            this.cbbProfesseur.SelectedIndexChanged += new System.EventHandler(this.cbbProfesseur_SelectedIndexChanged);
            // 
            // lblClasse
            // 
            this.lblClasse.AutoSize = true;
            this.lblClasse.Location = new System.Drawing.Point(380, 80);
            this.lblClasse.Name = "lblClasse";
            this.lblClasse.Size = new System.Drawing.Size(43, 16);
            this.lblClasse.TabIndex = 13;
            this.lblClasse.Text = "Classe";
            // 
            // cbbClasse
            // 
            this.cbbClasse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbClasse.FormattingEnabled = true;
            this.cbbClasse.Location = new System.Drawing.Point(380, 102);
            this.cbbClasse.Name = "cbbClasse";
            this.cbbClasse.Size = new System.Drawing.Size(280, 24);
            this.cbbClasse.TabIndex = 14;
            this.cbbClasse.SelectedIndexChanged += new System.EventHandler(this.cbbClasse_SelectedIndexChanged);
            // 
            // lblMatiere
            // 
            this.lblMatiere.AutoSize = true;
            this.lblMatiere.Location = new System.Drawing.Point(670, 80);
            this.lblMatiere.Name = "lblMatiere";
            this.lblMatiere.Size = new System.Drawing.Size(49, 16);
            this.lblMatiere.TabIndex = 15;
            this.lblMatiere.Text = "Matiere";
            // 
            // cbbMatiere
            // 
            this.cbbMatiere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMatiere.FormattingEnabled = true;
            this.cbbMatiere.Location = new System.Drawing.Point(670, 102);
            this.cbbMatiere.Name = "cbbMatiere";
            this.cbbMatiere.Size = new System.Drawing.Size(280, 24);
            this.cbbMatiere.TabIndex = 16;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 640);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 34);
            this.btnAdd.TabIndex = 17;
            this.btnAdd.Text = "&Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(130, 640);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 34);
            this.btnEdit.TabIndex = 18;
            this.btnEdit.Text = "&Modifier";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(240, 640);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 34);
            this.btnDelete.TabIndex = 19;
            this.btnDelete.Text = "&Supprimer";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(20, 682);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(330, 34);
            this.btnSelect.TabIndex = 20;
            this.btnSelect.Text = "&Selectionner";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(970, 80);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(150, 16);
            this.lblSearch.TabIndex = 21;
            this.lblSearch.Text = "Recherche (titre / contenu)";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(970, 102);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(260, 22);
            this.txtSearch.TabIndex = 22;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(1240, 100);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 23;
            this.btnSearch.Text = "&Rechercher";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1240, 136);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 24;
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
            this.dgCahier.Location = new System.Drawing.Point(380, 180);
            this.dgCahier.MultiSelect = false;
            this.dgCahier.Name = "dgCahier";
            this.dgCahier.ReadOnly = true;
            this.dgCahier.RowHeadersWidth = 51;
            this.dgCahier.RowTemplate.Height = 24;
            this.dgCahier.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgCahier.Size = new System.Drawing.Size(980, 536);
            this.dgCahier.TabIndex = 25;
            // 
            // frmCahierTexteProfesseur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 760);
            this.Controls.Add(this.dgCahier);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cbbMatiere);
            this.Controls.Add(this.lblMatiere);
            this.Controls.Add(this.cbbClasse);
            this.Controls.Add(this.lblClasse);
            this.Controls.Add(this.cbbProfesseur);
            this.Controls.Add(this.lblProfesseur);
            this.Controls.Add(this.nudAnnee);
            this.Controls.Add(this.lblAnnee);
            this.Controls.Add(this.txtObservations);
            this.Controls.Add(this.lblObservations);
            this.Controls.Add(this.dtpDate);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.txtContenu);
            this.Controls.Add(this.lblContenu);
            this.Controls.Add(this.txtTitre);
            this.Controls.Add(this.lblTitre);
            this.Controls.Add(this.btnRetour);
            this.Name = "frmCahierTexteProfesseur";
            this.Text = "Mon cahier de texte";
            ((System.ComponentModel.ISupportInitialize)(this.nudAnnee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgCahier)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblTitre;
        private System.Windows.Forms.TextBox txtTitre;
        private System.Windows.Forms.Label lblContenu;
        private System.Windows.Forms.TextBox txtContenu;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblObservations;
        private System.Windows.Forms.TextBox txtObservations;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.NumericUpDown nudAnnee;
        private System.Windows.Forms.Label lblProfesseur;
        private System.Windows.Forms.ComboBox cbbProfesseur;
        private System.Windows.Forms.Label lblClasse;
        private System.Windows.Forms.ComboBox cbbClasse;
        private System.Windows.Forms.Label lblMatiere;
        private System.Windows.Forms.ComboBox cbbMatiere;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgCahier;
    }
}
