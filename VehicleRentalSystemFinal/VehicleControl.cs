
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Models;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class VehicleControl : UserControl
    {
        private VehicleService vehicleService = new VehicleService();

        public VehicleControl()
        {
            InitializeComponent();

            this.Load += VehicleControl_Load;
            dgvVehicles.CellClick += dgvVehicles_CellClick;
            btnSortDsa.Click += btnSortDsa_Click;
        }

        private void LoadVehicles()
        {
            dgvVehicles.DataSource = null;
            dgvVehicles.AutoGenerateColumns = true;
            dgvVehicles.DataSource = vehicleService.GetAllVehicles();

            dgvVehicles.Columns["VehicleId"].Visible = false;
            dgvVehicles.Columns["DisplayInfo"].Visible = false;
            dgvVehicles.Columns["VehicleCode"].HeaderText = "Vehicle ID";
            dgvVehicles.Columns["Model"].Visible = false;

            dgvVehicles.ReadOnly = true;
            dgvVehicles.AllowUserToAddRows = false;
            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.MultiSelect = false;
            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void dgvVehicles_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvVehicles.Rows[e.RowIndex];

                txtVehicleId.Text = row.Cells["VehicleId"].Value?.ToString();
                txtModel.Text = row.Cells["Brand"].Value?.ToString();
                txtPlateNo.Text = row.Cells["PlateNumber"].Value?.ToString();
                txtRate.Text = row.Cells["DailyRate"].Value?.ToString();

                chkAvailable.Checked =
                    row.Cells["Status"].Value?.ToString() == "Available";
            }
        }

        private void VehicleControl_Load(object sender, EventArgs e)
        {
            LoadVehicles();

            cmbSort.Items.Clear();
            cmbSort.Items.Add("Brand (A-Z)");
            cmbSort.Items.Add("Brand (Z-A)");

            cmbSort.SelectedIndex = 0;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtModel.Text) ||
                    string.IsNullOrWhiteSpace(txtPlateNo.Text) ||
                    string.IsNullOrWhiteSpace(txtRate.Text))
                {
                    MessageBox.Show("Please fill in all required fields.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtRate.Text, out decimal rate) || rate <= 0)
                {
                    MessageBox.Show("Please enter a valid daily rate.",
                        "Invalid Rate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Vehicle vehicle = new Vehicle
                {
                    Brand = txtModel.Text.Trim(),
                    PlateNumber = txtPlateNo.Text.Trim(),
                    DailyRate = rate,
                    Status = chkAvailable.Checked ? "Available" : "Unavailable"
                };

                vehicleService.AddVehicle(vehicle);
                LoadVehicles();

                MessageBox.Show("Vehicle added successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding vehicle: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVehicleId.Text) ||
                    string.IsNullOrWhiteSpace(txtModel.Text) ||
                    string.IsNullOrWhiteSpace(txtPlateNo.Text) ||
                    string.IsNullOrWhiteSpace(txtRate.Text))
                {
                    MessageBox.Show("Please fill in all required fields.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtVehicleId.Text, out int vehicleId))
                {
                    MessageBox.Show("Invalid Vehicle ID.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtRate.Text, out decimal rate) || rate <= 0)
                {
                    MessageBox.Show("Please enter a valid daily rate.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                Vehicle vehicle = new Vehicle
                {
                    VehicleId = vehicleId,
                    Brand = txtModel.Text.Trim(),
                    PlateNumber = txtPlateNo.Text.Trim(),
                    DailyRate = rate,
                    Status = chkAvailable.Checked ? "Available" : "Unavailable"
                };

                vehicleService.UpdateVehicle(vehicle);
                LoadVehicles();

                MessageBox.Show("Vehicle updated successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating vehicle: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVehicleId.Text))
                {
                    MessageBox.Show("Please select a vehicle to delete.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtVehicleId.Text, out int vehicleId))
                {
                    MessageBox.Show("Invalid Vehicle ID.",
                        "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this vehicle?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.No)
                    return;

                vehicleService.DeleteVehicle(vehicleId);
                LoadVehicles();

                MessageBox.Show("Vehicle deleted successfully!",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                btnClear_Click(sender, e);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting vehicle: " + ex.Message,
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtVehicleId.Clear();
            txtModel.Clear();
            txtPlateNo.Clear();
            txtRate.Clear();

            chkAvailable.Checked = true;
            txtModel.Focus();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                dgvVehicles.DataSource = null;
                dgvVehicles.DataSource =
                    vehicleService.SearchVehicle(txtSearch.Text.Trim());
            }
            catch (Exception ex)
            {
                MessageBox.Show("Search error: " + ex.Message);
            }
        }

        private void btnSortDsa_Click(object sender, EventArgs e)
        {
            try
            {
                if (cmbSort.SelectedItem == null)
                {
                    MessageBox.Show("Please select a sorting option.");
                    return;
                }

                List<Vehicle> vehicles;

                string sortOption = cmbSort.SelectedItem.ToString();

                if (sortOption == "Brand (A-Z)")
                {
                    vehicles = vehicleService.QuickSortVehiclesByName();
                }
                else
                {
                    vehicles = vehicleService.GetAllVehicles()
                        .OrderByDescending(v => v.Brand)
                        .ToList();
                }

                dgvVehicles.DataSource = null;
                dgvVehicles.DataSource = vehicles;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Sorting error: " + ex.Message);
            }
        }

        private void btnResetSearch_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            LoadVehicles();
        }
    }
}
