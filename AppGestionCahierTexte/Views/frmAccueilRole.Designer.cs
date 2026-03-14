namespace AppGestionCahierTexte.Views
{
    partial class frmAccueilRole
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
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.pnlBody = new System.Windows.Forms.TableLayoutPanel();
            this.pnlSummary = new System.Windows.Forms.Panel();
            this.lblHint = new System.Windows.Forms.Label();
            this.lblMessage = new System.Windows.Forms.Label();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.pnlActionsHost = new System.Windows.Forms.Panel();
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.lblActionsTitle = new System.Windows.Forms.Label();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblRole = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.pnlBody.SuspendLayout();
            this.pnlSummary.SuspendLayout();
            this.pnlActionsHost.SuspendLayout();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(242)))), ((int)(((byte)(248)))));
            this.pnlRoot.Controls.Add(this.pnlBody);
            this.pnlRoot.Controls.Add(this.pnlHeader);
            this.pnlRoot.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlRoot.Location = new System.Drawing.Point(0, 0);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(28, 24, 28, 24);
            this.pnlRoot.Size = new System.Drawing.Size(1200, 800);
            this.pnlRoot.TabIndex = 0;
            // 
            // pnlBody
            // 
            this.pnlBody.BackColor = System.Drawing.Color.Transparent;
            this.pnlBody.ColumnCount = 2;
            this.pnlBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 36F));
            this.pnlBody.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 64F));
            this.pnlBody.Controls.Add(this.pnlSummary, 0, 0);
            this.pnlBody.Controls.Add(this.pnlActionsHost, 1, 0);
            this.pnlBody.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlBody.Location = new System.Drawing.Point(28, 126);
            this.pnlBody.Name = "pnlBody";
            this.pnlBody.Padding = new System.Windows.Forms.Padding(0, 22, 0, 0);
            this.pnlBody.RowCount = 1;
            this.pnlBody.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.pnlBody.Size = new System.Drawing.Size(1144, 650);
            this.pnlBody.TabIndex = 1;
            // 
            // pnlSummary
            // 
            this.pnlSummary.BackColor = System.Drawing.Color.White;
            this.pnlSummary.Controls.Add(this.lblHint);
            this.pnlSummary.Controls.Add(this.lblMessage);
            this.pnlSummary.Controls.Add(this.lblSummaryTitle);
            this.pnlSummary.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlSummary.Location = new System.Drawing.Point(0, 22);
            this.pnlSummary.Margin = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.pnlSummary.Name = "pnlSummary";
            this.pnlSummary.Size = new System.Drawing.Size(393, 628);
            this.pnlSummary.TabIndex = 0;
            // 
            // lblHint
            // 
            this.lblHint.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(115)))), ((int)(((byte)(124)))), ((int)(((byte)(143)))));
            this.lblHint.Location = new System.Drawing.Point(24, 270);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(310, 70);
            this.lblHint.TabIndex = 2;
            this.lblHint.Text = "Selectionnez une action a droite pour ouvrir le module correspondant.";
            // 
            // lblMessage
            // 
            this.lblMessage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(72)))), ((int)(((byte)(84)))), ((int)(((byte)(102)))));
            this.lblMessage.Location = new System.Drawing.Point(24, 68);
            this.lblMessage.Name = "lblMessage";
            this.lblMessage.Size = new System.Drawing.Size(320, 180);
            this.lblMessage.TabIndex = 1;
            this.lblMessage.Text = "Message";
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(24, 22);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(260, 32);
            this.lblSummaryTitle.TabIndex = 0;
            this.lblSummaryTitle.Text = "Vue d'ensemble";
            // 
            // pnlActionsHost
            // 
            this.pnlActionsHost.BackColor = System.Drawing.Color.White;
            this.pnlActionsHost.Controls.Add(this.pnlButtons);
            this.pnlActionsHost.Controls.Add(this.lblActionsTitle);
            this.pnlActionsHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlActionsHost.Location = new System.Drawing.Point(429, 22);
            this.pnlActionsHost.Margin = new System.Windows.Forms.Padding(18, 0, 0, 0);
            this.pnlActionsHost.Name = "pnlActionsHost";
            this.pnlActionsHost.Size = new System.Drawing.Size(715, 628);
            this.pnlActionsHost.TabIndex = 1;
            // 
            // pnlButtons
            // 
            this.pnlButtons.BackColor = System.Drawing.Color.White;
            this.pnlButtons.Location = new System.Drawing.Point(24, 70);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(650, 360);
            this.pnlButtons.TabIndex = 1;
            // 
            // lblActionsTitle
            // 
            this.lblActionsTitle.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblActionsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblActionsTitle.Location = new System.Drawing.Point(24, 22);
            this.lblActionsTitle.Name = "lblActionsTitle";
            this.lblActionsTitle.Size = new System.Drawing.Size(260, 32);
            this.lblActionsTitle.TabIndex = 0;
            this.lblActionsTitle.Text = "Actions disponibles";
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.White;
            this.pnlHeader.Controls.Add(this.lblRole);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(28, 24);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1144, 102);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(87)))), ((int)(((byte)(96)))), ((int)(((byte)(114)))));
            this.lblRole.Location = new System.Drawing.Point(26, 58);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(520, 28);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "Session active : NonDefini";
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(43)))), ((int)(((byte)(77)))));
            this.lblTitle.Location = new System.Drawing.Point(24, 18);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(420, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Tableau de bord";
            // 
            // frmAccueilRole
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 800);
            this.Controls.Add(this.pnlRoot);
            this.Name = "frmAccueilRole";
            this.Text = "Accueil";
            this.pnlRoot.ResumeLayout(false);
            this.pnlBody.ResumeLayout(false);
            this.pnlSummary.ResumeLayout(false);
            this.pnlActionsHost.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.TableLayoutPanel pnlBody;
        private System.Windows.Forms.Panel pnlSummary;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.Label lblMessage;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Panel pnlActionsHost;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Label lblActionsTitle;
        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblTitle;
    }
}
