namespace AppGestionCahierTexte.Views
{
    partial class frmConsultationRole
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
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnExportPdf = new System.Windows.Forms.Button();
            this.btnRetour = new System.Windows.Forms.Button();
            this.tabMain = new System.Windows.Forms.TabControl();
            this.tabSyllabus = new System.Windows.Forms.TabPage();
            this.dgSyllabus = new System.Windows.Forms.DataGridView();
            this.tabDetailsSyllabus = new System.Windows.Forms.TabPage();
            this.dgDetailsSyllabus = new System.Windows.Forms.DataGridView();
            this.tabCahier = new System.Windows.Forms.TabPage();
            this.dgCahier = new System.Windows.Forms.DataGridView();
            this.pnlHeader.SuspendLayout();
            this.tabMain.SuspendLayout();
            this.tabSyllabus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgSyllabus)).BeginInit();
            this.tabDetailsSyllabus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgDetailsSyllabus)).BeginInit();
            this.tabCahier.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgCahier)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.btnExportPdf);
            this.pnlHeader.Controls.Add(this.btnRetour);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1550, 58);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnExportPdf
            // 
            this.btnExportPdf.Location = new System.Drawing.Point(250, 13);
            this.btnExportPdf.Name = "btnExportPdf";
            this.btnExportPdf.Size = new System.Drawing.Size(280, 32);
            this.btnExportPdf.TabIndex = 1;
            this.btnExportPdf.Text = "Telecharger PDF du cahier";
            this.btnExportPdf.UseVisualStyleBackColor = true;
            this.btnExportPdf.Click += new System.EventHandler(this.btnExportCahierPdf_Click);
            // 
            // btnRetour
            // 
            this.btnRetour.Location = new System.Drawing.Point(16, 13);
            this.btnRetour.Name = "btnRetour";
            this.btnRetour.Size = new System.Drawing.Size(220, 32);
            this.btnRetour.TabIndex = 0;
            this.btnRetour.Text = "Retour tableau de bord";
            this.btnRetour.UseVisualStyleBackColor = true;
            this.btnRetour.Click += new System.EventHandler(this.btnRetour_Click);
            // 
            // tabMain
            // 
            this.tabMain.Controls.Add(this.tabSyllabus);
            this.tabMain.Controls.Add(this.tabDetailsSyllabus);
            this.tabMain.Controls.Add(this.tabCahier);
            this.tabMain.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabMain.Location = new System.Drawing.Point(0, 58);
            this.tabMain.Name = "tabMain";
            this.tabMain.SelectedIndex = 0;
            this.tabMain.Size = new System.Drawing.Size(1550, 762);
            this.tabMain.TabIndex = 1;
            // 
            // tabSyllabus
            // 
            this.tabSyllabus.Controls.Add(this.dgSyllabus);
            this.tabSyllabus.Location = new System.Drawing.Point(4, 25);
            this.tabSyllabus.Name = "tabSyllabus";
            this.tabSyllabus.Padding = new System.Windows.Forms.Padding(3);
            this.tabSyllabus.Size = new System.Drawing.Size(1542, 733);
            this.tabSyllabus.TabIndex = 0;
            this.tabSyllabus.Text = "Syllabus";
            this.tabSyllabus.UseVisualStyleBackColor = true;
            // 
            // dgSyllabus
            // 
            this.dgSyllabus.AllowUserToAddRows = false;
            this.dgSyllabus.AllowUserToDeleteRows = false;
            this.dgSyllabus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgSyllabus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgSyllabus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgSyllabus.Location = new System.Drawing.Point(3, 3);
            this.dgSyllabus.MultiSelect = false;
            this.dgSyllabus.Name = "dgSyllabus";
            this.dgSyllabus.ReadOnly = true;
            this.dgSyllabus.RowHeadersWidth = 51;
            this.dgSyllabus.RowTemplate.Height = 24;
            this.dgSyllabus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgSyllabus.Size = new System.Drawing.Size(1536, 727);
            this.dgSyllabus.TabIndex = 0;
            this.dgSyllabus.SelectionChanged += new System.EventHandler(this.dgSyllabus_SelectionChanged);
            // 
            // tabDetailsSyllabus
            // 
            this.tabDetailsSyllabus.Controls.Add(this.dgDetailsSyllabus);
            this.tabDetailsSyllabus.Location = new System.Drawing.Point(4, 25);
            this.tabDetailsSyllabus.Name = "tabDetailsSyllabus";
            this.tabDetailsSyllabus.Padding = new System.Windows.Forms.Padding(3);
            this.tabDetailsSyllabus.Size = new System.Drawing.Size(1542, 733);
            this.tabDetailsSyllabus.TabIndex = 1;
            this.tabDetailsSyllabus.Text = "Details syllabus";
            this.tabDetailsSyllabus.UseVisualStyleBackColor = true;
            // 
            // dgDetailsSyllabus
            // 
            this.dgDetailsSyllabus.AllowUserToAddRows = false;
            this.dgDetailsSyllabus.AllowUserToDeleteRows = false;
            this.dgDetailsSyllabus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgDetailsSyllabus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgDetailsSyllabus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgDetailsSyllabus.Location = new System.Drawing.Point(3, 3);
            this.dgDetailsSyllabus.MultiSelect = false;
            this.dgDetailsSyllabus.Name = "dgDetailsSyllabus";
            this.dgDetailsSyllabus.ReadOnly = true;
            this.dgDetailsSyllabus.RowHeadersWidth = 51;
            this.dgDetailsSyllabus.RowTemplate.Height = 24;
            this.dgDetailsSyllabus.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgDetailsSyllabus.Size = new System.Drawing.Size(1536, 727);
            this.dgDetailsSyllabus.TabIndex = 0;
            // 
            // tabCahier
            // 
            this.tabCahier.Controls.Add(this.dgCahier);
            this.tabCahier.Location = new System.Drawing.Point(4, 25);
            this.tabCahier.Name = "tabCahier";
            this.tabCahier.Padding = new System.Windows.Forms.Padding(3);
            this.tabCahier.Size = new System.Drawing.Size(1542, 733);
            this.tabCahier.TabIndex = 2;
            this.tabCahier.Text = "Cahier de texte";
            this.tabCahier.UseVisualStyleBackColor = true;
            // 
            // dgCahier
            // 
            this.dgCahier.AllowUserToAddRows = false;
            this.dgCahier.AllowUserToDeleteRows = false;
            this.dgCahier.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgCahier.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgCahier.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgCahier.Location = new System.Drawing.Point(3, 3);
            this.dgCahier.MultiSelect = false;
            this.dgCahier.Name = "dgCahier";
            this.dgCahier.ReadOnly = true;
            this.dgCahier.RowHeadersWidth = 51;
            this.dgCahier.RowTemplate.Height = 24;
            this.dgCahier.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgCahier.Size = new System.Drawing.Size(1536, 727);
            this.dgCahier.TabIndex = 0;
            // 
            // frmConsultationRole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1550, 820);
            this.Controls.Add(this.tabMain);
            this.Controls.Add(this.pnlHeader);
            this.Name = "frmConsultationRole";
            this.Text = "Consultation";
            this.pnlHeader.ResumeLayout(false);
            this.tabMain.ResumeLayout(false);
            this.tabSyllabus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgSyllabus)).EndInit();
            this.tabDetailsSyllabus.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgDetailsSyllabus)).EndInit();
            this.tabCahier.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgCahier)).EndInit();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnExportPdf;
        private System.Windows.Forms.Button btnRetour;
        private System.Windows.Forms.TabControl tabMain;
        private System.Windows.Forms.TabPage tabSyllabus;
        private System.Windows.Forms.TabPage tabDetailsSyllabus;
        private System.Windows.Forms.TabPage tabCahier;
        private System.Windows.Forms.DataGridView dgSyllabus;
        private System.Windows.Forms.DataGridView dgDetailsSyllabus;
        private System.Windows.Forms.DataGridView dgCahier;
    }
}
