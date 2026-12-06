namespace VehicleRentalSystemFinal
{
    partial class SettingsControl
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
            this.lblSettingsTabTitle = new System.Windows.Forms.Label();
            this.pnlDbConfig = new Guna.UI2.WinForms.Guna2Panel();
            this.pnlUserSecurity = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblDbConfigTitle = new System.Windows.Forms.Label();
            this.lblDbHost = new System.Windows.Forms.Label();
            this.txtDbHost = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblDbUser = new System.Windows.Forms.Label();
            this.lblDbPass = new System.Windows.Forms.Label();
            this.txtDbUser = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtDbPass = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnTestDb = new System.Windows.Forms.Button();
            this.btnSaveDb = new System.Windows.Forms.Button();
            this.lblUserSecurityTitle = new System.Windows.Forms.Label();
            this.lblCurrentUser = new System.Windows.Forms.Label();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.lblConfirmNewPass = new System.Windows.Forms.Label();
            this.txtCurrentUser = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtNewPassword = new Guna.UI2.WinForms.Guna2TextBox();
            this.txtConfirmNewPass = new Guna.UI2.WinForms.Guna2TextBox();
            this.btnUpdatePassword = new System.Windows.Forms.Button();
            this.pnlDbConfig.SuspendLayout();
            this.pnlUserSecurity.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblSettingsTabTitle
            // 
            this.lblSettingsTabTitle.AutoSize = true;
            this.lblSettingsTabTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSettingsTabTitle.Location = new System.Drawing.Point(12, 9);
            this.lblSettingsTabTitle.Name = "lblSettingsTabTitle";
            this.lblSettingsTabTitle.Size = new System.Drawing.Size(186, 21);
            this.lblSettingsTabTitle.TabIndex = 0;
            this.lblSettingsTabTitle.Text = "TAB: SYSTEM SETTINGS";
            // 
            // pnlDbConfig
            // 
            this.pnlDbConfig.BackColor = System.Drawing.Color.White;
            this.pnlDbConfig.Controls.Add(this.btnSaveDb);
            this.pnlDbConfig.Controls.Add(this.btnTestDb);
            this.pnlDbConfig.Controls.Add(this.txtDbPass);
            this.pnlDbConfig.Controls.Add(this.txtDbUser);
            this.pnlDbConfig.Controls.Add(this.lblDbPass);
            this.pnlDbConfig.Controls.Add(this.lblDbUser);
            this.pnlDbConfig.Controls.Add(this.txtDbHost);
            this.pnlDbConfig.Controls.Add(this.lblDbHost);
            this.pnlDbConfig.Controls.Add(this.guna2Panel1);
            this.pnlDbConfig.Location = new System.Drawing.Point(16, 49);
            this.pnlDbConfig.Name = "pnlDbConfig";
            this.pnlDbConfig.Size = new System.Drawing.Size(290, 520);
            this.pnlDbConfig.TabIndex = 1;
            // 
            // pnlUserSecurity
            // 
            this.pnlUserSecurity.BackColor = System.Drawing.Color.White;
            this.pnlUserSecurity.Controls.Add(this.btnUpdatePassword);
            this.pnlUserSecurity.Controls.Add(this.txtConfirmNewPass);
            this.pnlUserSecurity.Controls.Add(this.txtNewPassword);
            this.pnlUserSecurity.Controls.Add(this.txtCurrentUser);
            this.pnlUserSecurity.Controls.Add(this.lblConfirmNewPass);
            this.pnlUserSecurity.Controls.Add(this.lblNewPassword);
            this.pnlUserSecurity.Controls.Add(this.lblCurrentUser);
            this.pnlUserSecurity.Controls.Add(this.guna2Panel3);
            this.pnlUserSecurity.Location = new System.Drawing.Point(328, 49);
            this.pnlUserSecurity.Name = "pnlUserSecurity";
            this.pnlUserSecurity.Size = new System.Drawing.Size(605, 520);
            this.pnlUserSecurity.TabIndex = 2;
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.Controls.Add(this.lblDbConfigTitle);
            this.guna2Panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel1.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(290, 42);
            this.guna2Panel1.TabIndex = 0;
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.Controls.Add(this.lblUserSecurityTitle);
            this.guna2Panel3.Dock = System.Windows.Forms.DockStyle.Top;
            this.guna2Panel3.Location = new System.Drawing.Point(0, 0);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(605, 42);
            this.guna2Panel3.TabIndex = 0;
            // 
            // lblDbConfigTitle
            // 
            this.lblDbConfigTitle.AutoSize = true;
            this.lblDbConfigTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDbConfigTitle.Location = new System.Drawing.Point(23, 15);
            this.lblDbConfigTitle.Name = "lblDbConfigTitle";
            this.lblDbConfigTitle.Size = new System.Drawing.Size(175, 20);
            this.lblDbConfigTitle.TabIndex = 0;
            this.lblDbConfigTitle.Text = "Database Configuration";
            // 
            // lblDbHost
            // 
            this.lblDbHost.AutoSize = true;
            this.lblDbHost.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDbHost.Location = new System.Drawing.Point(16, 61);
            this.lblDbHost.Name = "lblDbHost";
            this.lblDbHost.Size = new System.Drawing.Size(76, 17);
            this.lblDbHost.TabIndex = 1;
            this.lblDbHost.Text = "Server Host";
            // 
            // txtDbHost
            // 
            this.txtDbHost.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDbHost.DefaultText = "";
            this.txtDbHost.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDbHost.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDbHost.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDbHost.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDbHost.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDbHost.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDbHost.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDbHost.Location = new System.Drawing.Point(19, 90);
            this.txtDbHost.Name = "txtDbHost";
            this.txtDbHost.PlaceholderText = "";
            this.txtDbHost.SelectedText = "";
            this.txtDbHost.Size = new System.Drawing.Size(250, 36);
            this.txtDbHost.TabIndex = 2;
            // 
            // lblDbUser
            // 
            this.lblDbUser.AutoSize = true;
            this.lblDbUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDbUser.Location = new System.Drawing.Point(16, 146);
            this.lblDbUser.Name = "lblDbUser";
            this.lblDbUser.Size = new System.Drawing.Size(67, 17);
            this.lblDbUser.TabIndex = 3;
            this.lblDbUser.Text = "Username";
            // 
            // lblDbPass
            // 
            this.lblDbPass.AutoSize = true;
            this.lblDbPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDbPass.Location = new System.Drawing.Point(16, 234);
            this.lblDbPass.Name = "lblDbPass";
            this.lblDbPass.Size = new System.Drawing.Size(64, 17);
            this.lblDbPass.TabIndex = 4;
            this.lblDbPass.Text = "Password";
            // 
            // txtDbUser
            // 
            this.txtDbUser.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDbUser.DefaultText = "";
            this.txtDbUser.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDbUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDbUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDbUser.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDbUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDbUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDbUser.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDbUser.Location = new System.Drawing.Point(19, 175);
            this.txtDbUser.Name = "txtDbUser";
            this.txtDbUser.PlaceholderText = "";
            this.txtDbUser.SelectedText = "";
            this.txtDbUser.Size = new System.Drawing.Size(250, 36);
            this.txtDbUser.TabIndex = 5;
            // 
            // txtDbPass
            // 
            this.txtDbPass.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDbPass.DefaultText = "";
            this.txtDbPass.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDbPass.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDbPass.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDbPass.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDbPass.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDbPass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtDbPass.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDbPass.Location = new System.Drawing.Point(19, 265);
            this.txtDbPass.Name = "txtDbPass";
            this.txtDbPass.PlaceholderText = "";
            this.txtDbPass.SelectedText = "";
            this.txtDbPass.Size = new System.Drawing.Size(250, 36);
            this.txtDbPass.TabIndex = 6;
            // 
            // btnTestDb
            // 
            this.btnTestDb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnTestDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnTestDb.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTestDb.ForeColor = System.Drawing.Color.White;
            this.btnTestDb.Location = new System.Drawing.Point(0, 354);
            this.btnTestDb.Name = "btnTestDb";
            this.btnTestDb.Size = new System.Drawing.Size(290, 60);
            this.btnTestDb.TabIndex = 7;
            this.btnTestDb.Text = "Test Connection";
            this.btnTestDb.UseVisualStyleBackColor = false;
            // 
            // btnSaveDb
            // 
            this.btnSaveDb.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnSaveDb.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveDb.Font = new System.Drawing.Font("Segoe UI", 20.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnSaveDb.ForeColor = System.Drawing.Color.White;
            this.btnSaveDb.Location = new System.Drawing.Point(0, 420);
            this.btnSaveDb.Name = "btnSaveDb";
            this.btnSaveDb.Size = new System.Drawing.Size(290, 60);
            this.btnSaveDb.TabIndex = 8;
            this.btnSaveDb.Text = "Save Settings";
            this.btnSaveDb.UseVisualStyleBackColor = false;
            // 
            // lblUserSecurityTitle
            // 
            this.lblUserSecurityTitle.AutoSize = true;
            this.lblUserSecurityTitle.Font = new System.Drawing.Font("Segoe UI", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblUserSecurityTitle.Location = new System.Drawing.Point(16, 15);
            this.lblUserSecurityTitle.Name = "lblUserSecurityTitle";
            this.lblUserSecurityTitle.Size = new System.Drawing.Size(167, 20);
            this.lblUserSecurityTitle.TabIndex = 1;
            this.lblUserSecurityTitle.Text = "User Account & Security";
            // 
            // lblCurrentUser
            // 
            this.lblCurrentUser.AutoSize = true;
            this.lblCurrentUser.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrentUser.Location = new System.Drawing.Point(22, 61);
            this.lblCurrentUser.Name = "lblCurrentUser";
            this.lblCurrentUser.Size = new System.Drawing.Size(82, 17);
            this.lblCurrentUser.TabIndex = 2;
            this.lblCurrentUser.Text = "Current User";
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblNewPassword.Location = new System.Drawing.Point(22, 146);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(112, 17);
            this.lblNewPassword.TabIndex = 3;
            this.lblNewPassword.Text = "Change Password";
            // 
            // lblConfirmNewPass
            // 
            this.lblConfirmNewPass.AutoSize = true;
            this.lblConfirmNewPass.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblConfirmNewPass.Location = new System.Drawing.Point(17, 234);
            this.lblConfirmNewPass.Name = "lblConfirmNewPass";
            this.lblConfirmNewPass.Size = new System.Drawing.Size(144, 17);
            this.lblConfirmNewPass.TabIndex = 4;
            this.lblConfirmNewPass.Text = "Confirm New Password";
            // 
            // txtCurrentUser
            // 
            this.txtCurrentUser.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtCurrentUser.DefaultText = "System Admin";
            this.txtCurrentUser.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtCurrentUser.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtCurrentUser.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCurrentUser.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtCurrentUser.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCurrentUser.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtCurrentUser.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtCurrentUser.Location = new System.Drawing.Point(20, 90);
            this.txtCurrentUser.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtCurrentUser.Name = "txtCurrentUser";
            this.txtCurrentUser.PlaceholderText = "";
            this.txtCurrentUser.SelectedText = "";
            this.txtCurrentUser.Size = new System.Drawing.Size(250, 36);
            this.txtCurrentUser.TabIndex = 5;
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtNewPassword.DefaultText = "";
            this.txtNewPassword.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtNewPassword.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtNewPassword.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNewPassword.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtNewPassword.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtNewPassword.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtNewPassword.Location = new System.Drawing.Point(25, 175);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PlaceholderText = "";
            this.txtNewPassword.SelectedText = "";
            this.txtNewPassword.Size = new System.Drawing.Size(250, 36);
            this.txtNewPassword.TabIndex = 6;
            // 
            // txtConfirmNewPass
            // 
            this.txtConfirmNewPass.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtConfirmNewPass.DefaultText = "";
            this.txtConfirmNewPass.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtConfirmNewPass.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtConfirmNewPass.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtConfirmNewPass.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtConfirmNewPass.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtConfirmNewPass.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.txtConfirmNewPass.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtConfirmNewPass.Location = new System.Drawing.Point(20, 265);
            this.txtConfirmNewPass.Name = "txtConfirmNewPass";
            this.txtConfirmNewPass.PlaceholderText = "";
            this.txtConfirmNewPass.SelectedText = "";
            this.txtConfirmNewPass.Size = new System.Drawing.Size(250, 36);
            this.txtConfirmNewPass.TabIndex = 7;
            // 
            // btnUpdatePassword
            // 
            this.btnUpdatePassword.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(58)))), ((int)(((byte)(124)))), ((int)(((byte)(165)))));
            this.btnUpdatePassword.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnUpdatePassword.ForeColor = System.Drawing.Color.White;
            this.btnUpdatePassword.Location = new System.Drawing.Point(20, 327);
            this.btnUpdatePassword.Name = "btnUpdatePassword";
            this.btnUpdatePassword.Size = new System.Drawing.Size(250, 32);
            this.btnUpdatePassword.TabIndex = 8;
            this.btnUpdatePassword.Text = "Update Password";
            this.btnUpdatePassword.UseVisualStyleBackColor = false;
            // 
            // SettingsControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(954, 581);
            this.Controls.Add(this.pnlUserSecurity);
            this.Controls.Add(this.pnlDbConfig);
            this.Controls.Add(this.lblSettingsTabTitle);
            this.Name = "SettingsControl";
            this.Text = "SettingsControl";
            this.pnlDbConfig.ResumeLayout(false);
            this.pnlDbConfig.PerformLayout();
            this.pnlUserSecurity.ResumeLayout(false);
            this.pnlUserSecurity.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSettingsTabTitle;
        private Guna.UI2.WinForms.Guna2Panel pnlDbConfig;
        private Guna.UI2.WinForms.Guna2Panel pnlUserSecurity;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
        private System.Windows.Forms.Label lblDbConfigTitle;
        private System.Windows.Forms.Label lblDbHost;
        private Guna.UI2.WinForms.Guna2TextBox txtDbHost;
        private Guna.UI2.WinForms.Guna2TextBox txtDbPass;
        private Guna.UI2.WinForms.Guna2TextBox txtDbUser;
        private System.Windows.Forms.Label lblDbPass;
        private System.Windows.Forms.Label lblDbUser;
        private System.Windows.Forms.Button btnTestDb;
        private System.Windows.Forms.Button btnSaveDb;
        private System.Windows.Forms.Label lblUserSecurityTitle;
        private Guna.UI2.WinForms.Guna2TextBox txtConfirmNewPass;
        private Guna.UI2.WinForms.Guna2TextBox txtNewPassword;
        private Guna.UI2.WinForms.Guna2TextBox txtCurrentUser;
        private System.Windows.Forms.Label lblConfirmNewPass;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.Label lblCurrentUser;
        private System.Windows.Forms.Button btnUpdatePassword;
    }
}