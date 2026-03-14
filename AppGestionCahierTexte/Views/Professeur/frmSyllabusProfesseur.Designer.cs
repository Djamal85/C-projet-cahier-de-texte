namespace AppGestionCahierTexte.Views.Professeur
{
    partial class frmSyllabusProfesseur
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
            this.lblProfesseur = new System.Windows.Forms.Label();
            this.cbbProfesseur = new System.Windows.Forms.ComboBox();
            this.lblMatiere = new System.Windows.Forms.Label();
            this.cbbMatiere = new System.Windows.Forms.ComboBox();
            this.lblNiveau = new System.Windows.Forms.Label();
            this.cbbNiveau = new System.Windows.Forms.ComboBox();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelle = new System.Windows.Forms.TextBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.lblVolume = new System.Windows.Forms.Label();
            this.nudVolume = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.btnDetails = new System.Windows.Forms.Button();
            this.lblSearch = new System.Windows.Forms.Label();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgSyllabus = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSyllabus)).BeginInit();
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
            // lblProfesseur
            // 
            this.lblProfesseur.AutoSize = true;
            this.lblProfesseur.Location = new System.Drawing.Point(20, 80);
            this.lblProfesseur.Name = "lblProfesseur";
            this.lblProfesseur.Size = new System.Drawing.Size(70, 16);
            this.lblProfesseur.TabIndex = 1;
            this.lblProfesseur.Text = "Professeur";
            // 
            // cbbProfesseur
            // 
            this.cbbProfesseur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbProfesseur.FormattingEnabled = true;
            this.cbbProfesseur.Location = new System.Drawing.Point(20, 102);
            this.cbbProfesseur.Name = "cbbProfesseur";
            this.cbbProfesseur.Size = new System.Drawing.Size(320, 24);
            this.cbbProfesseur.TabIndex = 2;
            this.cbbProfesseur.SelectedIndexChanged += new System.EventHandler(this.cbbProfesseur_SelectedIndexChanged);
            // 
            // lblMatiere
            // 
            this.lblMatiere.AutoSize = true;
            this.lblMatiere.Location = new System.Drawing.Point(20, 138);
            this.lblMatiere.Name = "lblMatiere";
            this.lblMatiere.Size = new System.Drawing.Size(49, 16);
            this.lblMatiere.TabIndex = 3;
            this.lblMatiere.Text = "Matiere";
            // 
            // cbbMatiere
            // 
            this.cbbMatiere.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbMatiere.FormattingEnabled = true;
            this.cbbMatiere.Location = new System.Drawing.Point(20, 160);
            this.cbbMatiere.Name = "cbbMatiere";
            this.cbbMatiere.Size = new System.Drawing.Size(320, 24);
            this.cbbMatiere.TabIndex = 4;
            // 
            // lblNiveau
            // 
            this.lblNiveau.AutoSize = true;
            this.lblNiveau.Location = new System.Drawing.Point(20, 196);
            this.lblNiveau.Name = "lblNiveau";
            this.lblNiveau.Size = new System.Drawing.Size(43, 16);
            this.lblNiveau.TabIndex = 5;
            this.lblNiveau.Text = "Classe";
            // 
            // cbbNiveau
            // 
            this.cbbNiveau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbNiveau.FormattingEnabled = true;
            this.cbbNiveau.Location = new System.Drawing.Point(20, 218);
            this.cbbNiveau.Name = "cbbNiveau";
            this.cbbNiveau.Size = new System.Drawing.Size(320, 24);
            this.cbbNiveau.TabIndex = 6;
            this.cbbNiveau.SelectedIndexChanged += new System.EventHandler(this.cbbNiveau_SelectedIndexChanged);
            // 
            // lblLibelle
            // 
            this.lblLibelle.AutoSize = true;
            this.lblLibelle.Location = new System.Drawing.Point(20, 254);
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.Size = new System.Drawing.Size(42, 16);
            this.lblLibelle.TabIndex = 7;
            this.lblLibelle.Text = "Libelle";
            // 
            // txtLibelle
            // 
            this.txtLibelle.Location = new System.Drawing.Point(20, 276);
            this.txtLibelle.Name = "txtLibelle";
            this.txtLibelle.Size = new System.Drawing.Size(320, 22);
            this.txtLibelle.TabIndex = 8;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(20, 312);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(67, 16);
            this.lblDescription.TabIndex = 9;
            this.lblDescription.Text = "Description";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(20, 334);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(320, 88);
            this.txtDescription.TabIndex = 10;
            // 
            // lblVolume
            // 
            this.lblVolume.AutoSize = true;
            this.lblVolume.Location = new System.Drawing.Point(20, 432);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(90, 16);
            this.lblVolume.TabIndex = 11;
            this.lblVolume.Text = "Volume horaire";
            // 
            // nudVolume
            // 
            this.nudVolume.Location = new System.Drawing.Point(20, 454);
            this.nudVolume.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudVolume.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudVolume.Name = "nudVolume";
            this.nudVolume.Size = new System.Drawing.Size(320, 22);
            this.nudVolume.TabIndex = 12;
            this.nudVolume.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 494);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(100, 34);
            this.btnAdd.TabIndex = 13;
            this.btnAdd.Text = "&Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(130, 494);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(100, 34);
            this.btnEdit.TabIndex = 14;
            this.btnEdit.Text = "&Modifier";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(240, 494);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(100, 34);
            this.btnDelete.TabIndex = 15;
            this.btnDelete.Text = "&Supprimer";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(20, 536);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(320, 34);
            this.btnSelect.TabIndex = 16;
            this.btnSelect.Text = "&Selectionner";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // btnDetails
            // 
            this.btnDetails.Location = new System.Drawing.Point(20, 578);
            this.btnDetails.Name = "btnDetails";
            this.btnDetails.Size = new System.Drawing.Size(320, 34);
            this.btnDetails.TabIndex = 17;
            this.btnDetails.Text = "&Details syllabus";
            this.btnDetails.UseVisualStyleBackColor = true;
            this.btnDetails.Click += new System.EventHandler(this.btnDetails_Click);
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Location = new System.Drawing.Point(370, 80);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(203, 16);
            this.lblSearch.TabIndex = 18;
            this.lblSearch.Text = "Recherche (libelle / classe / matiere)";
            // 
            // txtSearch
            // 
            this.txtSearch.Location = new System.Drawing.Point(370, 102);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(420, 22);
            this.txtSearch.TabIndex = 19;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(800, 100);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(100, 30);
            this.btnSearch.TabIndex = 20;
            this.btnSearch.Text = "&Rechercher";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(910, 100);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(100, 30);
            this.btnRefresh.TabIndex = 21;
            this.btnRefresh.Text = "&Actualiser";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgSyllabus
            // 
            this.dgSyllabus.AllowUserToAddRows = false;
            this.dgSyllabus.AllowUserToDeleteRows = false;
            this.dgSyllabus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgSyllabus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSyllabus.Location = new System.Drawing.Point(370, 140);
            this.dgSyllabus.MultiSelect = false;
            this.dgSyllabus.Name = "dgSyllabus";
            this.dgSyllabus.ReadOnly = true;
            this.dgSyllabus.RowHeadersWidth = 51;
            this.dgSyllabus.RowTemplate.Height = 24;
            this.dgSyllabus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgSyllabus.Size = new System.Drawing.Size(980, 540);
            this.dgSyllabus.TabIndex = 22;
            // 
            // frmSyllabusProfesseur
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 760);
            this.Controls.Add(this.dgSyllabus);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.lblSearch);
            this.Controls.Add(this.btnDetails);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.nudVolume);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.txtLibelle);
            this.Controls.Add(this.lblLibelle);
            this.Controls.Add(this.cbbNiveau);
            this.Controls.Add(this.lblNiveau);
            this.Controls.Add(this.cbbMatiere);
            this.Controls.Add(this.lblMatiere);
            this.Controls.Add(this.cbbProfesseur);
            this.Controls.Add(this.lblProfesseur);
            this.Controls.Add(this.btnRetour);
            this.Name = "frmSyllabusProfesseur";
            this.Text = "Mon syllabus";
            ((System.ComponentModel.ISupportInitialize)(this.nudVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgSyllabus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblProfesseur;
        private System.Windows.Forms.ComboBox cbbProfesseur;
        private System.Windows.Forms.Label lblMatiere;
        private System.Windows.Forms.ComboBox cbbMatiere;
        private System.Windows.Forms.Label lblNiveau;
        private System.Windows.Forms.ComboBox cbbNiveau;
        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox txtLibelle;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.NumericUpDown nudVolume;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Button btnDetails;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgSyllabus;
    }
}
