namespace VehicleRentalSystemFinal
{
    partial class RentalControl3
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
            this.lblRentalTitle = new System.Windows.Forms.Label();
            this.pnlActiveRentals.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRentals)).BeginInit();
            this.guna2Panel4.SuspendLayout();
            this.pnlNewRental.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDays)).BeginInit();
            this.guna2Panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlActiveRentals
            // 
            this.pnlActiveRentals.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
            this.pnlActiveRentals.Controls.Add(this.dgvRentals);
            this.pnlActiveRentals.Controls.Add(this.guna2Panel4);
            this.pnlActiveRentals.Location = new System.Drawing.Point(421, 73);
            this.pnlActiveRentals.Name = "pnlActiveRentals";
            this.pnlActiveRentals.Size = new System.Drawing.Size(708, 560);
            this.pnlActiveRentals.TabIndex = 7;
            // 
            // dgvRentals
            // 
            this.dgvRentals.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvRentals.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRentals.Location = new System.Drawing.Point(2, 48);
            this.dgvRentals.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.dgvRentals.Name = "dgvRentals";
            this.dgvRentals.RowHeadersWidth = 51;
            this.dgvRentals.RowTemplate.Height = 24;
            this.dgvRentals.Size = new System.Drawing.Size(704, 462);
            this.dgvRentals.TabIndex = 1;
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(212)))), ((int)(((byte)(224)))));
            this.guna2Panel4.Controls.Add(this.lblActiveRentalsTitle);
            this.guna2Panel4.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel4.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(708, 27);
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
            // pnlNewRental
            // 
            this.pnlNewRental.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(230)))), ((int)(((byte)(236)))), ((int)(((byte)(242)))));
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
            this.pnlNewRental.Location = new System.Drawing.Point(32, 73);
            this.pnlNewRental.Name = "pnlNewRental";
            this.pnlNewRental.Size = new System.Drawing.Size(355, 560);
            this.pnlNewRental.TabIndex = 6;
            // 
            // btnReturnVehicle
            // 
            this.btnReturnVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnReturnVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReturnVehicle.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnReturnVehicle.ForeColor = System.Drawing.Color.White;
            this.btnReturnVehicle.Location = new System.Drawing.Point(19, 430);
            this.btnReturnVehicle.Name = "btnReturnVehicle";
            this.btnReturnVehicle.Size = new System.Drawing.Size(310, 45);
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
            this.btnConfirmRental.Location = new System.Drawing.Point(19, 381);
            this.btnConfirmRental.Name = "btnConfirmRental";
            this.btnConfirmRental.Size = new System.Drawing.Size(310, 43);
            this.btnConfirmRental.TabIndex = 8;
            this.btnConfirmRental.Text = "Confirm Rental";
            this.btnConfirmRental.UseVisualStyleBackColor = false;
            // 
            // lblTotalAmount
            // 
            this.lblTotalAmount.AutoSize = true;
            this.lblTotalAmount.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalAmount.Location = new System.Drawing.Point(14, 321);
            this.lblTotalAmount.Name = "lblTotalAmount";
            this.lblTotalAmount.Size = new System.Drawing.Size(121, 30);
            this.lblTotalAmount.TabIndex = 7;
            this.lblTotalAmount.Text = "Total: 0.00";
            // 
            // nudDays
            // 
            this.nudDays.BackColor = System.Drawing.Color.Transparent;
            this.nudDays.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.nudDays.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.nudDays.Location = new System.Drawing.Point(19, 261);
            this.nudDays.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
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
            this.nudDays.Size = new System.Drawing.Size(310, 36);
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
            this.cmbCustomer.Location = new System.Drawing.Point(20, 176);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(310, 36);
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
            this.cmbVehicle.Location = new System.Drawing.Point(20, 95);
            this.cmbVehicle.Name = "cmbVehicle";
            this.cmbVehicle.Size = new System.Drawing.Size(310, 36);
            this.cmbVehicle.TabIndex = 4;
            // 
            // lblRentalDays
            // 
            this.lblRentalDays.AutoSize = true;
            this.lblRentalDays.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalDays.Location = new System.Drawing.Point(16, 226);
            this.lblRentalDays.Name = "lblRentalDays";
            this.lblRentalDays.Size = new System.Drawing.Size(159, 20);
            this.lblRentalDays.TabIndex = 3;
            this.lblRentalDays.Text = "Rental Duration (Days)";
            // 
            // lblSelectCustomer
            // 
            this.lblSelectCustomer.AutoSize = true;
            this.lblSelectCustomer.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectCustomer.Location = new System.Drawing.Point(16, 143);
            this.lblSelectCustomer.Name = "lblSelectCustomer";
            this.lblSelectCustomer.Size = new System.Drawing.Size(116, 20);
            this.lblSelectCustomer.TabIndex = 2;
            this.lblSelectCustomer.Text = "Select Customer";
            // 
            // lblSelectVehicle
            // 
            this.lblSelectVehicle.AutoSize = true;
            this.lblSelectVehicle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSelectVehicle.Location = new System.Drawing.Point(16, 61);
            this.lblSelectVehicle.Name = "lblSelectVehicle";
            this.lblSelectVehicle.Size = new System.Drawing.Size(210, 20);
            this.lblSelectVehicle.TabIndex = 1;
            this.lblSelectVehicle.Text = "Select Vehicle (Available Only)";
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(212)))), ((int)(((byte)(224)))));
            this.guna2Panel3.Controls.Add(this.lblNewRentalTitle);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(355, 27);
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
            // lblRentalTitle
            // 
            this.lblRentalTitle.AutoSize = true;
            this.lblRentalTitle.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRentalTitle.Location = new System.Drawing.Point(27, 24);
            this.lblRentalTitle.Name = "lblRentalTitle";
            this.lblRentalTitle.Size = new System.Drawing.Size(300, 25);
            this.lblRentalTitle.TabIndex = 8;
            this.lblRentalTitle.Text = "TAB: CUSTOMER MANAGEMENT";
            // 
            // RentalControl3
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblRentalTitle);
            this.Controls.Add(this.pnlActiveRentals);
            this.Controls.Add(this.pnlNewRental);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "RentalControl3";
            this.Size = new System.Drawing.Size(1160, 685);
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
            this.PerformLayout();

        }

        #endregion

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
        private System.Windows.Forms.Label lblRentalTitle;
    }
}
