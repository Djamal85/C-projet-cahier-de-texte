namespace AppGestionCahierTexte.Views.Parametre
{
    partial class frmAnneeAcademique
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
            this.txtLibelleAnnee = new System.Windows.Forms.TextBox();
            this.lblValue = new System.Windows.Forms.Label();
            this.nudValueAnnee = new System.Windows.Forms.NumericUpDown();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lblSearchLibelle = new System.Windows.Forms.Label();
            this.txtSearchLibelle = new System.Windows.Forms.TextBox();
            this.lblSearchValue = new System.Windows.Forms.Label();
            this.nudSearchValue = new System.Windows.Forms.NumericUpDown();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgAnnees = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudValueAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSearchValue)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgAnnees)).BeginInit();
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
            this.lblLibelle.Text = "Libelle annee";
            // 
            // txtLibelleAnnee
            // 
            this.txtLibelleAnnee.Location = new System.Drawing.Point(20, 102);
            this.txtLibelleAnnee.Name = "txtLibelleAnnee";
            this.txtLibelleAnnee.Size = new System.Drawing.Size(300, 22);
            this.txtLibelleAnnee.TabIndex = 2;
            // 
            // lblValue
            // 
            this.lblValue.Location = new System.Drawing.Point(20, 138);
            this.lblValue.Name = "lblValue";
            this.lblValue.Size = new System.Drawing.Size(150, 23);
            this.lblValue.TabIndex = 3;
            this.lblValue.Text = "Valeur annee";
            // 
            // nudValueAnnee
            // 
            this.nudValueAnnee.Location = new System.Drawing.Point(20, 160);
            this.nudValueAnnee.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudValueAnnee.Minimum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.nudValueAnnee.Name = "nudValueAnnee";
            this.nudValueAnnee.Size = new System.Drawing.Size(300, 22);
            this.nudValueAnnee.TabIndex = 4;
            this.nudValueAnnee.Value = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            // 
            // btnAdd
            // 
            this.btnAdd.Location = new System.Drawing.Point(20, 202);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(95, 34);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "&Ajouter";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            // 
            // btnEdit
            // 
            this.btnEdit.Location = new System.Drawing.Point(122, 202);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(95, 34);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "&Modifier";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(225, 202);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(95, 34);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "&Supprimer";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // btnSelect
            // 
            this.btnSelect.Location = new System.Drawing.Point(20, 244);
            this.btnSelect.Name = "btnSelect";
            this.btnSelect.Size = new System.Drawing.Size(300, 34);
            this.btnSelect.TabIndex = 8;
            this.btnSelect.Text = "&Selectionner";
            this.btnSelect.UseVisualStyleBackColor = true;
            this.btnSelect.Click += new System.EventHandler(this.btnSelect_Click);
            // 
            // lblSearchLibelle
            // 
            this.lblSearchLibelle.Location = new System.Drawing.Point(350, 80);
            this.lblSearchLibelle.Name = "lblSearchLibelle";
            this.lblSearchLibelle.Size = new System.Drawing.Size(180, 23);
            this.lblSearchLibelle.TabIndex = 9;
            this.lblSearchLibelle.Text = "Recherche libelle";
            // 
            // txtSearchLibelle
            // 
            this.txtSearchLibelle.Location = new System.Drawing.Point(350, 102);
            this.txtSearchLibelle.Name = "txtSearchLibelle";
            this.txtSearchLibelle.Size = new System.Drawing.Size(260, 22);
            this.txtSearchLibelle.TabIndex = 10;
            // 
            // lblSearchValue
            // 
            this.lblSearchValue.Location = new System.Drawing.Point(620, 80);
            this.lblSearchValue.Name = "lblSearchValue";
            this.lblSearchValue.Size = new System.Drawing.Size(180, 23);
            this.lblSearchValue.TabIndex = 11;
            this.lblSearchValue.Text = "Recherche valeur";
            // 
            // nudSearchValue
            // 
            this.nudSearchValue.Location = new System.Drawing.Point(620, 102);
            this.nudSearchValue.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudSearchValue.Name = "nudSearchValue";
            this.nudSearchValue.Size = new System.Drawing.Size(260, 22);
            this.nudSearchValue.TabIndex = 12;
            // 
            // btnSearch
            // 
            this.btnSearch.Location = new System.Drawing.Point(890, 100);
            this.btnSearch.Name = "btnSearch";
            this.btnSearch.Size = new System.Drawing.Size(110, 30);
            this.btnSearch.TabIndex = 13;
            this.btnSearch.Text = "&Rechercher";
            this.btnSearch.UseVisualStyleBackColor = true;
            this.btnSearch.Click += new System.EventHandler(this.btnSearch_Click);
            // 
            // btnRefresh
            // 
            this.btnRefresh.Location = new System.Drawing.Point(1010, 100);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(110, 30);
            this.btnRefresh.TabIndex = 14;
            this.btnRefresh.Text = "&Actualiser";
            this.btnRefresh.UseVisualStyleBackColor = true;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // dgAnnees
            // 
            this.dgAnnees.AllowUserToAddRows = false;
            this.dgAnnees.AllowUserToDeleteRows = false;
            this.dgAnnees.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgAnnees.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgAnnees.Location = new System.Drawing.Point(350, 140);
            this.dgAnnees.MultiSelect = false;
            this.dgAnnees.Name = "dgAnnees";
            this.dgAnnees.ReadOnly = true;
            this.dgAnnees.RowHeadersWidth = 51;
            this.dgAnnees.RowTemplate.Height = 24;
            this.dgAnnees.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgAnnees.Size = new System.Drawing.Size(1020, 560);
            this.dgAnnees.TabIndex = 15;
            // 
            // frmAnneeAcademique
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 760);
            this.Controls.Add(this.dgAnnees);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.nudSearchValue);
            this.Controls.Add(this.lblSearchValue);
            this.Controls.Add(this.txtSearchLibelle);
            this.Controls.Add(this.lblSearchLibelle);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.nudValueAnnee);
            this.Controls.Add(this.lblValue);
            this.Controls.Add(this.txtLibelleAnnee);
            this.Controls.Add(this.lblLibelle);
            this.Controls.Add(this.btnRetour);
            this.Name = "frmAnneeAcademique";
            this.Text = "Annee academique";
            this.Load += new System.EventHandler(this.frmAnneeAcademique_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudValueAnnee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudSearchValue)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgAnnees)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox txtLibelleAnnee;
        private System.Windows.Forms.Label lblValue;
        private System.Windows.Forms.NumericUpDown nudValueAnnee;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Label lblSearchLibelle;
        private System.Windows.Forms.TextBox txtSearchLibelle;
        private System.Windows.Forms.Label lblSearchValue;
        private System.Windows.Forms.NumericUpDown nudSearchValue;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgAnnees;
    }
}
