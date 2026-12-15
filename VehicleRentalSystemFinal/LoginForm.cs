
using System;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class LoginForm : Form
    {
        private readonly LoginService _loginService;

        public LoginForm()
        {
            InitializeComponent();

            _loginService = new LoginService();

            txtPassword.UseSystemPasswordChar = true;

            chkShowPassword.Checked = false;
            chkShowPassword.CheckedChanged += chkShowPassword_CheckedChanged;
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            // Validate empty fields
            if (string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrEmpty(password))
            {
                MessageBox.Show(
                    "Please enter your email and password.",
                    "Required Fields",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );

                return;
            }

            try
            {
                // Authenticate administrator
                var admin = _loginService.Login(email, password);

                if (admin != null)
                {
                    MessageBox.Show(
                        "Welcome, " + admin.Username + "!",
                        "Login Successful",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information
                    );

                    // Open Main Dashboard
                    MainDashboardForm dashboard =
                        new MainDashboardForm(admin.AdminId);

                    dashboard.FormClosed += (s, args) => this.Close();

                    this.Hide();
                    dashboard.Show();
                }
                else
                {
                    MessageBox.Show(
                        "Invalid email or password.",
                        "Login Failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "An error occurred during login: " + ex.Message,
                    "System Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        // Show / Hide Password
        private void chkShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            if (chkShowPassword.Checked)
            {
                txtPassword.UseSystemPasswordChar = false;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.UseSystemPasswordChar = true;
                txtPassword.PasswordChar = '*';
            }
        }
    }
}
