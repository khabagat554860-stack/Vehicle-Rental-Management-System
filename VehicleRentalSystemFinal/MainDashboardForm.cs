
using System;
using System.Linq;
using System.Drawing;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class MainDashboardForm : Form
    {
        private RentalService rentalService = new RentalService();
        private Form activeForm = null;

        public MainDashboardForm()
        {
            InitializeComponent();
            panelDashboard.Parent = panelContent;
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.Visible = true;
            panelDashboard.BringToFront();

            // NAVIGATION EVENTS
            btnDashboard.Click += btnDashboard_Click;
            btnVehicles.Click += btnVehicles_Click;
            btnCustomers.Click += btnCustomers_Click;
            btnRentals.Click += btnRentals_Click;
            btnSettings.Click += btnSettings_Click;
            btnExit.Click += btnExit_Click;

            this.Load += MainDashboardForm_Load;
        }

        // FORM LOAD
        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // ==========================================
        // NAVIGATION
        // ==========================================

        // OPEN CHILD FORM

        private void OpenChildForm(Form childForm)
        {
            // Close previous page
            if (activeForm != null)
            {
                panelContent.Controls.Remove(activeForm);
                activeForm.Close();
                activeForm.Dispose();
                activeForm = null;
            }

            // Hide dashboard
            panelDashboard.Visible = false;

            // Configure content panel
            panelContent.AutoScroll = true;

            // Preserve the original Designer dimensions
            Size originalSize = childForm.Size;

            // Configure child form
            activeForm = childForm;

            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.StartPosition = FormStartPosition.Manual;

            // IMPORTANT: Do not use Dock = Fill
            childForm.Dock = DockStyle.None;

            childForm.Location = new Point(0, 0);
            childForm.Size = originalSize;

            // Display page
            panelContent.Controls.Add(childForm);

            childForm.Show();
            childForm.BringToFront();
        }

        // SHOW DASHBOARD
        private void ShowDashboard()
        {
            if (activeForm != null)
            {
                panelContent.Controls.Remove(activeForm);
                activeForm.Close();
                activeForm.Dispose();
                activeForm = null;
            }

            panelDashboard.Visible = true;
            panelDashboard.BringToFront();

            LoadDashboardStatistics();
            LoadVehicleAvailability();
            LoadRecentRentals();
        }

        // DASHBOARD BUTTON
        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // VEHICLES BUTTON
        private void btnVehicles_Click(object sender, EventArgs e)
        {
            OpenChildForm(new VehiclesControl());
        }

        // CUSTOMERS BUTTON
        private void btnCustomers_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CustomerControl());
        }

        // RENTALS BUTTON
        private void btnRentals_Click(object sender, EventArgs e)
        {
            OpenChildForm(new RentalControl());
        }

        // SETTINGS BUTTON
        private void btnSettings_Click(object sender, EventArgs e)
        {
            OpenChildForm(new SettingsControl());
        }

        // EXIT BUTTON
        private void btnExit_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Are you sure you want to exit?",
                "Confirm Exit",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        // ==========================================
        // DASHBOARD STATISTICS
        // ==========================================

        private void LoadDashboardStatistics()
        {
            try
            {
                using (var db = new ApplicationDbContext())
                {
                    // TOTAL VEHICLES
                    lblTotalVehicles.Text =
                        db.Vehicles.Count().ToString();

                    // ACTIVE RENTALS
                    lblActiveRentals.Text =
                        db.Rentals.Count(r => r.Status == "Active").ToString();

                    // TOTAL REVENUE
                    decimal revenue = db.Rentals
                        .Select(r => r.TotalAmount)
                        .ToList()
                        .Sum();

                    lblTotalRevenue.Text = "₱" + revenue.ToString("N2");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Dashboard Statistics Error: " + ex.Message
                );
            }
        }

        // ==========================================
        // VEHICLE AVAILABILITY
        // ==========================================

        private void LoadVehicleAvailability()
        {
            try
            {
                using (var db = new ApplicationDbContext())
                {
                    var vehicles = db.Vehicles.ToList();

                    dgvVehicleAvailability.DataSource = null;
                    dgvVehicleAvailability.Rows.Clear();
                    dgvVehicleAvailability.Columns.Clear();

                    dgvVehicleAvailability.AutoGenerateColumns = false;

                    dgvVehicleAvailability.Columns.Add(
                        "VehicleName", "VehicleName");

                    dgvVehicleAvailability.Columns.Add(
                        "Status", "Status");

                    foreach (var v in vehicles)
                    {
                        string vehicleName =
                            v.VehicleCode + " - " +
                            v.Brand + " " + v.Model;

                        dgvVehicleAvailability.Rows.Add(
                            vehicleName,
                            v.Status
                        );
                    }

                    StyleDataGridView(dgvVehicleAvailability);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Vehicle Availability Error: " + ex.Message
                );
            }
        }

        // ==========================================
        // RECENT RENTALS
        // ==========================================

        private void LoadRecentRentals()
        {
            try
            {
                var rentals = rentalService.GetRentalRecords()
                    .OrderByDescending(r => r.RentalDate)
                    .Take(10)
                    .ToList();

                dgvRecentRentals.DataSource = null;
                dgvRecentRentals.Rows.Clear();
                dgvRecentRentals.Columns.Clear();

                dgvRecentRentals.AutoGenerateColumns = false;

                dgvRecentRentals.Columns.Add(
                    "RentalCode", "RentalCode");

                dgvRecentRentals.Columns.Add(
                    "Customer", "Customer");

                dgvRecentRentals.Columns.Add(
                    "Vehicle", "Vehicle");

                dgvRecentRentals.Columns.Add(
                    "Status", "Status");

                foreach (var r in rentals)
                {
                    dgvRecentRentals.Rows.Add(
                        r.RentalCode,
                        r.Customer,
                        r.Vehicle,
                        r.Status
                    );
                }

                StyleDataGridView(dgvRecentRentals);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Recent Rentals Error: " + ex.Message
                );
            }
        }

        // ==========================================
        // DATAGRIDVIEW STYLING
        // ==========================================

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;

            dgv.DefaultCellStyle.SelectionBackColor =
                Color.LightSteelBlue;

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.WhiteSmoke;

            dgv.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.Black;

            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.Black;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgv.EnableHeadersVisualStyles = false;

            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Regular);

            dgv.RowTemplate.Height = 30;

            dgv.ClearSelection();
            dgv.CurrentCell = null;
        }

        // EXISTING EVENT
        private void lblDsaLogsTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
