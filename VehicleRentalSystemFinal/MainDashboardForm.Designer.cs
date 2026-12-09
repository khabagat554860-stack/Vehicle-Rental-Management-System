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
            this.label1 = new System.Windows.Forms.Label();
            this.lblDbStatus = new System.Windows.Forms.Label();
            this.pnlTop = new Guna.UI2.WinForms.Guna2Panel();
            this.btnDashboard = new System.Windows.Forms.Button();
            this.btnCustomers = new System.Windows.Forms.Button();
            this.btnVehicles = new System.Windows.Forms.Button();
            this.btnRentals = new System.Windows.Forms.Button();
            this.btnSettings = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();
            this.pnlSidebar = new Guna.UI2.WinForms.Guna2Panel();
            this.panelContent = new Guna.UI2.WinForms.Guna2Panel();
            this.panelDashboard = new System.Windows.Forms.Panel();
            this.dgvRecentRentals = new System.Windows.Forms.DataGridView();
            this.label3 = new System.Windows.Forms.Label();
            this.dgvVehicleAvailability = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.pnlStatRevenue = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CirclePictureBox3 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblTotalRevenue = new System.Windows.Forms.Label();
            this.lblTitleStatRevenue = new System.Windows.Forms.Label();
            this.pnlStatActiveRentals = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CirclePictureBox2 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblActiveRentals = new System.Windows.Forms.Label();
            this.lblTitleStatActiveRentals = new System.Windows.Forms.Label();
            this.pnlStatVehicles = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2CirclePictureBox1 = new Guna.UI2.WinForms.Guna2CirclePictureBox();
            this.lblTotalVehicles = new System.Windows.Forms.Label();
            this.lblTitleStatVehicles = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlSidebar.SuspendLayout();
            this.panelContent.SuspendLayout();
            this.panelDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentRentals)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicleAvailability)).BeginInit();
            this.pnlStatRevenue.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox3)).BeginInit();
            this.pnlStatActiveRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).BeginInit();
            this.pnlStatVehicles.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(24, 20);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(441, 30);
            this.label1.TabIndex = 0;
            this.label1.Text = "VEHICLE RENTAL MANAGEMENT SYSTEM";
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
            this.lblDbStatus.Size = new System.Drawing.Size(179, 20);
            this.lblDbStatus.TabIndex = 1;
            this.lblDbStatus.Text = "● Status: DB Connected";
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
            // btnDashboard
            // 
            this.btnDashboard.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashboard.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDashboard.Location = new System.Drawing.Point(0, 0);
            this.btnDashboard.Name = "btnDashboard";
            this.btnDashboard.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnDashboard.Size = new System.Drawing.Size(210, 48);
            this.btnDashboard.TabIndex = 0;
            this.btnDashboard.Text = "Dashboard";
            this.btnDashboard.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnDashboard.UseVisualStyleBackColor = true;
            // 
            // btnCustomers
            // 
            this.btnCustomers.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCustomers.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustomers.Location = new System.Drawing.Point(0, 54);
            this.btnCustomers.Name = "btnCustomers";
            this.btnCustomers.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnCustomers.Size = new System.Drawing.Size(210, 48);
            this.btnCustomers.TabIndex = 1;
            this.btnCustomers.Text = "Customers";
            this.btnCustomers.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnCustomers.UseVisualStyleBackColor = true;
            // 
            // btnVehicles
            // 
            this.btnVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVehicles.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnVehicles.Location = new System.Drawing.Point(0, 108);
            this.btnVehicles.Name = "btnVehicles";
            this.btnVehicles.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnVehicles.Size = new System.Drawing.Size(210, 48);
            this.btnVehicles.TabIndex = 2;
            this.btnVehicles.Text = "Vehicles";
            this.btnVehicles.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnVehicles.UseVisualStyleBackColor = true;
            // 
            // btnRentals
            // 
            this.btnRentals.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRentals.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRentals.Location = new System.Drawing.Point(0, 162);
            this.btnRentals.Name = "btnRentals";
            this.btnRentals.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnRentals.Size = new System.Drawing.Size(210, 48);
            this.btnRentals.TabIndex = 3;
            this.btnRentals.Text = "Rentals";
            this.btnRentals.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnRentals.UseVisualStyleBackColor = true;
            // 
            // btnSettings
            // 
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSettings.Location = new System.Drawing.Point(0, 216);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Padding = new System.Windows.Forms.Padding(20, 0, 0, 0);
            this.btnSettings.Size = new System.Drawing.Size(210, 48);
            this.btnSettings.TabIndex = 4;
            this.btnSettings.Text = "Settings";
            this.btnSettings.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.btnSettings.UseVisualStyleBackColor = true;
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
            // pnlSidebar
            // 
            this.pnlSidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.pnlSidebar.Controls.Add(this.btnExit);
            this.pnlSidebar.Controls.Add(this.btnSettings);
            this.pnlSidebar.Controls.Add(this.btnRentals);
            this.pnlSidebar.Controls.Add(this.btnVehicles);
            this.pnlSidebar.Controls.Add(this.btnCustomers);
            this.pnlSidebar.Controls.Add(this.btnDashboard);
            this.pnlSidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.pnlSidebar.Location = new System.Drawing.Point(0, 55);
            this.pnlSidebar.Margin = new System.Windows.Forms.Padding(5);
            this.pnlSidebar.Name = "pnlSidebar";
            this.pnlSidebar.Size = new System.Drawing.Size(210, 693);
            this.pnlSidebar.TabIndex = 1;
            // 
            // panelContent
            // 
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(247)))), ((int)(((byte)(250)))));
            this.panelContent.Controls.Add(this.panelDashboard);
            this.panelContent.Dock = System.Windows.Forms.DockStyle.Fill;
            this.panelContent.Location = new System.Drawing.Point(210, 55);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1160, 693);
            this.panelContent.TabIndex = 2;
            // 
            // panelDashboard
            // 
            this.panelDashboard.Controls.Add(this.dgvRecentRentals);
            this.panelDashboard.Controls.Add(this.label3);
            this.panelDashboard.Controls.Add(this.dgvVehicleAvailability);
            this.panelDashboard.Controls.Add(this.label2);
            this.panelDashboard.Controls.Add(this.pnlStatRevenue);
            this.panelDashboard.Controls.Add(this.pnlStatActiveRentals);
            this.panelDashboard.Controls.Add(this.pnlStatVehicles);
            this.panelDashboard.Location = new System.Drawing.Point(19, 18);
            this.panelDashboard.Name = "panelDashboard";
            this.panelDashboard.Size = new System.Drawing.Size(1129, 663);
            this.panelDashboard.TabIndex = 0;
            // 
            // dgvRecentRentals
            // 
            this.dgvRecentRentals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRecentRentals.Location = new System.Drawing.Point(384, 241);
            this.dgvRecentRentals.Name = "dgvRecentRentals";
            this.dgvRecentRentals.RowHeadersWidth = 51;
            this.dgvRecentRentals.RowTemplate.Height = 24;
            this.dgvRecentRentals.Size = new System.Drawing.Size(740, 394);
            this.dgvRecentRentals.TabIndex = 13;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.ForeColor = System.Drawing.Color.Black;
            this.label3.Location = new System.Drawing.Point(379, 194);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(164, 30);
            this.label3.TabIndex = 12;
            this.label3.Text = "Recent Rentals";
            // 
            // dgvVehicleAvailability
            // 
            this.dgvVehicleAvailability.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVehicleAvailability.Location = new System.Drawing.Point(9, 241);
            this.dgvVehicleAvailability.Name = "dgvVehicleAvailability";
            this.dgvVehicleAvailability.RowHeadersWidth = 51;
            this.dgvVehicleAvailability.RowTemplate.Height = 24;
            this.dgvVehicleAvailability.Size = new System.Drawing.Size(355, 394);
            this.dgvVehicleAvailability.TabIndex = 11;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.ForeColor = System.Drawing.Color.Black;
            this.label2.Location = new System.Drawing.Point(4, 194);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(209, 30);
            this.label2.TabIndex = 10;
            this.label2.Text = "Vehicle Availability";
            // 
            // pnlStatRevenue
            // 
            this.pnlStatRevenue.BackColor = System.Drawing.Color.White;
            this.pnlStatRevenue.Controls.Add(this.guna2CirclePictureBox3);
            this.pnlStatRevenue.Controls.Add(this.lblTotalRevenue);
            this.pnlStatRevenue.Controls.Add(this.lblTitleStatRevenue);
            this.pnlStatRevenue.Location = new System.Drawing.Point(764, 28);
            this.pnlStatRevenue.Name = "pnlStatRevenue";
            this.pnlStatRevenue.Size = new System.Drawing.Size(360, 105);
            this.pnlStatRevenue.TabIndex = 8;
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
            // lblTotalRevenue
            // 
            this.lblTotalRevenue.AutoSize = true;
            this.lblTotalRevenue.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalRevenue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblTotalRevenue.Location = new System.Drawing.Point(18, 56);
            this.lblTotalRevenue.Name = "lblTotalRevenue";
            this.lblTotalRevenue.Size = new System.Drawing.Size(119, 50);
            this.lblTotalRevenue.TabIndex = 1;
            this.lblTotalRevenue.Text = "₱0.00";
            // 
            // lblTitleStatRevenue
            // 
            this.lblTitleStatRevenue.AutoSize = true;
            this.lblTitleStatRevenue.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatRevenue.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatRevenue.Location = new System.Drawing.Point(20, 18);
            this.lblTitleStatRevenue.Name = "lblTitleStatRevenue";
            this.lblTitleStatRevenue.Size = new System.Drawing.Size(198, 37);
            this.lblTitleStatRevenue.TabIndex = 0;
            this.lblTitleStatRevenue.Text = "Total Revenue";
            // 
            // pnlStatActiveRentals
            // 
            this.pnlStatActiveRentals.BackColor = System.Drawing.Color.White;
            this.pnlStatActiveRentals.Controls.Add(this.guna2CirclePictureBox2);
            this.pnlStatActiveRentals.Controls.Add(this.lblActiveRentals);
            this.pnlStatActiveRentals.Controls.Add(this.lblTitleStatActiveRentals);
            this.pnlStatActiveRentals.Location = new System.Drawing.Point(384, 28);
            this.pnlStatActiveRentals.Name = "pnlStatActiveRentals";
            this.pnlStatActiveRentals.Size = new System.Drawing.Size(360, 105);
            this.pnlStatActiveRentals.TabIndex = 9;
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
            // lblActiveRentals
            // 
            this.lblActiveRentals.AutoSize = true;
            this.lblActiveRentals.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveRentals.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblActiveRentals.Location = new System.Drawing.Point(18, 56);
            this.lblActiveRentals.Name = "lblActiveRentals";
            this.lblActiveRentals.Size = new System.Drawing.Size(43, 50);
            this.lblActiveRentals.TabIndex = 1;
            this.lblActiveRentals.Text = "0";
            // 
            // lblTitleStatActiveRentals
            // 
            this.lblTitleStatActiveRentals.AutoSize = true;
            this.lblTitleStatActiveRentals.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatActiveRentals.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatActiveRentals.Location = new System.Drawing.Point(20, 18);
            this.lblTitleStatActiveRentals.Name = "lblTitleStatActiveRentals";
            this.lblTitleStatActiveRentals.Size = new System.Drawing.Size(199, 37);
            this.lblTitleStatActiveRentals.TabIndex = 0;
            this.lblTitleStatActiveRentals.Text = "Active Rentals";
            // 
            // pnlStatVehicles
            // 
            this.pnlStatVehicles.BackColor = System.Drawing.Color.White;
            this.pnlStatVehicles.Controls.Add(this.guna2CirclePictureBox1);
            this.pnlStatVehicles.Controls.Add(this.lblTotalVehicles);
            this.pnlStatVehicles.Controls.Add(this.lblTitleStatVehicles);
            this.pnlStatVehicles.Location = new System.Drawing.Point(4, 28);
            this.pnlStatVehicles.Name = "pnlStatVehicles";
            this.pnlStatVehicles.Size = new System.Drawing.Size(360, 105);
            this.pnlStatVehicles.TabIndex = 7;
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
            // lblTotalVehicles
            // 
            this.lblTotalVehicles.AutoSize = true;
            this.lblTotalVehicles.Font = new System.Drawing.Font("Segoe UI", 21.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalVehicles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(39)))), ((int)(((byte)(46)))));
            this.lblTotalVehicles.Location = new System.Drawing.Point(18, 56);
            this.lblTotalVehicles.Name = "lblTotalVehicles";
            this.lblTotalVehicles.Size = new System.Drawing.Size(43, 50);
            this.lblTotalVehicles.TabIndex = 1;
            this.lblTotalVehicles.Text = "0";
            // 
            // lblTitleStatVehicles
            // 
            this.lblTitleStatVehicles.AutoSize = true;
            this.lblTitleStatVehicles.Font = new System.Drawing.Font("Segoe UI", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitleStatVehicles.ForeColor = System.Drawing.Color.DimGray;
            this.lblTitleStatVehicles.Location = new System.Drawing.Point(20, 18);
            this.lblTitleStatVehicles.Name = "lblTitleStatVehicles";
            this.lblTitleStatVehicles.Size = new System.Drawing.Size(192, 37);
            this.lblTitleStatVehicles.TabIndex = 0;
            this.lblTitleStatVehicles.Text = "Total Vehicles";
            // 
            // MainDashboardForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(13F, 30F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(241)))), ((int)(((byte)(245)))), ((int)(((byte)(249)))));
            this.ClientSize = new System.Drawing.Size(1370, 748);
            this.Controls.Add(this.panelContent);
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
            this.panelContent.ResumeLayout(false);
            this.panelDashboard.ResumeLayout(false);
            this.panelDashboard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRecentRentals)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicleAvailability)).EndInit();
            this.pnlStatRevenue.ResumeLayout(false);
            this.pnlStatRevenue.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox3)).EndInit();
            this.pnlStatActiveRentals.ResumeLayout(false);
            this.pnlStatActiveRentals.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox2)).EndInit();
            this.pnlStatVehicles.ResumeLayout(false);
            this.pnlStatVehicles.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.guna2CirclePictureBox1)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblDbStatus;
        private Guna.UI2.WinForms.Guna2Panel pnlTop;
        private System.Windows.Forms.Button btnDashboard;
        private System.Windows.Forms.Button btnCustomers;
        private System.Windows.Forms.Button btnVehicles;
        private System.Windows.Forms.Button btnRentals;
        private System.Windows.Forms.Button btnSettings;
        private System.Windows.Forms.Button btnExit;
        private Guna.UI2.WinForms.Guna2Panel pnlSidebar;
        private Guna.UI2.WinForms.Guna2Panel panelContent;
        private System.Windows.Forms.Panel panelDashboard;
        private System.Windows.Forms.DataGridView dgvRecentRentals;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DataGridView dgvVehicleAvailability;
        private System.Windows.Forms.Label label2;
        private Guna.UI2.WinForms.Guna2Panel pnlStatRevenue;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox3;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblTitleStatRevenue;
        private Guna.UI2.WinForms.Guna2Panel pnlStatActiveRentals;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox2;
        private System.Windows.Forms.Label lblActiveRentals;
        private System.Windows.Forms.Label lblTitleStatActiveRentals;
        private Guna.UI2.WinForms.Guna2Panel pnlStatVehicles;
        private Guna.UI2.WinForms.Guna2CirclePictureBox guna2CirclePictureBox1;
        private System.Windows.Forms.Label lblTotalVehicles;
        private System.Windows.Forms.Label lblTitleStatVehicles;
    }
}