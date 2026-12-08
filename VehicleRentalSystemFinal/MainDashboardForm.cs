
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

        public MainDashboardForm()
        {
            InitializeComponent();
            this.Load += MainDashboardForm_Load;
        }

        // LOAD DASHBOARD
        private void MainDashboardForm_Load(object sender, EventArgs e)
        {
            LoadDashboardStatistics();
            LoadVehicleAvailability();
            LoadRecentRentals();
        }

        // DASHBOARD STATISTICS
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
                MessageBox.Show("Dashboard Statistics Error: " + ex.Message);
            }
        }

        // VEHICLE AVAILABILITY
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
                MessageBox.Show("Vehicle Availability Error: " + ex.Message);
            }
        }

        // RECENT RENTALS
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
                MessageBox.Show("Recent Rentals Error: " + ex.Message);
            }
        }

        // DATAGRIDVIEW DESIGN
        private void StyleDataGridView(DataGridView dgv)
        {
            // GENERAL SETTINGS
            dgv.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;

            dgv.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgv.MultiSelect = false;

            // NORMAL CELL COLORS
            dgv.DefaultCellStyle.BackColor = Color.White;
            dgv.DefaultCellStyle.ForeColor = Color.Black;

            // SELECTED CELL COLORS
            dgv.DefaultCellStyle.SelectionBackColor =
                Color.LightSteelBlue;

            dgv.DefaultCellStyle.SelectionForeColor =
                Color.Black;

            // ALTERNATING ROW COLORS
            dgv.AlternatingRowsDefaultCellStyle.BackColor =
                Color.WhiteSmoke;

            dgv.AlternatingRowsDefaultCellStyle.ForeColor =
                Color.Black;

            // HEADER DESIGN
            dgv.ColumnHeadersDefaultCellStyle.BackColor =
                Color.White;

            dgv.ColumnHeadersDefaultCellStyle.ForeColor =
                Color.Black;

            dgv.ColumnHeadersDefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Bold);

            dgv.EnableHeadersVisualStyles = false;

            // ROW DESIGN
            dgv.DefaultCellStyle.Font =
                new Font("Segoe UI", 10, FontStyle.Regular);

            dgv.RowTemplate.Height = 30;

            // CLEAR SELECTION
            dgv.ClearSelection();
            dgv.CurrentCell = null;
        }

        private void lblDsaLogsTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
