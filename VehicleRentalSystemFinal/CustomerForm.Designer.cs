namespace VehicleRentalSystemFinal
{
    partial class CustomerForm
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
            this.lblCustomerTabTitle = new System.Windows.Forms.Label();
            this.pnlCustomerDetails = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlRegisteredCustomers = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblCardLeftTitle = new System.Windows.Forms.Label();
            this.lblCardRightTitle = new System.Windows.Forms.Label();
            this.lblCustId = new System.Windows.Forms.Label();
            this.lblCustName = new System.Windows.Forms.Label();
            this.lblCustContact = new System.Windows.Forms.Label();
            this.lblCustAddress = new System.Windows.Forms.Label();
            this.txtCustId = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCustName = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCustContact = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtCustAddress = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnCustAdd = new System.Windows.Forms.Button();
            this.btnCustUpdate = new System.Windows.Forms.Button();
            this.btnCustDelete = new System.Windows.Forms.Button();
            this.btnCustClear = new System.Windows.Forms.Button();
            this.lblCustSearch = new System.Windows.Forms.Label();
            this.txtCustSearch = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnCustSearch = new System.Windows.Forms.Button();
            this.lblCustComparison = new System.Windows.Forms.Label();
            this.pnlCustomerDetails.SuspendLayout();
            this.pnlRegisteredCustomers.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblCustomerTabTitle
            // 
            this.lblCustomerTabTitle.AutoSize = true;
            this.lblCustomerTabTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustomerTabTitle.Location = new System.Drawing.Point(12, 9);
            this.lblCustomerTabTitle.Name = "lblCustomerTabTitle";
            this.lblCustomerTabTitle.Size = new System.Drawing.Size(252, 21);
            this.lblCustomerTabTitle.TabIndex = 0;
            this.lblCustomerTabTitle.Text = "TAB: CUSTOMER MANAGEMENT";
            // 
            // pnlCustomerDetails
            // 
            this.pnlCustomerDetails.Controls.Add(this.btnCustClear);
            this.pnlCustomerDetails.Controls.Add(this.btnCustDelete);
            this.pnlCustomerDetails.Controls.Add(this.btnCustUpdate);
            this.pnlCustomerDetails.Controls.Add(this.btnCustAdd);
            this.pnlCustomerDetails.Controls.Add(this.txtCustAddress);
            this.pnlCustomerDetails.Controls.Add(this.txtCustContact);
            this.pnlCustomerDetails.Controls.Add(this.txtCustName);
            this.pnlCustomerDetails.Controls.Add(this.txtCustId);
            this.pnlCustomerDetails.Controls.Add(this.lblCustAddress);
            this.pnlCustomerDetails.Controls.Add(this.lblCustContact);
            this.pnlCustomerDetails.Controls.Add(this.lblCustName);
            this.pnlCustomerDetails.Controls.Add(this.lblCustId);
            this.pnlCustomerDetails.Controls.Add(this.guna2Panel1);
            this.pnlCustomerDetails.Location = new System.Drawing.Point(16, 49);
            this.pnlCustomerDetails.Name = "pnlCustomerDetails";
            this.pnlCustomerDetails.Size = new System.Drawing.Size(290, 520);
            this.pnlCustomerDetails.TabIndex = 1;
            // 
            // pnlRegisteredCustomers
            // 
            this.pnlRegisteredCustomers.Controls.Add(this.lblCustComparison);
            this.pnlRegisteredCustomers.Controls.Add(this.btnCustSearch);
            this.pnlRegisteredCustomers.Controls.Add(this.txtCustSearch);
            this.pnlRegisteredCustomers.Controls.Add(this.lblCustSearch);
            this.pnlRegisteredCustomers.Controls.Add(this.guna2Panel3);
            this.pnlRegisteredCustomers.Location = new System.Drawing.Point(328, 49);
            this.pnlRegisteredCustomers.Name = "pnlRegisteredCustomers";
            this.pnlRegisteredCustomers.Size = new System.Drawing.Size(605, 520);
            this.pnlRegisteredCustomers.TabIndex = 2;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.lblCardLeftTitle);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(290, 42);
            this.guna2Panel1.TabIndex = 0;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Controls.Add(this.lblCardRightTitle);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(605, 42);
            this.guna2Panel3.TabIndex = 0;
            // 
            // lblCardLeftTitle
            // 
            this.lblCardLeftTitle.AutoSize = true;
            this.lblCardLeftTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardLeftTitle.Location = new System.Drawing.Point(23, 15);
            this.lblCardLeftTitle.Name = "lblCardLeftTitle";
            this.lblCardLeftTitle.Size = new System.Drawing.Size(129, 20);
            this.lblCardLeftTitle.TabIndex = 0;
            this.lblCardLeftTitle.Text = "Customer Details";
            // 
            // lblCardRightTitle
            // 
            this.lblCardRightTitle.AutoSize = true;
            this.lblCardRightTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCardRightTitle.Location = new System.Drawing.Point(16, 15);
            this.lblCardRightTitle.Name = "lblCardRightTitle";
            this.lblCardRightTitle.Size = new System.Drawing.Size(163, 20);
            this.lblCardRightTitle.TabIndex = 1;
            this.lblCardRightTitle.Text = "Registered Customers";
            // 
            // lblCustId
            // 
            this.lblCustId.AutoSize = true;
            this.lblCustId.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustId.Location = new System.Drawing.Point(16, 61);
            this.lblCustId.Name = "lblCustId";
            this.lblCustId.Size = new System.Drawing.Size(80, 17);
            this.lblCustId.TabIndex = 1;
            this.lblCustId.Text = "Customer ID";
            // 
            // lblCustName
            // 
            this.lblCustName.AutoSize = true;
            this.lblCustName.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustName.Location = new System.Drawing.Point(16, 143);
            this.lblCustName.Name = "lblCustName";
            this.lblCustName.Size = new System.Drawing.Size(66, 17);
            this.lblCustName.TabIndex = 2;
            this.lblCustName.Text = "Full Name";
            // 
            // lblCustContact
            // 
            this.lblCustContact.AutoSize = true;
            this.lblCustContact.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustContact.Location = new System.Drawing.Point(16, 216);
            this.lblCustContact.Name = "lblCustContact";
            this.lblCustContact.Size = new System.Drawing.Size(104, 17);
            this.lblCustContact.TabIndex = 3;
            this.lblCustContact.Text = "Contact Number";
            // 
            // lblCustAddress
            // 
            this.lblCustAddress.AutoSize = true;
            this.lblCustAddress.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustAddress.Location = new System.Drawing.Point(16, 291);
            this.lblCustAddress.Name = "lblCustAddress";
            this.lblCustAddress.Size = new System.Drawing.Size(56, 17);
            this.lblCustAddress.TabIndex = 4;
            this.lblCustAddress.Text = "Address";
            // 
            // txtCustId
            // 
            this.txtCustId.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCustId.DefaultText = "";
            this.txtCustId.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCustId.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCustId.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustId.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustId.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustId.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustId.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustId.Location = new System.Drawing.Point(19, 90);
            this.txtCustId.Name = "txtCustId";
            this.txtCustId.PlaceholderText = "";
            this.txtCustId.SelectedText = "";
            this.txtCustId.Size = new System.Drawing.Size(250, 32);
            this.txtCustId.TabIndex = 5;
            // 
            // txtCustName
            // 
            this.txtCustName.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCustName.DefaultText = "";
            this.txtCustName.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCustName.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCustName.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustName.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustName.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustName.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustName.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustName.Location = new System.Drawing.Point(19, 172);
            this.txtCustName.Name = "txtCustName";
            this.txtCustName.PlaceholderText = "";
            this.txtCustName.SelectedText = "";
            this.txtCustName.Size = new System.Drawing.Size(250, 32);
            this.txtCustName.TabIndex = 6;
            // 
            // txtCustContact
            // 
            this.txtCustContact.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCustContact.DefaultText = "";
            this.txtCustContact.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCustContact.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCustContact.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustContact.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustContact.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustContact.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustContact.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustContact.Location = new System.Drawing.Point(19, 245);
            this.txtCustContact.Name = "txtCustContact";
            this.txtCustContact.PlaceholderText = "";
            this.txtCustContact.SelectedText = "";
            this.txtCustContact.Size = new System.Drawing.Size(250, 32);
            this.txtCustContact.TabIndex = 7;
            // 
            // txtCustAddress
            // 
            this.txtCustAddress.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCustAddress.DefaultText = "";
            this.txtCustAddress.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCustAddress.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCustAddress.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustAddress.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustAddress.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustAddress.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustAddress.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustAddress.Location = new System.Drawing.Point(19, 320);
            this.txtCustAddress.Name = "txtCustAddress";
            this.txtCustAddress.PlaceholderText = "";
            this.txtCustAddress.SelectedText = "";
            this.txtCustAddress.Size = new System.Drawing.Size(250, 32);
            this.txtCustAddress.TabIndex = 8;
            // 
            // btnCustAdd
            // 
            this.btnCustAdd.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(115)))), ((int)(((byte)(163)))));
            this.btnCustAdd.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustAdd.ForeColor = System.Drawing.Color.White;
            this.btnCustAdd.Location = new System.Drawing.Point(19, 406);
            this.btnCustAdd.Name = "btnCustAdd";
            this.btnCustAdd.Size = new System.Drawing.Size(120, 36);
            this.btnCustAdd.TabIndex = 9;
            this.btnCustAdd.Text = "+ Add";
            this.btnCustAdd.UseVisualStyleBackColor = false;
            // 
            // btnCustUpdate
            // 
            this.btnCustUpdate.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(158)))), ((int)(((byte)(11)))));
            this.btnCustUpdate.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustUpdate.ForeColor = System.Drawing.Color.White;
            this.btnCustUpdate.Location = new System.Drawing.Point(149, 406);
            this.btnCustUpdate.Name = "btnCustUpdate";
            this.btnCustUpdate.Size = new System.Drawing.Size(120, 36);
            this.btnCustUpdate.TabIndex = 10;
            this.btnCustUpdate.Text = "Update";
            this.btnCustUpdate.UseVisualStyleBackColor = false;
            // 
            // btnCustDelete
            // 
            this.btnCustDelete.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.btnCustDelete.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustDelete.ForeColor = System.Drawing.Color.White;
            this.btnCustDelete.Location = new System.Drawing.Point(19, 460);
            this.btnCustDelete.Name = "btnCustDelete";
            this.btnCustDelete.Size = new System.Drawing.Size(120, 36);
            this.btnCustDelete.TabIndex = 11;
            this.btnCustDelete.Text = "Delete";
            this.btnCustDelete.UseVisualStyleBackColor = false;
            // 
            // btnCustClear
            // 
            this.btnCustClear.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(148)))), ((int)(((byte)(163)))), ((int)(((byte)(184)))));
            this.btnCustClear.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustClear.ForeColor = System.Drawing.Color.White;
            this.btnCustClear.Location = new System.Drawing.Point(149, 460);
            this.btnCustClear.Name = "btnCustClear";
            this.btnCustClear.Size = new System.Drawing.Size(120, 36);
            this.btnCustClear.TabIndex = 12;
            this.btnCustClear.Text = "Clear";
            this.btnCustClear.UseVisualStyleBackColor = false;
            // 
            // lblCustSearch
            // 
            this.lblCustSearch.AutoSize = true;
            this.lblCustSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustSearch.Location = new System.Drawing.Point(17, 68);
            this.lblCustSearch.Name = "lblCustSearch";
            this.lblCustSearch.Size = new System.Drawing.Size(106, 17);
            this.lblCustSearch.TabIndex = 2;
            this.lblCustSearch.Text = "Search ID/Name:";
            // 
            // txtCustSearch
            // 
            this.txtCustSearch.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCustSearch.DefaultText = "";
            this.txtCustSearch.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCustSearch.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCustSearch.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustSearch.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCustSearch.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustSearch.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCustSearch.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCustSearch.Location = new System.Drawing.Point(120, 60);
            this.txtCustSearch.Name = "txtCustSearch";
            this.txtCustSearch.PlaceholderText = "";
            this.txtCustSearch.SelectedText = "";
            this.txtCustSearch.Size = new System.Drawing.Size(115, 28);
            this.txtCustSearch.TabIndex = 6;
            // 
            // btnCustSearch
            // 
            this.btnCustSearch.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(51)))), ((int)(((byte)(115)))), ((int)(((byte)(163)))));
            this.btnCustSearch.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCustSearch.ForeColor = System.Drawing.Color.White;
            this.btnCustSearch.Location = new System.Drawing.Point(241, 58);
            this.btnCustSearch.Name = "btnCustSearch";
            this.btnCustSearch.Size = new System.Drawing.Size(80, 30);
            this.btnCustSearch.TabIndex = 10;
            this.btnCustSearch.Text = "+ Add";
            this.btnCustSearch.UseVisualStyleBackColor = false;
            // 
            // lblCustComparison
            // 
            this.lblCustComparison.AutoSize = true;
            this.lblCustComparison.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCustComparison.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lblCustComparison.Location = new System.Drawing.Point(32, 107);
            this.lblCustComparison.Name = "lblCustComparison";
            this.lblCustComparison.Size = new System.Drawing.Size(225, 15);
            this.lblCustComparison.TabIndex = 11;
            this.lblCustComparison.Text = "Search comparison count: 0 comparisons";
            // 
            // CustomerForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(954, 581);
            this.Controls.Add(this.pnlRegisteredCustomers);
            this.Controls.Add(this.pnlCustomerDetails);
            this.Controls.Add(this.lblCustomerTabTitle);
            this.Name = "CustomerForm";
            this.Text = "CustomerForm";
            this.pnlCustomerDetails.ResumeLayout(false);
            this.pnlCustomerDetails.PerformLayout();
            this.pnlRegisteredCustomers.ResumeLayout(false);
            this.pnlRegisteredCustomers.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblCustomerTabTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlCustomerDetails;
        private Guna.UI2.WinForms.Guna2Panel pnlRegisteredCustomers;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label lblCardLeftTitle;
        private System.Windows.Forms.Label lblCardRightTitle;
        private System.Windows.Forms.Label lblCustId;
        private Guna.UI2.WinForms.Guna2TextBox txtCustAddress;
        private Guna.UI2.WinForms.Guna2TextBox txtCustContact;
        private Guna.UI2.WinForms.Guna2TextBox txtCustName;
        private Guna.UI2.WinForms.Guna2TextBox txtCustId;
        private System.Windows.Forms.Label lblCustAddress;
        private System.Windows.Forms.Label lblCustContact;
        private System.Windows.Forms.Label lblCustName;
        private System.Windows.Forms.Button btnCustAdd;
        private System.Windows.Forms.Button btnCustClear;
        private System.Windows.Forms.Button btnCustDelete;
        private System.Windows.Forms.Button btnCustUpdate;
        private Guna.UI2.WinForms.Guna2TextBox txtCustSearch;
        private System.Windows.Forms.Label lblCustSearch;
        private System.Windows.Forms.Button btnCustSearch;
        private System.Windows.Forms.Label lblCustComparison;
    }
}