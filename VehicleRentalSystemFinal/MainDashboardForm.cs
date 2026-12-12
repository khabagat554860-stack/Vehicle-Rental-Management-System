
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

        // Track the currently displayed UserControl
        private UserControl activeControl = null;

        public MainDashboardForm()
        {
            InitializeComponent();
            this.MinimumSize = new Size(950, 620);

            // Keep dashboard inside the main content panel
            panelDashboard.Parent = mainPanel;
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

        // ==========================================
        // FORM LOAD
        // ==========================================

        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // ==========================================
        // NAVIGATION
        // ==========================================

        // LOAD USERCONTROL
        private void LoadControl(UserControl control)
        {
            // Remove only the previous UserControl
            if (activeControl != null)
            {
                mainPanel.Controls.Remove(activeControl);
                activeControl.Dispose();
                activeControl = null;
            }

            // Hide dashboard without removing it
            panelDashboard.Visible = false;
            mainPanel.AutoScroll = false;

            activeControl = control;

            // 1. Capture original design-time positions BEFORE Dock = Fill resizes it
            var resizer = new ResponsiveLayoutHelper();
            resizer.Attach(activeControl);

            // 2. Dock to fill mainPanel
            activeControl.Dock = DockStyle.Fill;

            // Fix label text colors
            ApplyPageTextColors(activeControl);

            // 3. Add to mainPanel and force initial scale to match current mainPanel size
            mainPanel.Controls.Add(activeControl);
            activeControl.BringToFront();
            resizer.ResizeNow(activeControl);
        }

        // ==========================================
        // FIX LABEL COLORS
        // ==========================================

        private void ApplyPageTextColors(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                // Change label text to dark gray
                if (control is Label)
                {
                    control.ForeColor = Color.FromArgb(45, 45, 45);
                }

                // Recursively check nested controls
                if (control.HasChildren)
                {
                    ApplyPageTextColors(control);
                }
            }
        }

        // ==========================================
        // SHOW DASHBOARD
        // ==========================================

        private void ShowDashboard()
        {
            // Remove currently displayed UserControl
            if (activeControl != null)
            {
                mainPanel.Controls.Remove(activeControl);
                activeControl.Dispose();
                activeControl = null;
            }

            // Make sure dashboard is still inside mainPanel
            if (!mainPanel.Controls.Contains(panelDashboard))
            {
                mainPanel.Controls.Add(panelDashboard);
            }

            // Restore dashboard
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.Visible = true;
            panelDashboard.BringToFront();

            // Refresh dashboard information
            LoadDashboardStatistics();
            LoadVehicleAvailability();
            LoadRecentRentals();
        }

        // ==========================================
        // DASHBOARD BUTTON
        // ==========================================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        // ==========================================
        // VEHICLES BUTTON
        // ==========================================

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            LoadControl(new VehicleControl());
        }

        // ==========================================
        // CUSTOMERS BUTTON
        // ==========================================

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            LoadControl(new CustomerControl());
        }

        // ==========================================
        // RENTALS BUTTON
        // ==========================================

        private void btnRentals_Click(object sender, EventArgs e)
        {
            LoadControl(new RentalControl3());
        }

        // ==========================================
        // SETTINGS BUTTON
        // ==========================================

        private void btnSettings_Click(object sender, EventArgs e)
        {
            LoadControl(new SettingControl3());
        }

        // ==========================================
        // EXIT BUTTON
        // ==========================================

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

        // ==========================================
        // EXISTING EVENT
        // ==========================================

        private void lblDsaLogsTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
