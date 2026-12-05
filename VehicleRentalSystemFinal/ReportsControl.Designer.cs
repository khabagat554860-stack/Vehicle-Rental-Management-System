namespace VehicleRentalSystemFinal
{
    partial class ReportsControl
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblReportsTabTitle = new System.Windows.Forms.Label();
            this.pnlStatVehicles = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStatVehicles = new System.Windows.Forms.Label();
            this.lblTitleStatVehicles = new System.Windows.Forms.Label();
            this.pnlStatActiveRentals = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStatActiveRentals = new System.Windows.Forms.Label();
            this.lblTitleStatActiveRentals = new System.Windows.Forms.Label();
            this.pnlStatRevenue = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStatRevenue = new System.Windows.Forms.Label();
            this.lblTitleStatRevenue = new System.Windows.Forms.Label();
            this.pnlDsaLogs = new Guna.UI2.WinForms.Guna2Panel();
            this.btnExportLog = new System.Windows.Forms.Button();
            this.lstDsaLogs = new System.Windows.Forms.ListBox();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDsaLogsTitle = new System.Windows.Forms.Label();
            this.pnlCompletedRentals = new Guna.UI2.WinForms.Guna2Panel();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCompletedRentalsTitle = new System.Windows.Forms.Label();
            this.pnlStatVehicles.SuspendLayout();
            this.pnlStatActiveRentals.SuspendLayout();
            this.pnlStatRevenue.SuspendLayout();
            this.pnlDsaLogs.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.pnlCompletedRentals.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblReportsTabTitle
            // 
            this.lblReportsTabTitle.AutoSize = true;
            this.lblReportsTabTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportsTabTitle.Location = new System.Drawing.Point(12, 9);
            this.lblReportsTabTitle.Name = "lblReportsTabTitle";
            this.lblReportsTabTitle.Size = new System.Drawing.Size(332, 21);
            this.lblReportsTabTitle.TabIndex = 0;
            this.lblReportsTabTitle.Text = "TAB: REPORTS & DSA ALGORITHM ANALYSIS";
            // 
            // pnlStatVehicles
            // 
            this.pnlStatVehicles.BackColor = System.Drawing.Color.White;
            this.pnlStatVehicles.Controls.Add(this.lblStatVehicles);
            this.pnlStatVehicles.Controls.Add(this.lblTitleStatVehicles);
            this.pnlStatVehicles.Location = new System.Drawing.Point(20, 50);
            this.pnlStatVehicles.Name = "pnlStatVehicles";
            this.pnlStatVehicles.Size = new System.Drawing.Size(296, 95);
            this.pnlStatVehicles.TabIndex = 1;
            // 
            // lblStatVehicles
            // 
            this.lblStatVehicles.AutoSize = true;
            this.lblStatVehicles.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatVehicles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblStatVehicles.Location = new System.Drawing.Point(18, 42);
            this.lblStatVehicles.Name = "lblStatVehicles";
            this.lblStatVehicles.Size = new System.Drawing.Size(33, 37);
            this.lblStatVehicles.TabIndex = 1;
            this.lblStatVehicles.Text = "0";
            // 
            // lblTitleStatVehicles
            // 
            this.lblTitleStatVehicles.AutoSize = true;
            this.lblTitleStatVehicles.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatVehicles.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatVehicles.Location = new System.Drawing.Point(18, 15);
            this.lblTitleStatVehicles.Name = "lblTitleStatVehicles";
            this.lblTitleStatVehicles.Size = new System.Drawing.Size(126, 25);
            this.lblTitleStatVehicles.TabIndex = 0;
            this.lblTitleStatVehicles.Text = "Total Vehicles";
            // 
            // pnlStatActiveRentals
            // 
            this.pnlStatActiveRentals.BackColor = System.Drawing.Color.White;
            this.pnlStatActiveRentals.Controls.Add(this.lblStatActiveRentals);
            this.pnlStatActiveRentals.Controls.Add(this.lblTitleStatActiveRentals);
            this.pnlStatActiveRentals.Location = new System.Drawing.Point(327, 50);
            this.pnlStatActiveRentals.Name = "pnlStatActiveRentals";
            this.pnlStatActiveRentals.Size = new System.Drawing.Size(296, 95);
            this.pnlStatActiveRentals.TabIndex = 2;
            // 
            // lblStatActiveRentals
            // 
            this.lblStatActiveRentals.AutoSize = true;
            this.lblStatActiveRentals.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatActiveRentals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblStatActiveRentals.Location = new System.Drawing.Point(18, 42);
            this.lblStatActiveRentals.Name = "lblStatActiveRentals";
            this.lblStatActiveRentals.Size = new System.Drawing.Size(33, 37);
            this.lblStatActiveRentals.TabIndex = 1;
            this.lblStatActiveRentals.Text = "0";
            // 
            // lblTitleStatActiveRentals
            // 
            this.lblTitleStatActiveRentals.AutoSize = true;
            this.lblTitleStatActiveRentals.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatActiveRentals.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatActiveRentals.Location = new System.Drawing.Point(18, 15);
            this.lblTitleStatActiveRentals.Name = "lblTitleStatActiveRentals";
            this.lblTitleStatActiveRentals.Size = new System.Drawing.Size(128, 25);
            this.lblTitleStatActiveRentals.TabIndex = 0;
            this.lblTitleStatActiveRentals.Text = "Active Rentals";
            // 
            // pnlStatRevenue
            // 
            this.pnlStatRevenue.BackColor = System.Drawing.Color.White;
            this.pnlStatRevenue.Controls.Add(this.lblStatRevenue);
            this.pnlStatRevenue.Controls.Add(this.lblTitleStatRevenue);
            this.pnlStatRevenue.Location = new System.Drawing.Point(634, 50);
            this.pnlStatRevenue.Name = "pnlStatRevenue";
            this.pnlStatRevenue.Size = new System.Drawing.Size(296, 95);
            this.pnlStatRevenue.TabIndex = 2;
            // 
            // lblStatRevenue
            // 
            this.lblStatRevenue.AutoSize = true;
            this.lblStatRevenue.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblStatRevenue.Location = new System.Drawing.Point(18, 42);
            this.lblStatRevenue.Name = "lblStatRevenue";
            this.lblStatRevenue.Size = new System.Drawing.Size(89, 37);
            this.lblStatRevenue.TabIndex = 1;
            this.lblStatRevenue.Text = "₱0.00";
            // 
            // lblTitleStatRevenue
            // 
            this.lblTitleStatRevenue.AutoSize = true;
            this.lblTitleStatRevenue.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatRevenue.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatRevenue.Location = new System.Drawing.Point(18, 15);
            this.lblTitleStatRevenue.Name = "lblTitleStatRevenue";
            this.lblTitleStatRevenue.Size = new System.Drawing.Size(128, 25);
            this.lblTitleStatRevenue.TabIndex = 0;
            this.lblTitleStatRevenue.Text = "Total Revenue";
            // 
            // pnlDsaLogs
            // 
            this.pnlDsaLogs.BackColor = System.Drawing.Color.White;
            this.pnlDsaLogs.Controls.Add(this.btnExportLog);
            this.pnlDsaLogs.Controls.Add(this.lstDsaLogs);
            this.pnlDsaLogs.Controls.Add(this.guna2Panel1);
            this.pnlDsaLogs.Location = new System.Drawing.Point(16, 165);
            this.pnlDsaLogs.Name = "pnlDsaLogs";
            this.pnlDsaLogs.Size = new System.Drawing.Size(290, 404);
            this.pnlDsaLogs.TabIndex = 3;
            // 
            // btnExportLog
            // 
            this.btnExportLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnExportLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportLog.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportLog.ForeColor = System.Drawing.Color.White;
            this.btnExportLog.Location = new System.Drawing.Point(175, 364);
            this.btnExportLog.Name = "btnExportLog";
            this.btnExportLog.Size = new System.Drawing.Size(100, 30);
            this.btnExportLog.TabIndex = 2;
            this.btnExportLog.Text = "Export Log";
            this.btnExportLog.UseVisualStyleBackColor = false;
            // 
            // lstDsaLogs
            // 
            this.lstDsaLogs.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lstDsaLogs.FormattingEnabled = true;
            this.lstDsaLogs.Location = new System.Drawing.Point(17, 57);
            this.lstDsaLogs.Name = "lstDsaLogs";
            this.lstDsaLogs.Size = new System.Drawing.Size(258, 301);
            this.lstDsaLogs.TabIndex = 1;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.lblDsaLogsTitle);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(290, 42);
            this.guna2Panel1.TabIndex = 0;
            // 
            // lblDsaLogsTitle
            // 
            this.lblDsaLogsTitle.AutoSize = true;
            this.lblDsaLogsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDsaLogsTitle.Location = new System.Drawing.Point(13, 11);
            this.lblDsaLogsTitle.Name = "lblDsaLogsTitle";
            this.lblDsaLogsTitle.Size = new System.Drawing.Size(161, 21);
            this.lblDsaLogsTitle.TabIndex = 1;
            this.lblDsaLogsTitle.Text = "DSA Execution Logs";
            // 
            // pnlCompletedRentals
            // 
            this.pnlCompletedRentals.BackColor = System.Drawing.Color.White;
            this.pnlCompletedRentals.Controls.Add(this.btnPrintReport);
            this.pnlCompletedRentals.Controls.Add(this.guna2Panel2);
            this.pnlCompletedRentals.Location = new System.Drawing.Point(327, 165);
            this.pnlCompletedRentals.Name = "pnlCompletedRentals";
            this.pnlCompletedRentals.Size = new System.Drawing.Size(603, 404);
            this.pnlCompletedRentals.TabIndex = 4;
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnPrintReport.ForeColor = System.Drawing.Color.White;
            this.btnPrintReport.Location = new System.Drawing.Point(486, 364);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(100, 30);
            this.btnPrintReport.TabIndex = 3;
            this.btnPrintReport.Text = "Print Report";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.Controls.Add(this.lblCompletedRentalsTitle);
            this.guna2Panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel2.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(603, 42);
            this.guna2Panel2.TabIndex = 0;
            // 
            // lblCompletedRentalsTitle
            // 
            this.lblCompletedRentalsTitle.AutoSize = true;
            this.lblCompletedRentalsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompletedRentalsTitle.Location = new System.Drawing.Point(19, 11);
            this.lblCompletedRentalsTitle.Name = "lblCompletedRentalsTitle";
            this.lblCompletedRentalsTitle.Size = new System.Drawing.Size(207, 21);
            this.lblCompletedRentalsTitle.TabIndex = 2;
            this.lblCompletedRentalsTitle.Text = "Completed Rental History";
            // 
            // ReportsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(954, 581);
            this.Controls.Add(this.pnlCompletedRentals);
            this.Controls.Add(this.pnlDsaLogs);
            this.Controls.Add(this.pnlStatRevenue);
            this.Controls.Add(this.pnlStatActiveRentals);
            this.Controls.Add(this.pnlStatVehicles);
            this.Controls.Add(this.lblReportsTabTitle);
            this.Name = "ReportsControl";
            this.Text = "ReportsControl";
            this.pnlStatVehicles.ResumeLayout(false);
            this.pnlStatVehicles.PerformLayout();
            this.pnlStatActiveRentals.ResumeLayout(false);
            this.pnlStatActiveRentals.PerformLayout();
            this.pnlStatRevenue.ResumeLayout(false);
            this.pnlStatRevenue.PerformLayout();
            this.pnlDsaLogs.ResumeLayout(false);
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.pnlCompletedRentals.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblReportsTabTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlStatVehicles;
        private System.Windows.Forms.Label lblStatVehicles;
        private System.Windows.Forms.Label lblTitleStatVehicles;
        private Guna.UI2.WinForms.Guna2Panel pnlStatActiveRentals;
        private System.Windows.Forms.Label lblStatActiveRentals;
        private System.Windows.Forms.Label lblTitleStatActiveRentals;
        private Guna.UI2.WinForms.Guna2Panel pnlStatRevenue;
        private System.Windows.Forms.Label lblStatRevenue;
        private System.Windows.Forms.Label lblTitleStatRevenue;
        private Guna.UI2.WinForms.Guna2Panel pnlDsaLogs;
        private Guna.UI2.WinForms.Guna2Panel pnlCompletedRentals;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
        private System.Windows.Forms.ListBox lstDsaLogs;
        private System.Windows.Forms.Label lblDsaLogsTitle;
        private System.Windows.Forms.Button btnExportLog;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Label lblCompletedRentalsTitle;
    }
}