namespace AppGestionCahierTexte.Views.Parametre
{
    partial class frmClasse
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
            this.txtLibelleClasse = new System.Windows.Forms.TextBox();
            this.lblAnnee = new System.Windows.Forms.Label();
            this.cbbAnneeClasse = new System.Windows.Forms.ComboBox();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.btnSelect = new System.Windows.Forms.Button();
            this.lblSearchClasse = new System.Windows.Forms.Label();
            this.txtSearchClasse = new System.Windows.Forms.TextBox();
            this.lblSearchAnnee = new System.Windows.Forms.Label();
            this.nudSearchAnnee = new System.Windows.Forms.NumericUpDown();
            this.btnSearch = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.dgClasses = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudSearchAnnee)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgClasses)).BeginInit();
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
            this.lblLibelle.Text = "Libelle classe";
            // 
            // txtLibelleClasse
            // 
            this.txtLibelleClasse.Location = new System.Drawing.Point(20, 102);
            this.txtLibelleClasse.Name = "txtLibelleClasse";
            this.txtLibelleClasse.Size = new System.Drawing.Size(300, 22);
            this.txtLibelleClasse.TabIndex = 2;
            // 
            // lblAnnee
            // 
            this.lblAnnee.Location = new System.Drawing.Point(20, 138);
            this.lblAnnee.Name = "lblAnnee";
            this.lblAnnee.Size = new System.Drawing.Size(150, 23);
            this.lblAnnee.TabIndex = 3;
            this.lblAnnee.Text = "Annee academique";
            // 
            // cbbAnneeClasse
            // 
            this.cbbAnneeClasse.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbAnneeClasse.FormattingEnabled = true;
            this.cbbAnneeClasse.Location = new System.Drawing.Point(20, 160);
            this.cbbAnneeClasse.Name = "cbbAnneeClasse";
            this.cbbAnneeClasse.Size = new System.Drawing.Size(300, 24);
            this.cbbAnneeClasse.TabIndex = 4;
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
            // lblSearchClasse
            // 
            this.lblSearchClasse.Location = new System.Drawing.Point(350, 80);
            this.lblSearchClasse.Name = "lblSearchClasse";
            this.lblSearchClasse.Size = new System.Drawing.Size(180, 23);
            this.lblSearchClasse.TabIndex = 9;
            this.lblSearchClasse.Text = "Recherche classe";
            // 
            // txtSearchClasse
            // 
            this.txtSearchClasse.Location = new System.Drawing.Point(350, 102);
            this.txtSearchClasse.Name = "txtSearchClasse";
            this.txtSearchClasse.Size = new System.Drawing.Size(260, 22);
            this.txtSearchClasse.TabIndex = 10;
            // 
            // lblSearchAnnee
            // 
            this.lblSearchAnnee.Location = new System.Drawing.Point(620, 80);
            this.lblSearchAnnee.Name = "lblSearchAnnee";
            this.lblSearchAnnee.Size = new System.Drawing.Size(180, 23);
            this.lblSearchAnnee.TabIndex = 11;
            this.lblSearchAnnee.Text = "Recherche annee";
            // 
            // nudSearchAnnee
            // 
            this.nudSearchAnnee.Location = new System.Drawing.Point(620, 102);
            this.nudSearchAnnee.Maximum = new decimal(new int[] {
            2100,
            0,
            0,
            0});
            this.nudSearchAnnee.Name = "nudSearchAnnee";
            this.nudSearchAnnee.Size = new System.Drawing.Size(260, 22);
            this.nudSearchAnnee.TabIndex = 12;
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
            // dgClasses
            // 
            this.dgClasses.AllowUserToAddRows = false;
            this.dgClasses.AllowUserToDeleteRows = false;
            this.dgClasses.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgClasses.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgClasses.Location = new System.Drawing.Point(350, 140);
            this.dgClasses.MultiSelect = false;
            this.dgClasses.Name = "dgClasses";
            this.dgClasses.ReadOnly = true;
            this.dgClasses.RowHeadersWidth = 51;
            this.dgClasses.RowTemplate.Height = 24;
            this.dgClasses.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgClasses.Size = new System.Drawing.Size(1020, 560);
            this.dgClasses.TabIndex = 15;
            // 
            // frmClasse
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 760);
            this.Controls.Add(this.dgClasses);
            this.Controls.Add(this.btnRefresh);
            this.Controls.Add(this.btnSearch);
            this.Controls.Add(this.nudSearchAnnee);
            this.Controls.Add(this.lblSearchAnnee);
            this.Controls.Add(this.txtSearchClasse);
            this.Controls.Add(this.lblSearchClasse);
            this.Controls.Add(this.btnSelect);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.cbbAnneeClasse);
            this.Controls.Add(this.lblAnnee);
            this.Controls.Add(this.txtLibelleClasse);
            this.Controls.Add(this.lblLibelle);
            this.Controls.Add(this.btnRetour);
            this.Name = "frmClasse";
            this.Text = "Classe";
            this.Load += new System.EventHandler(this.frmClasse_Load);
            ((System.ComponentModel.ISupportInitialize)(this.nudSearchAnnee)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgClasses)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.Label lblLibelle;
        private System.Windows.Forms.TextBox txtLibelleClasse;
        private System.Windows.Forms.Label lblAnnee;
        private System.Windows.Forms.ComboBox cbbAnneeClasse;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnSelect;
        private System.Windows.Forms.Label lblSearchClasse;
        private System.Windows.Forms.TextBox txtSearchClasse;
        private System.Windows.Forms.Label lblSearchAnnee;
        private System.Windows.Forms.NumericUpDown nudSearchAnnee;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridView dgClasses;
    }
}
