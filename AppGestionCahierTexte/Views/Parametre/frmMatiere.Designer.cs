namespace AppGestionCahierTexte.Views.Parametre
{
    partial class frmMatiere
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            if (disposing)
            {
                db?.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.btnRetour = new System.Windows.Forms.Button();
            this.lblLibelle = new System.Windows.Forms.Label();
            this.txtLibelleMatiere = new System.Windows.Forms.TextBox();
            this.lblVolume = new System.Windows.Forms.Label();
            this.nudVolume = new System.Windows.Forms.NumericUpDown();
            this.lblNiveau = new System.Windows.Forms.Label();
            this.cbbNiveau = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lblSearch1 = new System.Windows.Forms.Label();
            this.txtSearchLibelle = new System.Windows.Forms.TextBox();
            this.lblSearch2 = new System.Windows.Forms.Label();
            this.txtSearchNiveau = new System.Windows.Forms.TextBox();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgMatieres = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudVolume)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgMatieres)).BeginInit();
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
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // lblLibelle
            // 
            this.lblLibelle.Location = new System.Drawing.Point(20, 80);
            this.lblLibelle.Name = "lblLibelle";
            this.lblLibelle.Size = new System.Drawing.Size(150, 23);
            this.lblLibelle.TabIndex = 1;
            this.lblLibelle.Text = "Libelle matiere";
            // 
            // txtLibelleMatiere
            // 
            this.txtLibelleMatiere.Location = new System.Drawing.Point(20, 102);
            this.txtLibelleMatiere.Name = "txtLibelleMatiere";
            this.txtLibelleMatiere.Size = new System.Drawing.Size(300, 22);
            this.txtLibelleMatiere.TabIndex = 2;
            // 
            // lblVolume
            // 
            this.lblVolume.Location = new System.Drawing.Point(20, 138);
            this.lblVolume.Name = "lblVolume";
            this.lblVolume.Size = new System.Drawing.Size(150, 23);
            this.lblVolume.TabIndex = 3;
            this.lblVolume.Text = "Volume horaire";
            // 
            // nudVolume
            // 
            this.nudVolume.Location = new System.Drawing.Point(20, 160);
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
            this.nudVolume.Size = new System.Drawing.Size(300, 22);
            this.nudVolume.TabIndex = 4;
            this.nudVolume.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // lblNiveau
            // 
            this.lblNiveau.Location = new System.Drawing.Point(20, 196);
            this.lblNiveau.Name = "lblNiveau";
            this.lblNiveau.Size = new System.Drawing.Size(180, 23);
            this.lblNiveau.TabIndex = 5;
            this.lblNiveau.Text = "Niveau (classe)";
            // 
            // cbbNiveau
            // 
            this.cbbNiveau.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbNiveau.FormattingEnabled = true;
            this.cbbNiveau.Location = new System.Drawing.Point(20, 218);
            this.cbbNiveau.Name = "cbbNiveau";
            this.cbbNiveau.Size = new System.Drawing.Size(300, 24);
            this.cbbNiveau.TabIndex = 6;
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 260);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(95, 34);
            this.btnAdd.TabIndex = 7;
            this.btnAdd.Text = "&Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(122, 260);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(95, 34);
            this.btnEdit.TabIndex = 8;
            this.btnEdit.Text = "&Modifier";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(225, 260);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(95, 34);
            this.btnDelete.TabIndex = 9;
            this.btnDelete.Text = "&Supprimer";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(20, 302);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(300, 34);
            this.btnSelect.TabIndex = 10;
            this.btnSelect.Text = "&Selectionner";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // lblSearch1
            // 
            this.lblSearch1.Location = new System.Drawing.Point(350, 80);
            this.lblSearch1.Name = "lblSearch1";
            this.lblSearch1.Size = new System.Drawing.Size(180, 23);
            this.lblSearch1.TabIndex = 11;
            this.lblSearch1.Text = "Recherche libelle";
            // 
            // txtSearchLibelle
            // 
            this.txtSearchLibelle.Location = new System.Drawing.Point(350, 102);
            this.txtSearchLibelle.Name = "txtSearchLibelle";
            this.txtSearchLibelle.Size = new System.Drawing.Size(260, 22);
            this.txtSearchLibelle.TabIndex = 12;
            // 
            // lblSearch2
            // 
            this.lblSearch2.Location = new System.Drawing.Point(620, 80);
            this.lblSearch2.Name = "lblSearch2";
            this.lblSearch2.Size = new System.Drawing.Size(180, 23);
            this.lblSearch2.TabIndex = 13;
            this.lblSearch2.Text = "Recherche niveau";
            // 
            // txtSearchNiveau
            // 
            this.txtSearchNiveau.Location = new System.Drawing.Point(620, 102);
            this.txtSearchNiveau.Name = "txtSearchNiveau";
            this.txtSearchNiveau.Size = new System.Drawing.Size(260, 22);
            this.txtSearchNiveau.TabIndex = 14;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(890, 100);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 30);
            this.btnSearch.TabIndex = 15;
            this.btnSearch.Text = "&Rechercher";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1010, 100);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.TabIndex = 16;
            this.btnRefresh.Text = "&Actualiser";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgMatieres
            // 
            this.dgMatieres.AllowUserToAddRows = false;
            this.dgMatieres.AllowUserToDeleteRows = false;
            this.dgMatieres.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgMatieres.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgMatieres.Location = new System.Drawing.Point(350, 140);
            this.dgMatieres.MultiSelect = false;
            this.dgMatieres.Name = "dgMatieres";
            this.dgMatieres.ReadOnly = true;
            this.dgMatieres.RowHeadersWidth = 51;
            this.dgMatieres.RowTemplate.Height = 24;
            this.dgMatieres.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgMatieres.Size = new System.Drawing.Size(1020, 560);
            this.dgMatieres.TabIndex = 17;
            // 
            // frmMatiere
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 760);
            this.Controls.Add(this.dgMatieres);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.txtSearchNiveau);
            this.Controls.Add(this.lblSearch2);
            this.Controls.Add(this.txtSearchLibelle);
            this.Controls.Add(this.lblSearch1);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cbbNiveau);
            this.Controls.Add(this.lblNiveau);
            this.Controls.Add(this.nudVolume);
            this.Controls.Add(this.lblVolume);
            this.Controls.Add(this.txtLibelleMatiere);
            this.Controls.Add(this.lblLibelle);
            this.Controls.Add(this.btnRetour);
            this.Name = "frmMatiere";
            this.Text = "Matiere";
            this.Load += new System.EventHandler(this.frmMatiere_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudVolume)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgMatieres)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox txtLibelleMatiere;
        private System.Windows.Forms.Label lblVolume;
        private System.Windows.Forms.NumericUpDown nudVolume;
        private System.Windows.Forms.Label lblNiveau;
        private System.Windows.Forms.ComboBox cbbNiveau;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Label lblSearch1;
        private System.Windows.Forms.TextBox txtSearchLibelle;
        private System.Windows.Forms.Label lblSearch2;
        private System.Windows.Forms.TextBox txtSearchNiveau;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgMatieres;
    }
}
