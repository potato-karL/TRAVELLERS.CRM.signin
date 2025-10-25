using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace signin
{
    public partial class BOOKINGTRANSACTION : Form
    {
        private DataTable originalData;
        private DataTable filteredData;
        private string selectedConfirmationNo = "";

        // Pagination variables
        private int currentPage = 1;
        private int recordsPerPage = 10;
        private int totalPages = 0;

        public BOOKINGTRANSACTION()
        {
            InitializeComponent();
            SetupDataGridView();
            LoadCheck_In();
            ApplyModernStyling();
            UpdatePaginationControls();
        }

        private void ApplyModernStyling()
        {
            // Add hover effects to buttons
            AddModernHover(btn_newbooking_booktransact, Color.FromArgb(34, 197, 94), Color.FromArgb(22, 163, 74));
            AddModernHover(btn_Filter, Color.FromArgb(59, 130, 246), Color.FromArgb(37, 99, 235));
            AddModernHover(btn_Search, Color.FromArgb(99, 102, 241), Color.FromArgb(79, 70, 229));
            AddModernHover(btn_PrevPage, Color.FromArgb(107, 114, 128), Color.FromArgb(75, 85, 99));
            AddModernHover(btn_NextPage, Color.FromArgb(107, 114, 128), Color.FromArgb(75, 85, 99));

            // Round button corners
            RoundButton(btn_newbooking_booktransact, 8);
            RoundButton(btn_Filter, 6);
            RoundButton(btn_Search, 6);
            RoundButton(btn_PrevPage, 6);
            RoundButton(btn_NextPage, 6);
        }

        private void RoundButton(Button btn, int radius)
        {
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = GetRoundedRectangle(btn.ClientRectangle, radius))
                {
                    btn.Region = new Region(path);
                }
            };
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void AddModernHover(Button btn, Color normal, Color hover)
        {
            btn.MouseEnter += (s, e) => { btn.BackColor = hover; };
            btn.MouseLeave += (s, e) => { btn.BackColor = normal; };
        }

        private void SetupDataGridView()
        {
            dgvBookings.Columns.Clear();
            dgvBookings.AutoGenerateColumns = false;
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.ReadOnly = true;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ConfirmationNo",
                HeaderText = "Confirmation",
                DataPropertyName = "ConfirmationNo",
                Width = 150
            });

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Guest_Name",
                HeaderText = "Guest",
                DataPropertyName = "Guest_Name",
                Width = 140
            });

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "RoomNumber",
                HeaderText = "Room",
                DataPropertyName = "RoomNumber",
                Width = 80
            });

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Source",
                HeaderText = "Source",
                DataPropertyName = "Source",
                Width = 100
            });


            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "ContactNo",
                HeaderText = "Contact",
                DataPropertyName = "ContactNo",
                Width = 130
            });

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CheckInDate",
                HeaderText = "Check-In",
                DataPropertyName = "CheckInDate",
                Width = 110
            });

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CheckInTime",
                HeaderText = "Time",
                DataPropertyName = "CheckInTime",
                Width = 100
            });

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "HourlyRate",
                HeaderText = "Hourly Rate",
                DataPropertyName = "HourlyRate",
                Width = 110
            });

            dgvBookings.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Status",
                DataPropertyName = "Status",
                Width = 120
            });

            // Add Action Buttons
            DataGridViewButtonColumn editCol = new DataGridViewButtonColumn
            {
                Name = "Edit",
                HeaderText = "Edit",
                Text = "✏️ Edit",
                UseColumnTextForButtonValue = true,
                Width = 80
            };
            dgvBookings.Columns.Add(editCol);

            DataGridViewButtonColumn archiveCol = new DataGridViewButtonColumn
            {
                Name = "Archive",
                HeaderText = "Archive",
                Text = "📦 Archive",
                UseColumnTextForButtonValue = true,
                Width = 90
            };
            dgvBookings.Columns.Add(archiveCol);

            dgvBookings.CellClick += dgvBookings_CellClick;
            dgvBookings.SelectionChanged += dgvBookings_SelectionChanged;

            // Add Source column (to identify if record came from Bookings or Check_In)
            if (!dgvBookings.Columns.Contains("Source"))
            {
                DataGridViewTextBoxColumn sourceColumn = new DataGridViewTextBoxColumn();
                sourceColumn.Name = "Source";
                sourceColumn.HeaderText = "Source";
                sourceColumn.DataPropertyName = "Source"; // This binds to your DataTable column
                sourceColumn.Width = 100;
                dgvBookings.Columns.Add(sourceColumn);
            }

            // Add Archive button column if it doesn't exist
            if (!dgvBookings.Columns.Contains("Archive"))
            {
                DataGridViewButtonColumn archiveButton = new DataGridViewButtonColumn();
                archiveButton.Name = "Archive";
                archiveButton.HeaderText = "Archive";
                archiveButton.Text = "📦 Archive";
                archiveButton.UseColumnTextForButtonValue = true;
                archiveButton.Width = 90;
                archiveButton.FlatStyle = FlatStyle.Flat;
                archiveButton.DefaultCellStyle.BackColor = Color.FromArgb(255, 193, 7); // Yellow
                archiveButton.DefaultCellStyle.ForeColor = Color.Black;
                dgvBookings.Columns.Add(archiveButton);
            }
        }



        private void LoadCheck_In()
        {
            try
            {
                DbConnection db = new DbConnection();
                originalData = db.GetAllBookingsAndCheckIns();
                filteredData = originalData.Copy();
                currentPage = 1;
                DisplayPage();
                UpdatePaginationControls();
                dgvBookings.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}",
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayPage()
        {
            if (filteredData == null || filteredData.Rows.Count == 0)
            {
                dgvBookings.DataSource = null;
                this.Text = "BOOKING TRANSACTIONS – 0 records";
                return;
            }

            // Calculate total pages
            totalPages = (int)Math.Ceiling((double)filteredData.Rows.Count / recordsPerPage);

            // Ensure current page is valid
            if (currentPage > totalPages) currentPage = totalPages;
            if (currentPage < 1) currentPage = 1;

            // Get records for current page
            int startIndex = (currentPage - 1) * recordsPerPage;
            int endIndex = Math.Min(startIndex + recordsPerPage, filteredData.Rows.Count);

            DataTable pageData = filteredData.Clone();
            for (int i = startIndex; i < endIndex; i++)
            {
                pageData.ImportRow(filteredData.Rows[i]);
            }

            dgvBookings.DataSource = pageData;

            // Update status text
            int showing = pageData.Rows.Count;
            this.Text = $"BOOKING TRANSACTIONS – Showing {startIndex + 1}-{endIndex} of {filteredData.Rows.Count} records (Page {currentPage} of {totalPages})";
        }

        private void UpdatePaginationControls()
        {
            if (filteredData == null || filteredData.Rows.Count == 0)
            {
                btn_PrevPage.Enabled = false;
                btn_NextPage.Enabled = false;
                lbl_PageInfo.Text = "Page 0 of 0";
                return;
            }

            totalPages = (int)Math.Ceiling((double)filteredData.Rows.Count / recordsPerPage);

            btn_PrevPage.Enabled = currentPage > 1;
            btn_NextPage.Enabled = currentPage < totalPages;
            lbl_PageInfo.Text = $"Page {currentPage} of {totalPages}";
        }

        public void RefreshBookings()
        {
            LoadCheck_In();
        }

        private void btn_Search_Click(object sender, EventArgs e)
        {
            string searchTerm = txt_Search.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchTerm))
            {
                // Reset to show all records
                filteredData = originalData.Copy();
                currentPage = 1;
                DisplayPage();
                UpdatePaginationControls();
                return;
            }

            try
            {
                if (originalData == null || originalData.Rows.Count == 0)
                {
                    MessageBox.Show("No data available to search.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Create filtered table
                DataTable searchResults = originalData.Clone();

                foreach (DataRow row in originalData.Rows)
                {
                    bool matchFound = false;

                    // Search in multiple columns
                    if (row["ConfirmationNo"] != DBNull.Value &&
                        row["ConfirmationNo"].ToString().ToLower().Contains(searchTerm))
                        matchFound = true;

                    if (row["Guest_Name"] != DBNull.Value &&
                        row["Guest_Name"].ToString().ToLower().Contains(searchTerm))
                        matchFound = true;

                    if (row["RoomNumber"] != DBNull.Value &&
                        row["RoomNumber"].ToString().ToLower().Contains(searchTerm))
                        matchFound = true;

                    if (row["ContactNo"] != DBNull.Value &&
                        row["ContactNo"].ToString().ToLower().Contains(searchTerm))
                        matchFound = true;

                    if (row["Status"] != DBNull.Value &&
                        row["Status"].ToString().ToLower().Contains(searchTerm))
                        matchFound = true;

                    if (matchFound)
                    {
                        searchResults.ImportRow(row);
                    }
                }

                filteredData = searchResults;
                currentPage = 1;
                DisplayPage();
                UpdatePaginationControls();

                if (searchResults.Rows.Count == 0)
                {
                    MessageBox.Show($"No records found matching '{txt_Search.Text}'",
                                    "Search Results", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_Search_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                btn_Search_Click(sender, e);
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        private void btn_PrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                DisplayPage();
                UpdatePaginationControls();
                dgvBookings.ClearSelection();
            }
        }

        private void btn_NextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                DisplayPage();
                UpdatePaginationControls();
                dgvBookings.ClearSelection();
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            try
            {
                DateTime start = dtpFrom.Value.Date;
                DateTime end = dtpTo.Value.Date.AddHours(23).AddMinutes(59).AddSeconds(59);

                if (end < start)
                {
                    MessageBox.Show("End date must be after start date.",
                                    "Invalid Range", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (originalData == null || originalData.Columns.Count == 0)
                {
                    MessageBox.Show("No data available to filter.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Create filtered table
                DataTable filteredTable = originalData.Clone();
                foreach (DataRow row in originalData.Rows)
                {
                    if (row["CheckInDate"] != DBNull.Value)
                    {
                        DateTime checkInDate = Convert.ToDateTime(row["CheckInDate"]);
                        if (checkInDate.Date >= start && checkInDate.Date <= end.Date)
                        {
                            filteredTable.ImportRow(row);
                        }
                    }
                }

                filteredData = filteredTable;
                currentPage = 1;
                DisplayPage();
                UpdatePaginationControls();
                dgvBookings.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error filtering: {ex.Message}",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_newbooking_booktransact_Click(object sender, EventArgs e)
        {
            NEWBOOKING newBookingForm = new NEWBOOKING(null, this);
            newBookingForm.ShowDialog();
        }

        private void dgvBookings_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvBookings.SelectedRows.Count > 0)
            {
                DataGridViewRow row = dgvBookings.SelectedRows[0];
                selectedConfirmationNo = row.Cells["ConfirmationNo"].Value?.ToString() ?? "";
            }
            else
            {
                selectedConfirmationNo = "";
            }
        }

        private void dgvBookings_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvBookings.Rows[e.RowIndex];
            string confirmationNo = row.Cells["ConfirmationNo"].Value?.ToString() ?? "";
            string columnName = dgvBookings.Columns[e.ColumnIndex].Name;

            if (columnName == "Edit")
            {
                EditBooking(confirmationNo, row);
            }
            else if (columnName == "Archive") // ✅ Matches the actual button column name
            {
                string guestName = row.Cells["Guest_Name"].Value?.ToString() ?? "";
                string roomNumber = row.Cells["RoomNumber"].Value?.ToString() ?? "";

                if (string.IsNullOrEmpty(confirmationNo))
                {
                    MessageBox.Show("Invalid booking selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                DialogResult result = MessageBox.Show(
                    $"Are you sure you want to archive this booking?\n\nGuest: {guestName}\nRoom: {roomNumber}",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    try
                    {
                        DbConnection db = new DbConnection();
                        bool success = db.ArchiveBooking(confirmationNo);

                        if (success)
                        {
                            // ✅ Update room back to Available
                            db.UpdateRoomStatus(roomNumber, "Available");

                            MessageBox.Show("Booking archived successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // ✅ Refresh DataGridView
                            LoadCheck_In();

                            // ✅ Open BKARCHIVE form after archiving
                            BKARCHIVE archiveForm = new BKARCHIVE();
                            archiveForm.ShowDialog();
                        }
                        else
                        {
                            MessageBox.Show("Failed to archive booking.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error archiving booking: " + ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void EditBooking(string confirmationNo, DataGridViewRow row)
        {
            if (string.IsNullOrEmpty(confirmationNo))
            {
                MessageBox.Show("Invalid booking selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string guestName = row.Cells["Guest_Name"].Value?.ToString() ?? "";
            string contact = row.Cells["ContactNo"].Value?.ToString() ?? "";
            string roomNumber = row.Cells["RoomNumber"].Value?.ToString() ?? "";
            string status = row.Cells["Status"].Value?.ToString() ?? "";
            string checkInDate = row.Cells["CheckInDate"].Value?.ToString() ?? "";

            EditBookingForm editForm = new EditBookingForm(
                confirmationNo,
                roomNumber,
                guestName,
                contact,
                checkInDate,
                status
            );

            if (editForm.ShowDialog() == DialogResult.OK)
            {
                RefreshBookings();
            }
        }


        private void DeleteBooking(string confirmationNo, DataGridViewRow row)
        {
            if (string.IsNullOrEmpty(confirmationNo))
            {
                MessageBox.Show("Invalid booking selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string guestName = row.Cells["Guest_Name"].Value?.ToString() ?? "";
            string roomNumber = row.Cells["RoomNumber"].Value?.ToString() ?? "";

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to archive this booking?\n\n" +
                $"Confirmation: {confirmationNo}\n" +
                $"Guest: {guestName}\n" +
                $"Room: {roomNumber}\n\n" +
                $"This booking will be marked as 'Archived' instead of being deleted.",
                "Confirm Archive",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                try
                {
                    DbConnection db = new DbConnection();
                    bool success = db.ArchiveBooking(confirmationNo); // 🟢 use archive instead of delete

                    if (success)
                    {
                        db.MarkRoomAsAvailableInDB(roomNumber); // make room available again
                        MessageBox.Show("Booking archived successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        RefreshBookings(); // refresh DataGridView
                    }
                    else
                    {
                        MessageBox.Show("Failed to archive booking.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error archiving booking: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }


        private void dgvBookings_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (sender == null || e == null) return;
            if (e.RowIndex < 0) return;
            if (dgvBookings == null || dgvBookings.Rows.Count == 0) return;
            if (e.RowIndex >= dgvBookings.Rows.Count) return;

            try
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);
                using (Pen pen = new Pen(Color.FromArgb(233, 236, 239), 1))
                {
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                        e.CellBounds.Right, e.CellBounds.Bottom - 1);
                }
                e.Handled = true;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"CellPainting Error: {ex.Message}");
            }
        }

        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvBookings == null || dgvBookings.Rows.Count == 0) return;
            if (e.RowIndex >= dgvBookings.Rows.Count) return;

            try
            {
                DataGridViewRow row = dgvBookings.Rows[e.RowIndex];
                string confirmationNo = row.Cells["ConfirmationNo"].Value?.ToString() ?? "";
                string columnName = dgvBookings.Columns[e.ColumnIndex].Name;

                if (columnName == "Edit")
                {
                    EditBooking(confirmationNo, row);
                }
                else if (columnName == "Delete")
                {
                    DeleteBooking(confirmationNo, row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error handling cell click: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvBookings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvBookings.Columns[e.ColumnIndex].Name == "Status")
            {
                if (e.Value != null)
                {
                    string status = e.Value.ToString().ToLower();
                    e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    if (status.Contains("check") && status.Contains("out"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(209, 250, 229);
                        e.CellStyle.ForeColor = Color.FromArgb(6, 95, 70);
                        e.CellStyle.SelectionBackColor = Color.FromArgb(167, 243, 208);
                        e.CellStyle.SelectionForeColor = Color.FromArgb(6, 95, 70);
                    }
                    else if (status.Contains("check") && status.Contains("in"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(254, 249, 195);
                        e.CellStyle.ForeColor = Color.FromArgb(113, 63, 18);
                        e.CellStyle.SelectionBackColor = Color.FromArgb(254, 240, 138);
                        e.CellStyle.SelectionForeColor = Color.FromArgb(113, 63, 18);
                    }
                    else if (status.Contains("pending"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
                        e.CellStyle.ForeColor = Color.FromArgb(30, 58, 138);
                        e.CellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
                        e.CellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
                    }
                    else if (status.Contains("cancel"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(254, 226, 226);
                        e.CellStyle.ForeColor = Color.FromArgb(127, 29, 29);
                        e.CellStyle.SelectionBackColor = Color.FromArgb(254, 202, 202);
                        e.CellStyle.SelectionForeColor = Color.FromArgb(127, 29, 29);
                    }
                    else if (status.Contains("book"))
                    {
                        e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
                        e.CellStyle.ForeColor = Color.FromArgb(30, 58, 138);
                        e.CellStyle.SelectionBackColor = Color.FromArgb(191, 219, 254);
                        e.CellStyle.SelectionForeColor = Color.FromArgb(30, 58, 138);
                    }
                }
            }

            if (dgvBookings.Columns[e.ColumnIndex].Name == "Edit")
            {
                e.CellStyle.BackColor = Color.FromArgb(255, 193, 7);
                e.CellStyle.ForeColor = Color.Black;
                e.CellStyle.SelectionBackColor = Color.FromArgb(204, 154, 6);
            }
            else if (dgvBookings.Columns[e.ColumnIndex].Name == "Delete")
            {
                e.CellStyle.BackColor = Color.FromArgb(220, 53, 69);
                e.CellStyle.ForeColor = Color.White;
                e.CellStyle.SelectionBackColor = Color.FromArgb(187, 45, 59);
            }

            // Alternate row color
            if (e.RowIndex >= 0 && e.RowIndex % 2 == 1)
            {
                if (dgvBookings.Columns[e.ColumnIndex].Name != "Status" &&
                    dgvBookings.Columns[e.ColumnIndex].Name != "Edit" &&
                    dgvBookings.Columns[e.ColumnIndex].Name != "Delete")
                {
                    e.CellStyle.BackColor = Color.FromArgb(252, 252, 253);
                }
            }

            // ✅ NEW: Format Source column
            if (dgvBookings.Columns[e.ColumnIndex].Name == "Source" && e.Value != null)
            {
                string source = e.Value.ToString();
                e.CellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
                e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                if (source.Equals("Bookings", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.BackColor = Color.FromArgb(219, 234, 254);
                    e.CellStyle.ForeColor = Color.FromArgb(37, 99, 235);
                }
                else if (source.Equals("Check_In", StringComparison.OrdinalIgnoreCase))
                {
                    e.CellStyle.BackColor = Color.FromArgb(220, 252, 231);
                    e.CellStyle.ForeColor = Color.FromArgb(22, 101, 52);
                }
            }
        }

        

        private void panelFilter_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}