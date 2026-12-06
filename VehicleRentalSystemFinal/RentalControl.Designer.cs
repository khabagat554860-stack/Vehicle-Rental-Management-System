namespace VehicleRentalSystemFinal
{
    partial class RentalControl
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
            this.lblRentalTabTitle = new System.Windows.Forms.Label();
            this.pnlNewRental = new Guna.UI2.WinForms.Guna2Panel();
            this.btnReturnVehicle = new System.Windows.Forms.Button();
            this.btnConfirmRental = new System.Windows.Forms.Button();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.numDays = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.cmbCustomers = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbAvailableVehicles = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblRentalDays = new System.Windows.Forms.Label();
            this.lblSelectCustomer = new System.Windows.Forms.Label();
            this.lblSelectVehicle = new System.Windows.Forms.Label();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblNewRentalTitle = new System.Windows.Forms.Label();
            this.pnlActiveRentals = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblActiveRentalsTitle = new System.Windows.Forms.Label();
            this.pnlNewRental.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).BeginInit();
            this.guna2Panel3.SuspendLayout();
            this.pnlActiveRentals.SuspendLayout();
            this.guna2Panel4.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblRentalTabTitle
            // 
            this.lblRentalTabTitle.AutoSize = true;
            this.lblRentalTabTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalTabTitle.Location = new System.Drawing.Point(12, 9);
            this.lblRentalTabTitle.Name = "lblRentalTabTitle";
            this.lblRentalTabTitle.Size = new System.Drawing.Size(196, 21);
            this.lblRentalTabTitle.TabIndex = 0;
            this.lblRentalTabTitle.Text = "TAB: RENTALS & BOOKING";
            // 
            // pnlNewRental
            // 
            this.pnlNewRental.BackColor = System.Drawing.Color.White;
            this.pnlNewRental.Controls.Add(this.btnReturnVehicle);
            this.pnlNewRental.Controls.Add(this.btnConfirmRental);
            this.pnlNewRental.Controls.Add(this.lblTotalAmount);
            this.pnlNewRental.Controls.Add(this.numDays);
            this.pnlNewRental.Controls.Add(this.cmbCustomers);
            this.pnlNewRental.Controls.Add(this.cmbAvailableVehicles);
            this.pnlNewRental.Controls.Add(this.lblRentalDays);
            this.pnlNewRental.Controls.Add(this.lblSelectCustomer);
            this.pnlNewRental.Controls.Add(this.lblSelectVehicle);
            this.pnlNewRental.Controls.Add(this.guna2Panel3);
            this.pnlNewRental.Location = new System.Drawing.Point(16, 49);
            this.pnlNewRental.Name = "pnlNewRental";
            this.pnlNewRental.Size = new System.Drawing.Size(290, 520);
            this.pnlNewRental.TabIndex = 1;
            // 
            // btnReturnVehicle
            // 
            this.btnReturnVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnReturnVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnVehicle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturnVehicle.ForeColor = System.Drawing.Color.White;
            this.btnReturnVehicle.Location = new System.Drawing.Point(0, 437);
            this.btnReturnVehicle.Name = "btnReturnVehicle";
            this.btnReturnVehicle.Size = new System.Drawing.Size(290, 60);
            this.btnReturnVehicle.TabIndex = 9;
            this.btnReturnVehicle.Text = "Return Vehicle";
            this.btnReturnVehicle.UseVisualStyleBackColor = false;
            // 
            // btnConfirmRental
            // 
            this.btnConfirmRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnConfirmRental.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnConfirmRental.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnConfirmRental.ForeColor = System.Drawing.Color.White;
            this.btnConfirmRental.Location = new System.Drawing.Point(0, 371);
            this.btnConfirmRental.Name = "btnConfirmRental";
            this.btnConfirmRental.Size = new System.Drawing.Size(290, 60);
            this.btnConfirmRental.TabIndex = 8;
            this.btnConfirmRental.Text = "Confirm Rental";
            this.btnConfirmRental.UseVisualStyleBackColor = false;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(12, 312);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(151, 37);
            this.lblTotalAmount.TabIndex = 7;
            this.lblTotalAmount.Text = "Total: 0.00";
            // 
            // numDays
            // 
            this.numDays.BackColor = System.Drawing.Color.Transparent;
            this.numDays.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.numDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.numDays.Location = new System.Drawing.Point(19, 245);
            this.numDays.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.numDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numDays.Name = "numDays";
            this.numDays.Size = new System.Drawing.Size(250, 36);
            this.numDays.TabIndex = 6;
            this.numDays.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cmbCustomers
            // 
            this.cmbCustomers.BackColor = System.Drawing.Color.Transparent;
            this.cmbCustomers.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbCustomers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomers.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbCustomers.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbCustomers.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCustomers.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbCustomers.ItemHeight = 30;
            this.cmbCustomers.Location = new System.Drawing.Point(19, 172);
            this.cmbCustomers.Name = "cmbCustomers";
            this.cmbCustomers.Size = new System.Drawing.Size(250, 36);
            this.cmbCustomers.TabIndex = 5;
            // 
            // cmbAvailableVehicles
            // 
            this.cmbAvailableVehicles.BackColor = System.Drawing.Color.Transparent;
            this.cmbAvailableVehicles.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbAvailableVehicles.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbAvailableVehicles.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbAvailableVehicles.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbAvailableVehicles.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbAvailableVehicles.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbAvailableVehicles.ItemHeight = 30;
            this.cmbAvailableVehicles.Location = new System.Drawing.Point(19, 90);
            this.cmbAvailableVehicles.Name = "cmbAvailableVehicles";
            this.cmbAvailableVehicles.Size = new System.Drawing.Size(250, 36);
            this.cmbAvailableVehicles.TabIndex = 4;
            // 
            // lblRentalDays
            // 
            this.lblRentalDays.AutoSize = true;
            this.lblRentalDays.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalDays.Location = new System.Drawing.Point(16, 216);
            this.lblRentalDays.Name = "lblRentalDays";
            this.lblRentalDays.Size = new System.Drawing.Size(138, 17);
            this.lblRentalDays.TabIndex = 3;
            this.lblRentalDays.Text = "Rental Duration (Days)";
            // 
            // lblSelectCustomer
            // 
            this.lblSelectCustomer.AutoSize = true;
            this.lblSelectCustomer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectCustomer.Location = new System.Drawing.Point(16, 143);
            this.lblSelectCustomer.Name = "lblSelectCustomer";
            this.lblSelectCustomer.Size = new System.Drawing.Size(102, 17);
            this.lblSelectCustomer.TabIndex = 2;
            this.lblSelectCustomer.Text = "Select Customer";
            // 
            // lblSelectVehicle
            // 
            this.lblSelectVehicle.AutoSize = true;
            this.lblSelectVehicle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectVehicle.Location = new System.Drawing.Point(16, 61);
            this.lblSelectVehicle.Name = "lblSelectVehicle";
            this.lblSelectVehicle.Size = new System.Drawing.Size(180, 17);
            this.lblSelectVehicle.TabIndex = 1;
            this.lblSelectVehicle.Text = "Select Vehicle (Available Only)";
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Controls.Add(this.lblNewRentalTitle);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(290, 42);
            this.guna2Panel3.TabIndex = 0;
            // 
            // lblNewRentalTitle
            // 
            this.lblNewRentalTitle.AutoSize = true;
            this.lblNewRentalTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewRentalTitle.Location = new System.Drawing.Point(23, 15);
            this.lblNewRentalTitle.Name = "lblNewRentalTitle";
            this.lblNewRentalTitle.Size = new System.Drawing.Size(175, 20);
            this.lblNewRentalTitle.TabIndex = 0;
            this.lblNewRentalTitle.Text = "New Rental Transaction";
            // 
            // pnlActiveRentals
            // 
            this.pnlActiveRentals.BackColor = System.Drawing.Color.White;
            this.pnlActiveRentals.Controls.Add(this.guna2Panel4);
            this.pnlActiveRentals.Location = new System.Drawing.Point(328, 49);
            this.pnlActiveRentals.Name = "pnlActiveRentals";
            this.pnlActiveRentals.Size = new System.Drawing.Size(605, 520);
            this.pnlActiveRentals.TabIndex = 2;
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.Controls.Add(this.lblActiveRentalsTitle);
            this.guna2Panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel4.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(605, 42);
            this.guna2Panel4.TabIndex = 0;
            // 
            // lblActiveRentalsTitle
            // 
            this.lblActiveRentalsTitle.AutoSize = true;
            this.lblActiveRentalsTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveRentalsTitle.Location = new System.Drawing.Point(16, 15);
            this.lblActiveRentalsTitle.Name = "lblActiveRentalsTitle";
            this.lblActiveRentalsTitle.Size = new System.Drawing.Size(109, 20);
            this.lblActiveRentalsTitle.TabIndex = 1;
            this.lblActiveRentalsTitle.Text = "Active Rentals";
            // 
            // RentalControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(954, 581);
            this.Controls.Add(this.pnlActiveRentals);
            this.Controls.Add(this.pnlNewRental);
            this.Controls.Add(this.lblRentalTabTitle);
            this.Name = "RentalControl";
            this.Text = "RentalControl";
            this.pnlNewRental.ResumeLayout(false);
            this.pnlNewRental.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDays)).EndInit();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.pnlActiveRentals.ResumeLayout(false);
            this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel4.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblRentalTabTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlNewRental;
        private Guna.UI2.WinForms.Guna2Panel pnlActiveRentals;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private System.Windows.Forms.Label lblNewRentalTitle;
        private System.Windows.Forms.Label lblActiveRentalsTitle;
        private System.Windows.Forms.Label lblSelectVehicle;
        private System.Windows.Forms.Label lblRentalDays;
        private System.Windows.Forms.Label lblSelectCustomer;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCustomers;
        private Guna.UI2.WinForms.Guna2ComboBox cmbAvailableVehicles;
        private Guna.UI2.WinForms.Guna2NumericUpDown numDays;
        private System.Windows.Forms.Label lblTotalAmount;
        private System.Windows.Forms.Button btnConfirmRental;
        private System.Windows.Forms.Button btnReturnVehicle;
    }
}