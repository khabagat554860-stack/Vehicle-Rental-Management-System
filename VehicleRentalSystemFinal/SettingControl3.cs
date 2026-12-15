using System;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class SettingControl3 : UserControl
    {
        private readonly int _adminId;
        private readonly LoginService _loginService = new LoginService();

        public SettingControl3()
            : this(0)
        {
        }

        public SettingControl3(int adminId)
        {
            InitializeComponent();
            _adminId = adminId;

            txtCurrentPassword.UseSystemPasswordChar = true;
            txtNewPassword.UseSystemPasswordChar = true;
            txtConfirmNewPass.UseSystemPasswordChar = true;

            btnUpdatePassword.Click += btnUpdatePassword_Click;
        }

        private void btnUpdatePassword_Click(object sender, System.EventArgs e)
        {
            if (_adminId <= 0)
            {
                MessageBox.Show(
                    "Please sign in as an administrator before changing your password.",
                    "Sign-In Required",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            string currentPassword = txtCurrentPassword.Text;
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmNewPass.Text;

            if (string.IsNullOrEmpty(currentPassword) ||
                string.IsNullOrEmpty(newPassword) ||
                string.IsNullOrEmpty(confirmPassword))
            {
                MessageBox.Show(
                    "Please fill in all password fields.",
                    "Required Fields",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (newPassword != confirmPassword)
            {
                MessageBox.Show(
                    "The new password and confirmation do not match.",
                    "Password Mismatch",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                txtConfirmNewPass.Clear();
                txtConfirmNewPass.Focus();
                return;
            }

            try
            {
                _loginService.ChangePassword(
                    _adminId,
                    currentPassword,
                    newPassword);

                txtCurrentPassword.Clear();
                txtNewPassword.Clear();
                txtConfirmNewPass.Clear();

                MessageBox.Show(
                    "Your password was changed successfully.",
                    "Password Updated",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (System.Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Unable to Change Password",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
