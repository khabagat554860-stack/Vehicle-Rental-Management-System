using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using VehicleRentalSystemFinal.Models;
using VehicleRentalSystemFinal.Services;

namespace VehicleRentalSystemFinal
{
    public partial class VehicleControl : UserControl
    {
        private VehicleService vehicleService = new VehicleService();

        // Pagination state
        private List<Vehicle> _currentVehicles = new List<Vehicle>();
        private int _currentPage = 1;
        private const int PageSize = 10;

        // Pagination UI controls
        private Panel pnlPagination;
        private Button btnPrevPage;
        private Button btnNextPage;
        private Label lblPageInfo;

        public VehicleControl()
        {
            InitializeComponent();
            ApplyModernDesign();
            InitializePaginationControls();

            this.Load += VehicleControl_Load;
            dgvVehicles.CellClick += dgvVehicles_CellClick;

            btnAdd.Click -= btnAdd_Click;
            btnAdd.Click += btnAdd_Click;

            btnUpdate.Click -= btnUpdate_Click;
            btnUpdate.Click += btnUpdate_Click;

            btnDelete.Click -= btnDelete_Click;
            btnDelete.Click += btnDelete_Click;

            btnClear.Click -= btnClear_Click;
            btnClear.Click += btnClear_Click;

            btnSearch.Click -= btnSearch_Click;
            btnSearch.Click += btnSearch_Click;

            btnSortDsa.Click -= btnSortDsa_Click;
            btnSortDsa.Click += btnSortDsa_Click;

            btnResetSearch.Click -= btnResetSearch_Click;
            btnResetSearch.Click += btnResetSearch_Click;
        }

        // MODERN UI POLISH
        private void ApplyModernDesign()
        {
            this.BackColor = Color.FromArgb(244, 246, 249);

            foreach (Control c in this.Controls)
            {
                if (c is Label lbl && lbl.Text.StartsWith("TAB:", StringComparison.OrdinalIgnoreCase))
                {
                    lbl.Text = "Vehicle Management";
                    lbl.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
                    lbl.ForeColor = Color.FromArgb(15, 23, 42);
                }
            }

            // Ensure labels stay in front and aren't covered by any panel
            BringLabelsToFront(this);

            // Style inputs
            StyleInput(txtVehicleId);
            StyleInput(txtModel);
            StyleInput(txtPlateNo);
            StyleInput(txtRate);
            StyleInput(txtSearch);

            // Prevent Sort dropdown text from truncating
            cmbSort.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSort.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            if (cmbSort.Width < 150)
            {
                cmbSort.Width = 150;
            }
            if (btnSortDsa.Left < cmbSort.Right + 8)
            {
                btnSortDsa.Left = cmbSort.Right + 8;
            }

            // Uniform flat buttons
            StyleButton(btnAdd, Color.FromArgb(37, 99, 235), Color.White);
            StyleButton(btnUpdate, Color.FromArgb(15, 118, 110), Color.White);
            StyleButton(btnDelete, Color.FromArgb(220, 38, 38), Color.White);
            StyleButton(btnClear, Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85));
            StyleButton(btnSearch, Color.FromArgb(37, 99, 235), Color.White);
            StyleButton(btnSortDsa, Color.FromArgb(27, 38, 59), Color.White);
            StyleButton(btnResetSearch, Color.FromArgb(226, 232, 240), Color.FromArgb(51, 65, 85));
        }

