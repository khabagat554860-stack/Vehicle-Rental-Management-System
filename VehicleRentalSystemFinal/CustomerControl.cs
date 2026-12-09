
using System;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Models;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class CustomerControl : UserControl
    {
        private CustomerService customerService = new CustomerService();

        public CustomerControl()
        {
            InitializeComponent();

            Load += CustomerForm_Load;

            dgvCustomers.CellClick += dgvCustomers_CellClick;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSort.Click += btnSort_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        // FORM LOAD
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            cmbSort.Items.Clear();
            cmbSort.Items.Add("Full Name (A-Z)");
            cmbSort.Items.Add("Full Name (Z-A)");
            cmbSort.SelectedIndex = 0;

            txtCustomerId.ReadOnly = true;

            LoadCustomers();
            ClearFields();
        }

        // LOAD CUSTOMERS
        private void LoadCustomers()
        {
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = customerService.GetAllCustomers();

            dgvCustomers.Columns["CustomerId"].Visible = false;
            dgvCustomers.Columns["DisplayInfo"].Visible = false;
            dgvCustomers.Columns["CustomerCode"].HeaderText = "Customer ID";

            if (dgvCustomers.Columns["Email"] != null)
                dgvCustomers.Columns["Email"].Visible = false;

            if (dgvCustomers.Columns["DriverLicense"] != null)
                dgvCustomers.Columns["DriverLicense"].Visible = false;

            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        // ADD CUSTOMER
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please fill in all customer fields.");
                return;
            }

            try
            {
                Customer customer = new Customer
                {
                    FullName = txtFullName.Text.Trim(),
                    PhoneNumber = txtContactNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                customerService.AddCustomer(customer);

                MessageBox.Show("Customer added successfully!");

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding customer: " + ex.Message);
            }
        }

        // SELECT CUSTOMER
        private void dgvCustomers_CellClick(
            object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var row = dgvCustomers.Rows[e.RowIndex];

            txtCustomerId.Text =
                row.Cells["CustomerId"].Value?.ToString();

            txtFullName.Text =
                row.Cells["FullName"].Value?.ToString();

            txtContactNumber.Text =
                row.Cells["PhoneNumber"].Value?.ToString();

            txtAddress.Text =
                row.Cells["Address"].Value?.ToString();
        }

        // UPDATE CUSTOMER
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerId.Text))
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            if (string.IsNullOrWhiteSpace(txtFullName.Text) ||
                string.IsNullOrWhiteSpace(txtContactNumber.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text))
            {
                MessageBox.Show("Please fill in all customer fields.");
                return;
            }

            try
            {
                Customer customer = new Customer
                {
                    CustomerId = Convert.ToInt32(txtCustomerId.Text),
                    FullName = txtFullName.Text.Trim(),
                    PhoneNumber = txtContactNumber.Text.Trim(),
                    Address = txtAddress.Text.Trim()
                };

                customerService.UpdateCustomer(customer);

                MessageBox.Show("Customer updated successfully!");

                LoadCustomers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating customer: " + ex.Message);
            }
        }

        // DELETE CUSTOMER
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerId.Text))
            {
                MessageBox.Show("Please select a customer first.");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning
            );

            if (result == DialogResult.Yes)
            {
                try
                {
                    int id = Convert.ToInt32(txtCustomerId.Text);

                    customerService.DeleteCustomer(id);

                    MessageBox.Show("Customer deleted successfully!");

                    LoadCustomers();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error deleting customer: " + ex.Message);
                }
            }
        }

        // SEARCH CUSTOMER
        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource =
                customerService.SearchCustomer(txtSearch.Text);

            HideUnnecessaryColumns();
        }

        // SORT CUSTOMER
        private void btnSort_Click(object sender, EventArgs e)
        {
            if (cmbSort.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a sorting option.");
                return;
            }

            if (cmbSort.SelectedItem.ToString() == "Full Name (A-Z)")
            {
                dgvCustomers.DataSource =
                    customerService.SortCustomersByName();
            }
            else
            {
                dgvCustomers.DataSource =
                    customerService.SortCustomersByNameDescending();
            }

            HideUnnecessaryColumns();
        }

        // HIDE EMAIL AND DRIVER LICENSE
        private void HideUnnecessaryColumns()
        {
            if (dgvCustomers.Columns["Email"] != null)
                dgvCustomers.Columns["Email"].Visible = false;

            if (dgvCustomers.Columns["DriverLicense"] != null)
                dgvCustomers.Columns["DriverLicense"].Visible = false;

            dgvCustomers.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;
        }

        // CLEAR BUTTON
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        // CLEAR FIELDS
        private void ClearFields()
        {
            txtCustomerId.Clear();
            txtFullName.Clear();
            txtContactNumber.Clear();
            txtAddress.Clear();

            dgvCustomers.ClearSelection();
        }
    }
}
