using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Data;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class MainDashboardForm : Form
    {
        private readonly int _adminId;
        private RentalService rentalService = new RentalService();

        // Track the currently displayed UserControl
        private UserControl activeControl = null;
        private Button activeNavButton = null;

        public MainDashboardForm()
            : this(0)
        {
        }

        public MainDashboardForm(int adminId)
        {
            InitializeComponent();
            _adminId = adminId;
            this.MinimumSize = new Size(950, 620);
            this.DoubleBuffered = true;

            // Soft modern background for dashboard
            panelDashboard.BackColor = Color.FromArgb(244, 246, 249);

            // Style KPI cards automatically via their parent panels
            StyleStatCard(lblTotalVehicles.Parent as Panel, Color.FromArgb(37, 99, 235));   // Blue
            StyleStatCard(lblActiveRentals.Parent as Panel, Color.FromArgb(217, 119, 6));  // Amber
            StyleStatCard(lblTotalRevenue.Parent as Panel, Color.FromArgb(22, 163, 74));   // Green

            // Make dashboard auto-scale on window resize/maximize
            var dashboardResizer = new ResponsiveLayoutHelper();
            dashboardResizer.Attach(panelDashboard);

            // Keep dashboard inside the main content panel
            panelDashboard.Parent = mainPanel;
            panelDashboard.Dock = DockStyle.Fill;
            panelDashboard.Visible = true;
            panelDashboard.BringToFront();

            // Setup sidebar hover & click events
            SetupSidebarButtons();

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
        // SIDEBAR & NAVIGATION
        // ==========================================

        private void SetupSidebarButtons()
        {
            Button[] navButtons = { btnDashboard, btnVehicles, btnCustomers, btnRentals, btnSettings };

            foreach (var btn in navButtons)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.Cursor = Cursors.Hand;

                btn.MouseEnter += (s, e) =>
                {
                    if (btn != activeNavButton)
                        btn.BackColor = Color.FromArgb(38, 52, 79);
                };

                btn.MouseLeave += (s, e) =>
                {
                    if (btn != activeNavButton)
                        btn.BackColor = Color.FromArgb(27, 38, 59);
                };
            }

            btnExit.FlatStyle = FlatStyle.Flat;
            btnExit.FlatAppearance.BorderSize = 0;
            btnExit.Cursor = Cursors.Hand;
            btnExit.BackColor = Color.FromArgb(27, 38, 59);
            btnExit.ForeColor = Color.FromArgb(248, 113, 113);
            btnExit.MouseEnter += (s, e) => btnExit.BackColor = Color.FromArgb(185, 28, 28);
            btnExit.MouseLeave += (s, e) => btnExit.BackColor = Color.FromArgb(27, 38, 59);

            btnDashboard.Click += btnDashboard_Click;
            btnVehicles.Click += btnVehicles_Click;
            btnCustomers.Click += btnCustomers_Click;
            btnRentals.Click += btnRentals_Click;
            btnSettings.Click += btnSettings_Click;
            btnExit.Click += btnExit_Click;
        }

        private void SetActiveNavButton(Button activeButton)
        {
            activeNavButton = activeButton;
            Button[] navButtons = { btnDashboard, btnVehicles, btnCustomers, btnRentals, btnSettings };

            foreach (var btn in navButtons)
            {
                btn.BackColor = Color.FromArgb(27, 38, 59);
                btn.ForeColor = Color.FromArgb(203, 213, 225);
                btn.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
            }

            if (activeButton != null)
            {
                activeButton.BackColor = Color.FromArgb(37, 99, 235);
                activeButton.ForeColor = Color.White;
                activeButton.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            }
        }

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

            // Fix only invisible/white label text colors without wiping custom styling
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
                if (control is Label && (control.ForeColor == Color.White || control.ForeColor == SystemColors.ControlText))
                {
                    control.ForeColor = Color.FromArgb(45, 45, 45);
                }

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
            SetActiveNavButton(btnDashboard);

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
        // NAVIGATION CLICKS
        // ==========================================

        private void btnDashboard_Click(object sender, EventArgs e)
        {
            ShowDashboard();
        }

        private void btnVehicles_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnVehicles);
            LoadControl(new VehicleControl());
        }

        private void btnCustomers_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnCustomers);
            LoadControl(new CustomerControl());
        }

        private void btnRentals_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnRentals);
            LoadControl(new RentalControl3());
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            SetActiveNavButton(btnSettings);
            LoadControl(new SettingControl3(_adminId));
        }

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
                    lblTotalVehicles.Text =
                        db.Vehicles.Count().ToString();

                    lblActiveRentals.Text =
                        db.Rentals.Count(r => r.Status == "Active").ToString();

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
                        "VehicleName", "Vehicle");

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
                    "RentalCode", "Rental Code");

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
        // DATAGRIDVIEW & CARD STYLING
        // ==========================================

        private void StyleDataGridView(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.RowHeadersVisible = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;

            dgv.BackgroundColor = Color.White;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = Color.FromArgb(230, 234, 240);

            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.FromArgb(224, 238, 255);
            dgv.DefaultCellStyle.SelectionForeColor =
                Color.FromArgb(15, 23, 42);
            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.FromArgb(248, 250, 252);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.FromArgb(30, 41, 59);

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.FromArgb(241, 245, 249);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.FromArgb(51, 65, 85);
            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersHeightSizeMode =
                DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = 38;

            dgv.RowTemplate.Height = 36;

            dgv.CellFormatting -= Dgv_CellFormatting;
            dgv.CellFormatting += Dgv_CellFormatting;

            dgv.ClearSelection();
            dgv.CurrentCell = null;
        }

        private void Dgv_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            var dgv = sender as DataGridView;
            if (dgv == null || e.RowIndex < 0) return;

            if (dgv.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

                if (status.Equals("Available", StringComparison.OrdinalIgnoreCase) ||
                    status.Equals("Returned", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74);
                }
                else if (status.Equals("Rented", StringComparison.OrdinalIgnoreCase) ||
                         status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);
                }
                else if (status.Equals("Unavailable", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(220, 38, 38);
                }
            }
        }

        private void StyleStatCard(Panel card, Color accentColor)
        {
            if (card == null) return;

            card.BackColor = Color.White;
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
                }
                using (var brush = new SolidBrush(accentColor))
                {
                    e.Graphics.FillRectangle(brush, 0, 0, card.Width, 4);
                }
            };
        }

        // ==========================================
        // EXISTING EVENT
        // ==========================================

        private void lblDsaLogsTitle_Click(object sender, EventArgs e)
        {

        }

        private void panelDashboard_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}