using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Models;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class CustomerControl : UserControl
    {
        private CustomerService customerService = new CustomerService();

        // Pagination state
        private List<Customer> _currentCustomers = new List<Customer>();
        private int _currentPage = 1;
        private const int PageSize = 10;

        // Pagination UI controls
        private Panel pnlPagination;
        private Button btnPrevPage;
        private Button btnNextPage;
        private Label lblPageInfo;

        public CustomerControl()
        {
            InitializeComponent();
            ApplyModernDesign();
            InitializePaginationControls();

            Load += CustomerForm_Load;

            dgvCustomers.CellClick += dgvCustomers_CellClick;

            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;
            btnSort.Click += btnSort_Click;

            txtSearch.TextChanged += txtSearch_TextChanged;
        }

        // MODERN UI POLISH
        private void ApplyModernDesign()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);

            // Clean up "TAB: CUSTOMER MANAGEMENT" title if present
            foreach (Control c in this.Controls)
            {
                if (c is Label lbl && lbl.Text.StartsWith("TAB:", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Text = "Customer Management";
                    lbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
                    lbl.ForeColor = Color.FromArgb(15, 23, 42);
                }
                else if (c is Panel pnl)
                {
                    StyleCardPanel(pnl);
                }
            }

            // Style inputs
            StyleTextBox(txtCustomerId);
            StyleTextBox(txtFullName);
            StyleTextBox(txtContactNumber);
            StyleTextBox(txtAddress);
            StyleTextBox(txtSearch);

            // Fix truncated Sort dropdown ("Full N... (A-Z)")
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            if (cmbSort.Width < 165)
            {
                cmbSort.Width = 165;
            }
            if (btnSort.Left < cmbSort.Right + 8)
            {
                btnSort.Left = cmbSort.Right + 8;
            }

            // Uniform flat buttons
            StyleButton(btnAdd, Color.FromArgb(37, 99, 235), Color.White);         // Primary Blue
            StyleButton(btnUpdate, Color.FromArgb(15, 118, 110), Color.White);     // Teal
            StyleButton(btnDelete, Color.FromArgb(220, 38, 38), Color.White);      // Red
            StyleButton(btnClear, Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85)); // Soft Gray
            StyleButton(btnSort, Color.FromArgb(27, 38, 59), Color.White);         // Navy
        }

        private void StyleCardPanel(Panel pnl)
        {
            pnl.BackColor = Color.White;
            pnl.Paint += (s, e) =>
            {
                using (var pen = new Pen(Color.FromArgb(226, 232, 240), 1))
                {
                    e.Graphics.DrawRectangle(pen, 0, 0, pnl.Width - 1, pnl.Height - 1);
                }
            };
        }

        private void StyleTextBox(Control txt)
        {
            if (txt == null) return;
            txt.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
        }

        private void StyleButton(Button btn, Color backColor, Color foreColor)
        {
            if (btn == null) return;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = backColor;
            btn.ForeColor = foreColor;
            btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btn.Cursor = Cursors.Hand;
        }

        // CREATE PAGINATION BAR BELOW dgvCustomers
        private void InitializePaginationControls()
        {
            if (dgvCustomers.Height > 80)
            {
                dgvCustomers.Height -= 44;
            }

            pnlPagination = new Panel
            {
                Location = new Point(dgvCustomers.Left, dgvCustomers.Bottom + 8),
                Size = new Size(dgvCustomers.Width, 36),
                BackColor = Color.Transparent
            };

            btnPrevPage = new Button
            {
                Text = "◀ Previous",
                Size = new Size(105, 30),
                Location = new Point(0, 3)
            };
            StyleButton(btnPrevPage, Color.FromArgb(27, 38, 59), Color.White);
            btnPrevPage.Click += (s, e) =>
            {
                if (_currentPage > 1)
                {
                    _currentPage--;
                    BindPagedCustomers();
                }
            };

            btnNextPage = new Button
            {
                Text = "Next ▶",
                Size = new Size(105, 30),
                Location = new Point(pnlPagination.Width - 105, 3)
            };
            StyleButton(btnNextPage, Color.FromArgb(27, 38, 59), Color.White);
            btnNextPage.Click += (s, e) =>
            {
                int totalPages = GetTotalPages();
                if (_currentPage < totalPages)
                {
                    _currentPage++;
                    BindPagedCustomers();
                }
            };

            lblPageInfo = new Label
            {
                Text = "Page 1 of 1",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleCenter,
                Location = new Point(110, 3),
                Size = new Size(Math.Max(100, pnlPagination.Width - 220), 30),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(51, 65, 85)
            };

            pnlPagination.Controls.Add(btnPrevPage);
            pnlPagination.Controls.Add(lblPageInfo);
            pnlPagination.Controls.Add(btnNextPage);

            Control parent = dgvCustomers.Parent ?? this;
            parent.Controls.Add(pnlPagination);
            pnlPagination.BringToFront();
        }

        private int GetTotalPages()
        {
            if (_currentCustomers == null || _currentCustomers.Count == 0)
                return 1;

            return (int)Math.Ceiling((double)_currentCustomers.Count / PageSize);
        }

        // FORM LOAD
        private void CustomerForm_Load(object sender, EventArgs e)
        {
            cmbSort.Items.Clear();
            cmbSort.Items.Add("Full Name (A-Z)");
            cmbSort.Items.Add("Full Name (Z-A)");
            cmbSort.SelectedIndex = 0;

            txtCustomerId.ReadOnly = true;
            txtCustomerId.BackColor = Color.FromArgb(248, 250, 252);

            LoadCustomers();
            ClearFields();
        }

        // LOAD CUSTOMERS
        private void LoadCustomers()
        {
            _currentCustomers = customerService.GetAllCustomers().ToList();
            _currentPage = 1;
            BindPagedCustomers();
        }

        // BIND CURRENT PAGE TO DATAGRIDVIEW
        private void BindPagedCustomers()
        {
            int totalPages = GetTotalPages();
            if (_currentPage > totalPages)
                _currentPage = totalPages;
            if (_currentPage < 1)
                _currentPage = 1;

            var pageData = _currentCustomers
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = pageData;

            FormatCustomerGrid();
            UpdatePaginationUI(totalPages);
        }

        private void UpdatePaginationUI(int totalPages)
        {
            int totalCount = _currentCustomers?.Count ?? 0;
            lblPageInfo.Text = $"Page {_currentPage} of {totalPages}  ({totalCount} records)";

            btnPrevPage.Enabled = _currentPage > 1;
            btnNextPage.Enabled = _currentPage < totalPages;

            btnPrevPage.BackColor = btnPrevPage.Enabled
                ? Color.FromArgb(27, 38, 59)
                : Color.FromArgb(148, 163, 184);

            btnNextPage.BackColor = btnNextPage.Enabled
                ? Color.FromArgb(27, 38, 59)
                : Color.FromArgb(148, 163, 184);
        }

        private void FormatCustomerGrid()
        {
            if (dgvCustomers.Columns["CustomerId"] != null)
                dgvCustomers.Columns["CustomerId"].Visible = false;

            if (dgvCustomers.Columns["DisplayInfo"] != null)
                dgvCustomers.Columns["DisplayInfo"].Visible = false;

            if (dgvCustomers.Columns["Email"] != null)
                dgvCustomers.Columns["Email"].Visible = false;

            if (dgvCustomers.Columns["DriverLicense"] != null)
                dgvCustomers.Columns["DriverLicense"].Visible = false;

            if (dgvCustomers.Columns["CustomerCode"] != null)
                dgvCustomers.Columns["CustomerCode"].HeaderText = "Customer ID";

            if (dgvCustomers.Columns["FullName"] != null)
                dgvCustomers.Columns["FullName"].HeaderText = "Full Name";

            if (dgvCustomers.Columns["PhoneNumber"] != null)
                dgvCustomers.Columns["PhoneNumber"].HeaderText = "Phone Number";

            if (dgvCustomers.Columns["Address"] != null)
                dgvCustomers.Columns["Address"].HeaderText = "Address";

            dgvCustomers.ReadOnly = true;
            dgvCustomers.AllowUserToAddRows = false;
            dgvCustomers.AllowUserToDeleteRows = false;
            dgvCustomers.AllowUserToResizeRows = false;
            dgvCustomers.RowHeadersVisible = false;
            dgvCustomers.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCustomers.MultiSelect = false;
            dgvCustomers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvCustomers.BackgroundColor = Color.White;
            dgvCustomers.BorderStyle = BorderStyle.None;
            dgvCustomers.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvCustomers.GridColor = Color.FromArgb(230, 234, 240);

            dgvCustomers.DefaultCellStyle.BackColor = Color.White;
            dgvCustomers.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvCustomers.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 238, 255);
            dgvCustomers.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvCustomers.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvCustomers.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvCustomers.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgvCustomers.EnableHeadersVisualStyles = false;
            dgvCustomers.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvCustomers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvCustomers.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvCustomers.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomers.ColumnHeadersHeight = 36;

            dgvCustomers.RowTemplate.Height = 34;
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
            _currentCustomers = customerService.SearchCustomer(txtSearch.Text).ToList();
            _currentPage = 1;
            BindPagedCustomers();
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
                _currentCustomers = customerService.SortCustomersByName().ToList();
            }
            else
            {
                _currentCustomers = customerService.SortCustomersByNameDescending().ToList();
            }

            _currentPage = 1;
            BindPagedCustomers();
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