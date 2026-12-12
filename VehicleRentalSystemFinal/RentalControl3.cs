
using System;
using System.Linq;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Models;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class RentalControl3 : UserControl
    {
        private RentalService rentalService = new RentalService();
        private VehicleService vehicleService = new VehicleService();
        private CustomerService customerService = new CustomerService();

        public RentalControl3()
        {
            InitializeComponent();

            // Event handlers
            dgvRentals.CellClick += dgvRentals_CellClick;
            cmbVehicle.SelectedIndexChanged += cmbVehicle_SelectedIndexChanged;
            nudDays.ValueChanged += nudDays_ValueChanged;
            btnConfirmRental.Click += btnConfirmRental_Click;
            btnReturnVehicle.Click += btnReturnVehicle_Click;

            // Default settings
            nudDays.Minimum = 1;
            nudDays.Value = 1;

            // Load data
            LoadVehicles();
            LoadCustomers();
            LoadRentals();

            CalculateTotal();
        }

        // LOAD AVAILABLE VEHICLES
        private void LoadVehicles()
        {
            cmbVehicle.DataSource = null;

            var vehicles = vehicleService.GetAllVehicles()
                .Where(v => v.Status == "Available")
                .ToList();

            cmbVehicle.DisplayMember = "DisplayInfo";
            cmbVehicle.ValueMember = "VehicleId";
            cmbVehicle.DataSource = vehicles;

            cmbVehicle.Enabled = vehicles.Count > 0;

            CalculateTotal();
        }

        // LOAD CUSTOMERS
        private void LoadCustomers()
        {
            cmbCustomer.DataSource = null;

            var customers = customerService.GetAllCustomers();

            cmbCustomer.DisplayMember = "DisplayInfo";
            cmbCustomer.ValueMember = "CustomerId";
            cmbCustomer.DataSource = customers;

            cmbCustomer.Enabled = customers.Count > 0;
        }

        // CALCULATE TOTAL
        private void CalculateTotal()
        {
            if (cmbVehicle.SelectedItem is Vehicle vehicle)
            {
                int days = (int)nudDays.Value;
                decimal total = vehicle.DailyRate * days;

                lblTotalAmount.Text = "Total Amount: ₱" + total.ToString("N2");
            }
            else
            {
                lblTotalAmount.Text = "Total Amount: ₱0.00";
            }
        }

        // VEHICLE SELECTION
        private void cmbVehicle_SelectedIndexChanged(
            object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // DURATION CHANGE
        private void nudDays_ValueChanged(
            object sender, EventArgs e)
        {
            CalculateTotal();
        }

        // CONFIRM RENTAL
        private void btnConfirmRental_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (cmbVehicle.SelectedItem == null)
                {
                    MessageBox.Show(
                        "No available vehicles. Please add or return a vehicle first.");
                    return;
                }

                if (cmbCustomer.SelectedItem == null)
                {
                    MessageBox.Show("Please select a customer.");
                    return;
                }

                int vehicleId = Convert.ToInt32(cmbVehicle.SelectedValue);
                int customerId = Convert.ToInt32(cmbCustomer.SelectedValue);
                int days = (int)nudDays.Value;

                rentalService.AddRental(vehicleId, customerId, days);

                MessageBox.Show(
                    "Rental confirmed successfully!",
                    "Success",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                LoadVehicles();
                LoadRentals();

                nudDays.Value = 1;
                CalculateTotal();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Rental Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }

        // LOAD RENTAL RECORDS
        private void LoadRentals()
        {
            dgvRentals.DataSource = null;
            dgvRentals.DataSource = rentalService.GetRentalRecords();

            // HIDE ID COLUMNS
            if (dgvRentals.Columns["RentalId"] != null)
                dgvRentals.Columns["RentalId"].Visible = false;

            if (dgvRentals.Columns["VehicleId"] != null)
                dgvRentals.Columns["VehicleId"].Visible = false;

            if (dgvRentals.Columns["CustomerId"] != null)
                dgvRentals.Columns["CustomerId"].Visible = false;

            // COLUMN HEADERS
            if (dgvRentals.Columns["TotalAmount"] != null)
                dgvRentals.Columns["TotalAmount"].HeaderText = "Total Amount";

            if (dgvRentals.Columns["RentalCode"] != null)
                dgvRentals.Columns["RentalCode"].HeaderText = "Rental Code";

            if (dgvRentals.Columns["RentalDate"] != null)
                dgvRentals.Columns["RentalDate"].HeaderText = "Rental Date";

            if (dgvRentals.Columns["ReturnDate"] != null)
                dgvRentals.Columns["ReturnDate"].HeaderText = "Return Date";

            // DATAGRIDVIEW SETTINGS
            dgvRentals.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvRentals.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvRentals.MultiSelect = false;
            dgvRentals.ReadOnly = true;
            dgvRentals.AllowUserToAddRows = false;
        }

        // SELECT RENTAL RECORD
        private void dgvRentals_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvRentals.Rows[e.RowIndex];

            if (row.Cells["TotalAmount"].Value != null)
            {
                decimal total = Convert.ToDecimal(
                    row.Cells["TotalAmount"].Value);

                lblTotalAmount.Text =
                    "Total Amount: ₱" + total.ToString("N2");
            }
        }

        // RETURN VEHICLE
        private void btnReturnVehicle_Click(
            object sender, EventArgs e)
        {
            try
            {
                if (dgvRentals.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a rental record.");
                    return;
                }

                int rentalId = Convert.ToInt32(
                    dgvRentals.SelectedRows[0]
                    .Cells["RentalId"].Value);

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to return this vehicle?",
                    "Confirm Return",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    rentalService.ReturnVehicle(rentalId);

                    MessageBox.Show(
                        "Vehicle returned successfully!",
                        "Success",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);

                    LoadVehicles();
                    LoadRentals();
                    CalculateTotal();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Return Error",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
        }
    }
}
