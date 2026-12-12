using System;
using System.Collections.Generic;
using System.Drawing;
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

        // Pagination state
        private List<object> _currentRentals = new List<object>();
        private int _currentPage = 1;
        private const int PageSize = 10;

        // Pagination UI controls
        private Panel pnlPagination;
        private Button btnPrevPage;
        private Button btnNextPage;
        private Label lblPageInfo;

        public RentalControl3()
        {
            InitializeComponent();
            ApplyModernDesign();
            InitializePaginationControls();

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

        // MODERN UI POLISH
        private void ApplyModernDesign()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);

            foreach (Control c in this.Controls)
            {
                if (c is Label lbl && lbl.Text.StartsWith("TAB:", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Text = "Rental Management";
                    lbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
                    lbl.ForeColor = Color.FromArgb(15, 23, 42);
                }
                else if (c is Panel pnl)
                {
                    StyleCardPanel(pnl);
                }
            }

            if (cmbVehicle is ComboBox cmbV)
            {
                cmbV.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbV.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            }

            if (cmbCustomer is ComboBox cmbC)
            {
                cmbC.DropDownStyle = ComboBoxStyle.DropDownList;
                cmbC.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            }

            StyleButton(btnConfirmRental, Color.FromArgb(37, 99, 235), Color.White);
            StyleButton(btnReturnVehicle, Color.FromArgb(15, 118, 110), Color.White);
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

        private void StyleButton(Control ctrl, Color backColor, Color foreColor)
        {
            if (ctrl == null) return;

            if (ctrl is Button btn)
            {
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.BackColor = backColor;
                btn.ForeColor = foreColor;
                btn.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
            }
        }

        // CREATE PAGINATION BAR BELOW dgvRentals
        private void InitializePaginationControls()
        {
            if (dgvRentals.Height > 80)
            {
                dgvRentals.Height -= 44;
            }

            pnlPagination = new Panel
            {
                Location = new Point(dgvRentals.Left, dgvRentals.Bottom + 8),
                Size = new Size(dgvRentals.Width, 36),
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
                    BindPagedRentals();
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
                    BindPagedRentals();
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

            Control parent = dgvRentals.Parent ?? this;
            parent.Controls.Add(pnlPagination);
            pnlPagination.BringToFront();
        }

        private int GetTotalPages()
        {
            if (_currentRentals == null || _currentRentals.Count == 0)
                return 1;

            return (int)Math.Ceiling((double)_currentRentals.Count / PageSize);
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
            _currentRentals = rentalService.GetRentalRecords().Cast<object>().ToList();
            _currentPage = 1;
            BindPagedRentals();
        }

        private void BindPagedRentals()
        {
            int totalPages = GetTotalPages();
            if (_currentPage > totalPages)
                _currentPage = totalPages;
            if (_currentPage < 1)
                _currentPage = 1;

            var pageData = _currentRentals
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            dgvRentals.DataSource = null;
            dgvRentals.DataSource = pageData;

            FormatRentalGrid();
            UpdatePaginationUI(totalPages);
        }

        private void UpdatePaginationUI(int totalPages)
        {
            int totalCount = _currentRentals?.Count ?? 0;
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

        private void FormatRentalGrid()
        {
            // HIDE ID COLUMNS
            if (dgvRentals.Columns["RentalId"] != null)
                dgvRentals.Columns["RentalId"].Visible = false;

            if (dgvRentals.Columns["VehicleId"] != null)
                dgvRentals.Columns["VehicleId"].Visible = false;

            if (dgvRentals.Columns["CustomerId"] != null)
                dgvRentals.Columns["CustomerId"].Visible = false;

            // COLUMN HEADERS
            if (dgvRentals.Columns["TotalAmount"] != null)
            {
                dgvRentals.Columns["TotalAmount"].HeaderText = "Total Amount";
                dgvRentals.Columns["TotalAmount"].DefaultCellStyle.Format = "₱#,##0.00";
            }

            if (dgvRentals.Columns["RentalCode"] != null)
                dgvRentals.Columns["RentalCode"].HeaderText = "Rental Code";

            if (dgvRentals.Columns["RentalDate"] != null)
                dgvRentals.Columns["RentalDate"].HeaderText = "Rental Date";

            if (dgvRentals.Columns["ReturnDate"] != null)
                dgvRentals.Columns["ReturnDate"].HeaderText = "Return Date";

            // DATAGRIDVIEW SETTINGS
            dgvRentals.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvRentals.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvRentals.MultiSelect = false;
            dgvRentals.ReadOnly = true;
            dgvRentals.AllowUserToAddRows = false;
            dgvRentals.AllowUserToDeleteRows = false;
            dgvRentals.AllowUserToResizeRows = false;
            dgvRentals.RowHeadersVisible = false;

            dgvRentals.BackgroundColor = Color.White;
            dgvRentals.BorderStyle = BorderStyle.None;
            dgvRentals.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvRentals.GridColor = Color.FromArgb(230, 234, 240);

            dgvRentals.DefaultCellStyle.BackColor = Color.White;
            dgvRentals.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvRentals.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 238, 255);
            dgvRentals.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvRentals.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvRentals.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvRentals.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgvRentals.EnableHeadersVisualStyles = false;
            dgvRentals.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvRentals.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvRentals.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvRentals.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvRentals.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvRentals.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvRentals.ColumnHeadersHeight = 36;

            dgvRentals.RowTemplate.Height = 34;

            dgvRentals.CellFormatting -= DgvRentals_CellFormatting;
            dgvRentals.CellFormatting += DgvRentals_CellFormatting;
        }

        private void DgvRentals_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvRentals.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

                if (status.Equals("Returned", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74);
                }
                else if (status.Equals("Active", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);
                }
            }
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