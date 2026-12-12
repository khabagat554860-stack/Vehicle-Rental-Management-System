namespace VehicleRentalSystemFinal
{
    partial class RentalControl2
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.pnlActiveRentals = new Guna.UI2.WinForms.Guna2Panel();
            this.dgvRentals = new System.Windows.Forms.DataGridView();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblActiveRentalsTitle = new System.Windows.Forms.Label();
            this.pnlNewRental = new Guna.UI2.WinForms.Guna2Panel();
            this.btnReturnVehicle = new System.Windows.Forms.Button();
            this.btnConfirmRental = new System.Windows.Forms.Button();
            this.lblTotalAmount = new System.Windows.Forms.Label();
            this.nudDays = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.cmbCustomer = new Guna.UI2.WinForms.Guna2ComboBox();
            this.cmbVehicle = new Guna.UI2.WinForms.Guna2ComboBox();
            this.lblRentalDays = new System.Windows.Forms.Label();
            this.lblSelectCustomer = new System.Windows.Forms.Label();
            this.lblSelectVehicle = new System.Windows.Forms.Label();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblNewRentalTitle = new System.Windows.Forms.Label();
            this.lblRentalTabTitle = new System.Windows.Forms.Label();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.pnlActiveRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).BeginInit();
            this.guna2Panel4.SuspendLayout();
            this.pnlNewRental.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            this.guna2Panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Controls.Add(this.pnlActiveRentals);
            this.guna2CustomGradientPanel1.Controls.Add(this.pnlNewRental);
            this.guna2CustomGradientPanel1.Controls.Add(this.lblRentalTabTitle);
            this.guna2CustomGradientPanel1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(0, 0);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(1390, 800);
            this.guna2CustomGradientPanel1.TabIndex = 0;
            // 
            // pnlActiveRentals
            // 
            this.pnlActiveRentals.BackColor = System.Drawing.Color.White;
            this.pnlActiveRentals.Controls.Add(this.dgvRentals);
            this.pnlActiveRentals.Controls.Add(this.guna2Panel4);
            this.pnlActiveRentals.Location = new System.Drawing.Point(447, 71);
            this.pnlActiveRentals.Margin = new System.Windows.Forms.Padding(4);
            this.pnlActiveRentals.Name = "pnlActiveRentals";
            this.pnlActiveRentals.Size = new System.Drawing.Size(807, 640);
            this.pnlActiveRentals.TabIndex = 5;
            // 
            // dgvRentals
            // 
            this.dgvRentals.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRentals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRentals.Location = new System.Drawing.Point(3, 59);
            this.dgvRentals.Name = "dgvRentals";
            this.dgvRentals.RowHeadersWidth = 51;
            this.dgvRentals.RowTemplate.Height = 24;
            this.dgvRentals.Size = new System.Drawing.Size(801, 519);
            this.dgvRentals.TabIndex = 1;
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.Controls.Add(this.lblActiveRentalsTitle);
            this.guna2Panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel4.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel4.Margin = new System.Windows.Forms.Padding(4);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(807, 52);
            this.guna2Panel4.TabIndex = 0;
            // 
            // lblActiveRentalsTitle
            // 
            this.lblActiveRentalsTitle.AutoSize = true;
            this.lblActiveRentalsTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblActiveRentalsTitle.Location = new System.Drawing.Point(21, 18);
            this.lblActiveRentalsTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblActiveRentalsTitle.Name = "lblActiveRentalsTitle";
            this.lblActiveRentalsTitle.Size = new System.Drawing.Size(135, 25);
            this.lblActiveRentalsTitle.TabIndex = 1;
            this.lblActiveRentalsTitle.Text = "Active Rentals";
            // 
            // pnlNewRental
            // 
            this.pnlNewRental.BackColor = System.Drawing.Color.White;
            this.pnlNewRental.Controls.Add(this.btnReturnVehicle);
            this.pnlNewRental.Controls.Add(this.btnConfirmRental);
            this.pnlNewRental.Controls.Add(this.lblTotalAmount);
            this.pnlNewRental.Controls.Add(this.nudDays);
            this.pnlNewRental.Controls.Add(this.cmbCustomer);
            this.pnlNewRental.Controls.Add(this.cmbVehicle);
            this.pnlNewRental.Controls.Add(this.lblRentalDays);
            this.pnlNewRental.Controls.Add(this.lblSelectCustomer);
            this.pnlNewRental.Controls.Add(this.lblSelectVehicle);
            this.pnlNewRental.Controls.Add(this.guna2Panel3);
            this.pnlNewRental.Location = new System.Drawing.Point(31, 71);
            this.pnlNewRental.Margin = new System.Windows.Forms.Padding(4);
            this.pnlNewRental.Name = "pnlNewRental";
            this.pnlNewRental.Size = new System.Drawing.Size(387, 640);
            this.pnlNewRental.TabIndex = 4;
            // 
            // btnReturnVehicle
            // 
            this.btnReturnVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnReturnVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnVehicle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturnVehicle.ForeColor = System.Drawing.Color.White;
            this.btnReturnVehicle.Location = new System.Drawing.Point(0, 538);
            this.btnReturnVehicle.Margin = new System.Windows.Forms.Padding(4);
            this.btnReturnVehicle.Name = "btnReturnVehicle";
            this.btnReturnVehicle.Size = new System.Drawing.Size(387, 74);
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
            this.btnConfirmRental.Location = new System.Drawing.Point(0, 457);
            this.btnConfirmRental.Margin = new System.Windows.Forms.Padding(4);
            this.btnConfirmRental.Name = "btnConfirmRental";
            this.btnConfirmRental.Size = new System.Drawing.Size(387, 74);
            this.btnConfirmRental.TabIndex = 8;
            this.btnConfirmRental.Text = "Confirm Rental";
            this.btnConfirmRental.UseVisualStyleBackColor = false;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(16, 384);
            this.lblTotalAmount.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(186, 46);
            this.lblTotalAmount.TabIndex = 7;
            this.lblTotalAmount.Text = "Total: 0.00";
            // 
            // nudDays
            // 
            this.nudDays.BackColor = System.Drawing.Color.Transparent;
            this.nudDays.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nudDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudDays.Location = new System.Drawing.Point(25, 302);
            this.nudDays.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.nudDays.Maximum = new decimal(new int[] {
            365,
            0,
            0,
            0});
            this.nudDays.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudDays.Name = "nudDays";
            this.nudDays.Size = new System.Drawing.Size(333, 44);
            this.nudDays.TabIndex = 6;
            this.nudDays.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.BackColor = System.Drawing.Color.Transparent;
            this.cmbCustomer.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbCustomer.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCustomer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbCustomer.ItemHeight = 30;
            this.cmbCustomer.Location = new System.Drawing.Point(25, 212);
            this.cmbCustomer.Margin = new System.Windows.Forms.Padding(4);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(332, 36);
            this.cmbCustomer.TabIndex = 5;
            // 
            // cmbVehicle
            // 
            this.cmbVehicle.BackColor = System.Drawing.Color.Transparent;
            this.cmbVehicle.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.cmbVehicle.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbVehicle.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbVehicle.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.cmbVehicle.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbVehicle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.cmbVehicle.ItemHeight = 30;
            this.cmbVehicle.Location = new System.Drawing.Point(25, 111);
            this.cmbVehicle.Margin = new System.Windows.Forms.Padding(4);
            this.cmbVehicle.Name = "cmbVehicle";
            this.cmbVehicle.Size = new System.Drawing.Size(332, 36);
            this.cmbVehicle.TabIndex = 4;
            // 
            // lblRentalDays
            // 
            this.lblRentalDays.AutoSize = true;
            this.lblRentalDays.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalDays.Location = new System.Drawing.Point(21, 266);
            this.lblRentalDays.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRentalDays.Name = "lblRentalDays";
            this.lblRentalDays.Size = new System.Drawing.Size(181, 23);
            this.lblRentalDays.TabIndex = 3;
            this.lblRentalDays.Text = "Rental Duration (Days)";
            // 
            // lblSelectCustomer
            // 
            this.lblSelectCustomer.AutoSize = true;
            this.lblSelectCustomer.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectCustomer.Location = new System.Drawing.Point(21, 176);
            this.lblSelectCustomer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectCustomer.Name = "lblSelectCustomer";
            this.lblSelectCustomer.Size = new System.Drawing.Size(134, 23);
            this.lblSelectCustomer.TabIndex = 2;
            this.lblSelectCustomer.Text = "Select Customer";
            // 
            // lblSelectVehicle
            // 
            this.lblSelectVehicle.AutoSize = true;
            this.lblSelectVehicle.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectVehicle.Location = new System.Drawing.Point(21, 75);
            this.lblSelectVehicle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblSelectVehicle.Name = "lblSelectVehicle";
            this.lblSelectVehicle.Size = new System.Drawing.Size(237, 23);
            this.lblSelectVehicle.TabIndex = 1;
            this.lblSelectVehicle.Text = "Select Vehicle (Available Only)";
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Controls.Add(this.lblNewRentalTitle);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel3.Margin = new System.Windows.Forms.Padding(4);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(387, 52);
            this.guna2Panel3.TabIndex = 0;
            // 
            // lblNewRentalTitle
            // 
            this.lblNewRentalTitle.AutoSize = true;
            this.lblNewRentalTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewRentalTitle.Location = new System.Drawing.Point(31, 18);
            this.lblNewRentalTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblNewRentalTitle.Name = "lblNewRentalTitle";
            this.lblNewRentalTitle.Size = new System.Drawing.Size(221, 25);
            this.lblNewRentalTitle.TabIndex = 0;
            this.lblNewRentalTitle.Text = "New Rental Transaction";
            // 
            // lblRentalTabTitle
            // 
            this.lblRentalTabTitle.AutoSize = true;
            this.lblRentalTabTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalTabTitle.Location = new System.Drawing.Point(26, 22);
            this.lblRentalTabTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRentalTabTitle.Name = "lblRentalTabTitle";
            this.lblRentalTabTitle.Size = new System.Drawing.Size(251, 28);
            this.lblRentalTabTitle.TabIndex = 3;
            this.lblRentalTabTitle.Text = "TAB: RENTALS & BOOKING";
            // 
            // RentalControl2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Name = "RentalControl2";
            this.Size = new System.Drawing.Size(1390, 800);
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            this.pnlActiveRentals.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).EndInit();
            this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel4.PerformLayout();
            this.pnlNewRental.ResumeLayout(false);
            this.pnlNewRental.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).EndInit();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Panel pnlActiveRentals;
        private System.Windows.Forms.DataGridView dgvRentals;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
        private System.Windows.Forms.Label lblActiveRentalsTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlNewRental;
        private System.Windows.Forms.Button btnReturnVehicle;
        private System.Windows.Forms.Button btnConfirmRental;
        private System.Windows.Forms.Label lblTotalAmount;
        private Guna.UI2.WinForms.Guna2NumericUpDown nudDays;
        private Guna.UI2.WinForms.Guna2ComboBox cmbCustomer;
        private Guna.UI2.WinForms.Guna2ComboBox cmbVehicle;
        private System.Windows.Forms.Label lblRentalDays;
        private System.Windows.Forms.Label lblSelectCustomer;
        private System.Windows.Forms.Label lblSelectVehicle;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label lblNewRentalTitle;
        private System.Windows.Forms.Label lblRentalTabTitle;
    }
}