        private void BringLabelsToFront(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is Label)
                {
                    c.BringToFront();
                }
                if (c.HasChildren)
                {
                    BringLabelsToFront(c);
                }
            }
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

        private void StyleInput(Control ctrl)
        {
            if (ctrl == null) return;
            ctrl.Font = new Font("Segoe UI", 10F, FontStyle.Regular);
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

        // CREATE PAGINATION BAR BELOW dgvVehicles
        private void InitializePaginationControls()
        {
            if (dgvVehicles.Height > 80)
            {
                dgvVehicles.Height -= 44;
            }

            pnlPagination = new Panel
            {
                Location = new Point(dgvVehicles.Left, dgvVehicles.Bottom + 8),
                Size = new Size(dgvVehicles.Width, 36),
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
                    BindPagedVehicles();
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
                    BindPagedVehicles();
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

            Control parent = dgvVehicles.Parent ?? this;
            parent.Controls.Add(pnlPagination);
            pnlPagination.BringToFront();
        }

        private int GetTotalPages()
        {
            if (_currentVehicles == null || _currentVehicles.Count == 0)
                return 1;

            return (int)Math.Ceiling((double)_currentVehicles.Count / PageSize);
        }

        private void LoadVehicles()
        {
            _currentVehicles = vehicleService.GetAllVehicles().ToList();
            _currentPage = 1;
            BindPagedVehicles();
        }

        private void BindPagedVehicles()
        {
            int totalPages = GetTotalPages();
            if (_currentPage > totalPages)
                _currentPage = totalPages;
            if (_currentPage < 1)
                _currentPage = 1;

            var pageData = _currentVehicles
                .Skip((_currentPage - 1) * PageSize)
                .Take(PageSize)
                .ToList();

            dgvVehicles.DataSource = null;
            dgvVehicles.AutoGenerateColumns = true;
            dgvVehicles.DataSource = pageData;

            FormatVehicleGrid();
            UpdatePaginationUI(totalPages);
        }

        private void UpdatePaginationUI(int totalPages)
        {
            int totalCount = _currentVehicles?.Count ?? 0;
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

        private void FormatVehicleGrid()
        {
            if (dgvVehicles.Columns["VehicleId"] != null)
                dgvVehicles.Columns["VehicleId"].Visible = false;

            if (dgvVehicles.Columns["DisplayInfo"] != null)
                dgvVehicles.Columns["DisplayInfo"].Visible = false;

            if (dgvVehicles.Columns["Model"] != null)
                dgvVehicles.Columns["Model"].Visible = false;

            if (dgvVehicles.Columns["VehicleCode"] != null)
                dgvVehicles.Columns["VehicleCode"].HeaderText = "Vehicle ID";

            if (dgvVehicles.Columns["PlateNumber"] != null)
                dgvVehicles.Columns["PlateNumber"].HeaderText = "Plate Number";

            if (dgvVehicles.Columns["DailyRate"] != null)
            {
                dgvVehicles.Columns["DailyRate"].HeaderText = "Daily Rate";
                dgvVehicles.Columns["DailyRate"].DefaultCellStyle.Format = "₱#,##0.00";
            }

            dgvVehicles.ReadOnly = true;
            dgvVehicles.AllowUserToAddRows = false;
            dgvVehicles.AllowUserToDeleteRows = false;
            dgvVehicles.AllowUserToResizeRows = false;
            dgvVehicles.RowHeadersVisible = false;
            dgvVehicles.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvVehicles.MultiSelect = false;
            dgvVehicles.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvVehicles.BackgroundColor = Color.White;
            dgvVehicles.BorderStyle = BorderStyle.None;
            dgvVehicles.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvVehicles.GridColor = Color.FromArgb(230, 234, 240);

            dgvVehicles.DefaultCellStyle.BackColor = Color.White;
            dgvVehicles.DefaultCellStyle.ForeColor = Color.FromArgb(30, 41, 59);
            dgvVehicles.DefaultCellStyle.SelectionBackColor = Color.FromArgb(224, 238, 255);
            dgvVehicles.DefaultCellStyle.SelectionForeColor = Color.FromArgb(15, 23, 42);
            dgvVehicles.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgvVehicles.DefaultCellStyle.Padding = new Padding(6, 0, 6, 0);

            dgvVehicles.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);

            dgvVehicles.EnableHeadersVisualStyles = false;
            dgvVehicles.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvVehicles.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvVehicles.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(51, 65, 85);
            dgvVehicles.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvVehicles.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 0, 6, 0);
            dgvVehicles.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvVehicles.ColumnHeadersHeight = 36;

            dgvVehicles.RowTemplate.Height = 34;

            dgvVehicles.CellFormatting -= DgvVehicles_CellFormatting;
            dgvVehicles.CellFormatting += DgvVehicles_CellFormatting;
        }

        private void DgvVehicles_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvVehicles.Columns[e.ColumnIndex].Name == "Status" && e.Value != null)
            {
                string status = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);

                if (status.Equals("Available", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.ForeColor = Color.FromArgb(22, 163, 74);
                }
                else
                {
                    e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);
                }
            }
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
            txtVehicleId.ReadOnly = true;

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
                _currentVehicles = vehicleService.SearchVehicle(txtSearch.Text.Trim()).ToList();
                _currentPage = 1;
                BindPagedVehicles();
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

                string sortOption = cmbSort.SelectedItem.ToString();

                if (sortOption == "Brand (A-Z)")
                {
                    _currentVehicles = vehicleService.QuickSortVehiclesByName().ToList();
                }
                else
                {
                    _currentVehicles = vehicleService.GetAllVehicles()
                        .OrderByDescending(v => v.Brand)
                        .ToList();
                }

                _currentPage = 1;
                BindPagedVehicles();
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