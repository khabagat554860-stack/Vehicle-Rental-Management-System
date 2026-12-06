namespace VehicleRentalSystemFinal
{
    partial class MainDashboardForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainDashboardForm));
            this.pnlTop = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnNavSettings = new System.Windows.Forms.Button();
            this.btnNavReports = new System.Windows.Forms.Button();
            this.btnNavRentals = new System.Windows.Forms.Button();
            this.btnNavCustomers = new System.Windows.Forms.Button();
            this.btnNavVehicles = new System.Windows.Forms.Button();
            this.pnlContent = new Guna.UI2.WinForms.Guna2Panel();
            this.lblReportsTabTitle = new System.Windows.Forms.Label();
            this.pnlStatVehicles = new Guna.UI2.WinForms.Guna2Panel();
            this.lblTitleStatVehicles = new System.Windows.Forms.Label();
            this.lblStatVehicles = new System.Windows.Forms.Label();
            this.pnlStatActiveRentals = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStatActiveRentals = new System.Windows.Forms.Label();
            this.lblTitleStatActiveRentals = new System.Windows.Forms.Label();
            this.pnlStatRevenue = new Guna.UI2.WinForms.Guna2Panel();
            this.lblStatRevenue = new System.Windows.Forms.Label();
            this.lblTitleStatRevenue = new System.Windows.Forms.Label();
            this.pnlDsaLogs = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDsaLogsTitle = new System.Windows.Forms.Label();
            this.lstDsaLogs = new System.Windows.Forms.ListBox();
            this.btnExportLog = new System.Windows.Forms.Button();
            this.pnlCompletedRentals = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCompletedRentalsTitle = new System.Windows.Forms.Label();
            this.btnPrintReport = new System.Windows.Forms.Button();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2CirclePictureBox2 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.guna2CirclePictureBox3 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel2 = new System.Windows.Forms.Panel();
            this.pnlTop.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.pnlContent.SuspendLayout();
            this.pnlStatVehicles.SuspendLayout();
            this.pnlStatActiveRentals.SuspendLayout();
            this.pnlStatRevenue.SuspendLayout();
            this.pnlDsaLogs.SuspendLayout();
            this.pnlCompletedRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox3)).BeginInit();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlTop.Controls.Add(this.lblDbStatus);
            this.pnlTop.Controls.Add(this.label1);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Margin = new System.Windows.Forms.Padding(5);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1370, 55);
            this.pnlTop.TabIndex = 0;
            // 
            // lblDbStatus
            // 
            this.lblDbStatus.AutoSize = true;
            this.lblDbStatus.BackColor = System.Drawing.Color.White;
            this.lblDbStatus.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDbStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(34)))), ((int)(((byte)(197)))), ((int)(((byte)(94)))));
            this.lblDbStatus.Location = new System.Drawing.Point(1190, 26);
            this.lblDbStatus.Name = "lblDbStatus";
            this.lblDbStatus.Padding = new System.Windows.Forms.Padding(6, 0, 0, 0);
            this.lblDbStatus.Size = new System.Drawing.Size(144, 15);
            this.lblDbStatus.TabIndex = 1;
            this.lblDbStatus.Text = "● Status: DB Connected";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(342, 23);
            this.label1.TabIndex = 0;
            this.label1.Text = "VEHICLE RENTAL MANAGEMENT SYSTEM";
            // 
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlSidebar.Controls.Add(this.btnExit);
            this.pnlSidebar.Controls.Add(this.btnNavSettings);
            this.pnlSidebar.Controls.Add(this.btnNavReports);
            this.pnlSidebar.Controls.Add(this.btnNavRentals);
            this.pnlSidebar.Controls.Add(this.btnNavCustomers);
            this.pnlSidebar.Controls.Add(this.btnNavVehicles);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 55);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(5);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(210, 693);
            this.pnlSidebar.TabIndex = 1;
            // 
            // btnExit
            // 
            this.btnExit.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExit.Location = new System.Drawing.Point(0, 645);
            this.btnExit.Name = "btnExit";
            this.btnExit.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnExit.Size = new System.Drawing.Size(210, 48);
            this.btnExit.TabIndex = 5;
            this.btnExit.Text = "Exit";
            this.btnExit.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnExit.UseVisualStyleBackColor = true;
            // 
            // btnNavSettings
            // 
            this.btnNavSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavSettings.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavSettings.Location = new System.Drawing.Point(0, 216);
            this.btnNavSettings.Name = "btnNavSettings";
            this.btnNavSettings.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavSettings.Size = new System.Drawing.Size(210, 48);
            this.btnNavSettings.TabIndex = 4;
            this.btnNavSettings.Text = "Settings";
            this.btnNavSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavSettings.UseVisualStyleBackColor = true;
            // 
            // btnNavReports
            // 
            this.btnNavReports.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavReports.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavReports.Location = new System.Drawing.Point(0, 162);
            this.btnNavReports.Name = "btnNavReports";
            this.btnNavReports.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavReports.Size = new System.Drawing.Size(210, 48);
            this.btnNavReports.TabIndex = 3;
            this.btnNavReports.Text = "Reports";
            this.btnNavReports.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavReports.UseVisualStyleBackColor = true;
            // 
            // btnNavRentals
            // 
            this.btnNavRentals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavRentals.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavRentals.Location = new System.Drawing.Point(0, 108);
            this.btnNavRentals.Name = "btnNavRentals";
            this.btnNavRentals.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavRentals.Size = new System.Drawing.Size(210, 48);
            this.btnNavRentals.TabIndex = 2;
            this.btnNavRentals.Text = "Rentals";
            this.btnNavRentals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavRentals.UseVisualStyleBackColor = true;
            // 
            // btnNavCustomers
            // 
            this.btnNavCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavCustomers.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavCustomers.Location = new System.Drawing.Point(0, 54);
            this.btnNavCustomers.Name = "btnNavCustomers";
            this.btnNavCustomers.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavCustomers.Size = new System.Drawing.Size(210, 48);
            this.btnNavCustomers.TabIndex = 1;
            this.btnNavCustomers.Text = "Customers";
            this.btnNavCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavCustomers.UseVisualStyleBackColor = true;
            // 
            // btnNavVehicles
            // 
            this.btnNavVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNavVehicles.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnNavVehicles.Location = new System.Drawing.Point(0, 0);
            this.btnNavVehicles.Name = "btnNavVehicles";
            this.btnNavVehicles.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnNavVehicles.Size = new System.Drawing.Size(210, 48);
            this.btnNavVehicles.TabIndex = 0;
            this.btnNavVehicles.Text = "Vehicles";
            this.btnNavVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnNavVehicles.UseVisualStyleBackColor = true;
            // 
            // pnlContent
            // 
            this.pnlContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.pnlContent.Controls.Add(this.pnlCompletedRentals);
            this.pnlContent.Controls.Add(this.pnlDsaLogs);
            this.pnlContent.Controls.Add(this.pnlStatRevenue);
            this.pnlContent.Controls.Add(this.pnlStatActiveRentals);
            this.pnlContent.Controls.Add(this.pnlStatVehicles);
            this.pnlContent.Controls.Add(this.lblReportsTabTitle);
            this.pnlContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlContent.Location = new System.Drawing.Point(210, 55);
            this.pnlContent.Name = "pnlContent";
            this.pnlContent.Size = new System.Drawing.Size(1160, 693);
            this.pnlContent.TabIndex = 2;
            // 
            // lblReportsTabTitle
            // 
            this.lblReportsTabTitle.AutoSize = true;
            this.lblReportsTabTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportsTabTitle.ForeColor = System.Drawing.Color.Black;
            this.lblReportsTabTitle.Location = new System.Drawing.Point(20, 15);
            this.lblReportsTabTitle.Name = "lblReportsTabTitle";
            this.lblReportsTabTitle.Size = new System.Drawing.Size(332, 21);
            this.lblReportsTabTitle.TabIndex = 0;
            this.lblReportsTabTitle.Text = "TAB: REPORTS & DSA ALGORITHM ANALYSIS";
            // 
            // pnlStatVehicles
            // 
            this.pnlStatVehicles.BackColor = System.Drawing.Color.White;
            this.pnlStatVehicles.Controls.Add(this.guna2CirclePictureBox1);
            this.pnlStatVehicles.Controls.Add(this.lblStatVehicles);
            this.pnlStatVehicles.Controls.Add(this.lblTitleStatVehicles);
            this.pnlStatVehicles.Location = new System.Drawing.Point(20, 50);
            this.pnlStatVehicles.Name = "pnlStatVehicles";
            this.pnlStatVehicles.Size = new System.Drawing.Size(360, 105);
            this.pnlStatVehicles.TabIndex = 1;
            // 
            // lblTitleStatVehicles
            // 
            this.lblTitleStatVehicles.AutoSize = true;
            this.lblTitleStatVehicles.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatVehicles.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatVehicles.Location = new System.Drawing.Point(20, 18);
            this.lblTitleStatVehicles.Name = "lblTitleStatVehicles";
            this.lblTitleStatVehicles.Size = new System.Drawing.Size(146, 30);
            this.lblTitleStatVehicles.TabIndex = 0;
            this.lblTitleStatVehicles.Text = "Total Vehicles";
            // 
            // lblStatVehicles
            // 
            this.lblStatVehicles.AutoSize = true;
            this.lblStatVehicles.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatVehicles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblStatVehicles.Location = new System.Drawing.Point(18, 56);
            this.lblStatVehicles.Name = "lblStatVehicles";
            this.lblStatVehicles.Size = new System.Drawing.Size(34, 40);
            this.lblStatVehicles.TabIndex = 1;
            this.lblStatVehicles.Text = "0";
            // 
            // pnlStatActiveRentals
            // 
            this.pnlStatActiveRentals.BackColor = System.Drawing.Color.White;
            this.pnlStatActiveRentals.Controls.Add(this.guna2CirclePictureBox2);
            this.pnlStatActiveRentals.Controls.Add(this.lblStatActiveRentals);
            this.pnlStatActiveRentals.Controls.Add(this.lblTitleStatActiveRentals);
            this.pnlStatActiveRentals.Location = new System.Drawing.Point(400, 50);
            this.pnlStatActiveRentals.Name = "pnlStatActiveRentals";
            this.pnlStatActiveRentals.Size = new System.Drawing.Size(360, 105);
            this.pnlStatActiveRentals.TabIndex = 2;
            // 
            // lblStatActiveRentals
            // 
            this.lblStatActiveRentals.AutoSize = true;
            this.lblStatActiveRentals.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatActiveRentals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblStatActiveRentals.Location = new System.Drawing.Point(18, 56);
            this.lblStatActiveRentals.Name = "lblStatActiveRentals";
            this.lblStatActiveRentals.Size = new System.Drawing.Size(34, 40);
            this.lblStatActiveRentals.TabIndex = 1;
            this.lblStatActiveRentals.Text = "0";
            // 
            // lblTitleStatActiveRentals
            // 
            this.lblTitleStatActiveRentals.AutoSize = true;
            this.lblTitleStatActiveRentals.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatActiveRentals.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatActiveRentals.Location = new System.Drawing.Point(20, 18);
            this.lblTitleStatActiveRentals.Name = "lblTitleStatActiveRentals";
            this.lblTitleStatActiveRentals.Size = new System.Drawing.Size(151, 30);
            this.lblTitleStatActiveRentals.TabIndex = 0;
            this.lblTitleStatActiveRentals.Text = "Active Rentals";
            // 
            // pnlStatRevenue
            // 
            this.pnlStatRevenue.BackColor = System.Drawing.Color.White;
            this.pnlStatRevenue.Controls.Add(this.guna2CirclePictureBox3);
            this.pnlStatRevenue.Controls.Add(this.lblStatRevenue);
            this.pnlStatRevenue.Controls.Add(this.lblTitleStatRevenue);
            this.pnlStatRevenue.Location = new System.Drawing.Point(780, 50);
            this.pnlStatRevenue.Name = "pnlStatRevenue";
            this.pnlStatRevenue.Size = new System.Drawing.Size(360, 105);
            this.pnlStatRevenue.TabIndex = 2;
            // 
            // lblStatRevenue
            // 
            this.lblStatRevenue.AutoSize = true;
            this.lblStatRevenue.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblStatRevenue.Location = new System.Drawing.Point(18, 56);
            this.lblStatRevenue.Name = "lblStatRevenue";
            this.lblStatRevenue.Size = new System.Drawing.Size(95, 40);
            this.lblStatRevenue.TabIndex = 1;
            this.lblStatRevenue.Text = "₱0.00";
            // 
            // lblTitleStatRevenue
            // 
            this.lblTitleStatRevenue.AutoSize = true;
            this.lblTitleStatRevenue.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatRevenue.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatRevenue.Location = new System.Drawing.Point(20, 18);
            this.lblTitleStatRevenue.Name = "lblTitleStatRevenue";
            this.lblTitleStatRevenue.Size = new System.Drawing.Size(150, 30);
            this.lblTitleStatRevenue.TabIndex = 0;
            this.lblTitleStatRevenue.Text = "Total Revenue";
            // 
            // pnlDsaLogs
            // 
            this.pnlDsaLogs.BackColor = System.Drawing.Color.White;
            this.pnlDsaLogs.Controls.Add(this.panel1);
            this.pnlDsaLogs.Controls.Add(this.btnExportLog);
            this.pnlDsaLogs.Controls.Add(this.lstDsaLogs);
            this.pnlDsaLogs.Location = new System.Drawing.Point(20, 175);
            this.pnlDsaLogs.Name = "pnlDsaLogs";
            this.pnlDsaLogs.Size = new System.Drawing.Size(360, 495);
            this.pnlDsaLogs.TabIndex = 3;
            // 
            // lblDsaLogsTitle
            // 
            this.lblDsaLogsTitle.AutoSize = true;
            this.lblDsaLogsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDsaLogsTitle.ForeColor = System.Drawing.Color.Black;
            this.lblDsaLogsTitle.Location = new System.Drawing.Point(16, 14);
            this.lblDsaLogsTitle.Name = "lblDsaLogsTitle";
            this.lblDsaLogsTitle.Size = new System.Drawing.Size(161, 21);
            this.lblDsaLogsTitle.TabIndex = 0;
            this.lblDsaLogsTitle.Text = "DSA Execution Logs";
            // 
            // lstDsaLogs
            // 
            this.lstDsaLogs.FormattingEnabled = true;
            this.lstDsaLogs.ItemHeight = 23;
            this.lstDsaLogs.Location = new System.Drawing.Point(20, 52);
            this.lstDsaLogs.Name = "lstDsaLogs";
            this.lstDsaLogs.Size = new System.Drawing.Size(320, 372);
            this.lstDsaLogs.TabIndex = 1;
            // 
            // btnExportLog
            // 
            this.btnExportLog.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnExportLog.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportLog.Location = new System.Drawing.Point(20, 440);
            this.btnExportLog.Name = "btnExportLog";
            this.btnExportLog.Size = new System.Drawing.Size(320, 40);
            this.btnExportLog.TabIndex = 2;
            this.btnExportLog.Text = "Export Log";
            this.btnExportLog.UseVisualStyleBackColor = false;
            // 
            // pnlCompletedRentals
            // 
            this.pnlCompletedRentals.BackColor = System.Drawing.Color.White;
            this.pnlCompletedRentals.Controls.Add(this.panel2);
            this.pnlCompletedRentals.Controls.Add(this.btnPrintReport);
            this.pnlCompletedRentals.Location = new System.Drawing.Point(400, 175);
            this.pnlCompletedRentals.Name = "pnlCompletedRentals";
            this.pnlCompletedRentals.Size = new System.Drawing.Size(740, 495);
            this.pnlCompletedRentals.TabIndex = 4;
            // 
            // lblCompletedRentalsTitle
            // 
            this.lblCompletedRentalsTitle.AutoSize = true;
            this.lblCompletedRentalsTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCompletedRentalsTitle.ForeColor = System.Drawing.Color.Black;
            this.lblCompletedRentalsTitle.Location = new System.Drawing.Point(21, 14);
            this.lblCompletedRentalsTitle.Name = "lblCompletedRentalsTitle";
            this.lblCompletedRentalsTitle.Size = new System.Drawing.Size(207, 21);
            this.lblCompletedRentalsTitle.TabIndex = 1;
            this.lblCompletedRentalsTitle.Text = "Completed Rental History";
            // 
            // btnPrintReport
            // 
            this.btnPrintReport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnPrintReport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrintReport.Location = new System.Drawing.Point(550, 440);
            this.btnPrintReport.Name = "btnPrintReport";
            this.btnPrintReport.Size = new System.Drawing.Size(170, 40);
            this.btnPrintReport.TabIndex = 2;
            this.btnPrintReport.Text = "Print Report";
            this.btnPrintReport.UseVisualStyleBackColor = false;
            // 
            // guna2CirclePictureBox1
            // 
            this.guna2CirclePictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox1.Image")));
            this.guna2CirclePictureBox1.ImageRotate = 0F;
            this.guna2CirclePictureBox1.Location = new System.Drawing.Point(244, 4);
            this.guna2CirclePictureBox1.Name = "guna2CirclePictureBox1";
            this.guna2CirclePictureBox1.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox1.Size = new System.Drawing.Size(113, 98);
            this.guna2CirclePictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2CirclePictureBox1.TabIndex = 2;
            this.guna2CirclePictureBox1.TabStop = false;
            // 
            // guna2CirclePictureBox2
            // 
            this.guna2CirclePictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox2.Image")));
            this.guna2CirclePictureBox2.ImageRotate = 0F;
            this.guna2CirclePictureBox2.Location = new System.Drawing.Point(244, 3);
            this.guna2CirclePictureBox2.Name = "guna2CirclePictureBox2";
            this.guna2CirclePictureBox2.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox2.Size = new System.Drawing.Size(113, 98);
            this.guna2CirclePictureBox2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2CirclePictureBox2.TabIndex = 3;
            this.guna2CirclePictureBox2.TabStop = false;
            // 
            // guna2CirclePictureBox3
            // 
            this.guna2CirclePictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("guna2CirclePictureBox3.Image")));
            this.guna2CirclePictureBox3.ImageRotate = 0F;
            this.guna2CirclePictureBox3.Location = new System.Drawing.Point(244, 4);
            this.guna2CirclePictureBox3.Name = "guna2CirclePictureBox3";
            this.guna2CirclePictureBox3.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.guna2CirclePictureBox3.Size = new System.Drawing.Size(113, 98);
            this.guna2CirclePictureBox3.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.guna2CirclePictureBox3.TabIndex = 3;
            this.guna2CirclePictureBox3.TabStop = false;
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.lblDsaLogsTitle);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(360, 45);
            this.panel1.TabIndex = 3;
            // 
            // panel2
            // 
            this.panel2.Controls.Add(this.lblCompletedRentalsTitle);
            this.panel2.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel2.Location = new System.Drawing.Point(0, 0);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(740, 45);
            this.panel2.TabIndex = 4;
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1370, 748);
            this.Controls.Add(this.pnlContent);
            this.Controls.Add(this.pnlSidebar);
            this.Controls.Add(this.pnlTop);
            this.Font = new System.Drawing.Font("Segoe UI", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.Margin = new System.Windows.Forms.Padding(5);
            this.Name = "MainDashboardForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vehicle Rental Management System";
            this.pnlTop.ResumeLayout(false);
            this.pnlTop.PerformLayout();
            this.pnlSidebar.ResumeLayout(false);
            this.pnlContent.ResumeLayout(false);
            this.pnlContent.PerformLayout();
            this.pnlStatVehicles.ResumeLayout(false);
            this.pnlStatVehicles.PerformLayout();
            this.pnlStatActiveRentals.ResumeLayout(false);
            this.pnlStatActiveRentals.PerformLayout();
            this.pnlStatRevenue.ResumeLayout(false);
            this.pnlStatRevenue.PerformLayout();
            this.pnlDsaLogs.ResumeLayout(false);
            this.pnlCompletedRentals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox3)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Label lblDbStatus;
        private System.Windows.Forms.Label label1;
        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private System.Windows.Forms.Button btnNavVehicles;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnNavSettings;
        private System.Windows.Forms.Button btnNavReports;
        private System.Windows.Forms.Button btnNavRentals;
        private System.Windows.Forms.Button btnNavCustomers;
        private Guna.UI2.WinForms.Guna2Panel pnlContent;
        private System.Windows.Forms.Label lblReportsTabTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlStatVehicles;
        private System.Windows.Forms.Label lblTitleStatVehicles;
        private Guna.UI2.WinForms.Guna2Panel pnlStatRevenue;
        private System.Windows.Forms.Label lblStatRevenue;
        private System.Windows.Forms.Label lblTitleStatRevenue;
        private Guna.UI2.WinForms.Guna2Panel pnlStatActiveRentals;
        private System.Windows.Forms.Label lblStatActiveRentals;
        private System.Windows.Forms.Label lblTitleStatActiveRentals;
        private System.Windows.Forms.Label lblStatVehicles;
        private Guna.UI2.WinForms.Guna2Panel pnlDsaLogs;
        private System.Windows.Forms.Label lblDsaLogsTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlCompletedRentals;
        private System.Windows.Forms.Label lblCompletedRentalsTitle;
        private System.Windows.Forms.Button btnExportLog;
        private System.Windows.Forms.ListBox lstDsaLogs;
        private System.Windows.Forms.Button btnPrintReport;
        private System.Windows.Forms.Panel panel1;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox3;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox2;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.Panel panel2;
    }
}