using signin;
using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace signin
{
    public partial class GuestManagement : Form
    {
        private readonly DbConnection db;
        private DataTable originalData;
        private int visibleRowCount = 0;
        private int checkInCount = 0;
        private int selectedGuestId = 0;

        public GuestManagement()
        {
            InitializeComponent();
            db = new DbConnection();
            ApplyModernStyling();
            WireUpEvents();
            ApplyLargerFonts();
        }

        private void GuestManagement_Load(object sender, EventArgs e)
        {
            LoadGuestData();
        }

        #region UI Styling Helpers

        private void ApplyModernStyling()
        {
            if (panelSearchContainer != null) ApplyRoundedCorners(panelSearchContainer, 10);

            SafeAddButtonShadow(btnAdd);
            SafeAddButtonShadow(btnEdit);
            SafeAddButtonShadow(btnSearch);
            SafeAddButtonShadow(btnClearSearch);
            SafeAddButtonShadow(btnExport);

            SafeAddModernHover(btnAdd, Color.FromArgb(25, 135, 84), Color.FromArgb(20, 108, 67));
            SafeAddModernHover(btnEdit, Color.FromArgb(255, 193, 7), Color.FromArgb(204, 154, 6));
            SafeAddModernHover(btnSearch, Color.FromArgb(13, 110, 253), Color.FromArgb(11, 94, 215));
            SafeAddModernHover(btnClearSearch, Color.FromArgb(108, 117, 125), Color.FromArgb(86, 94, 100));
            SafeAddModernHover(btnExport, Color.FromArgb(108, 117, 125), Color.FromArgb(86, 94, 100));
        }

        private void SafeAddButtonShadow(Button btn)
        {
            if (btn == null) return;
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = GetRoundedRectangle(btn.ClientRectangle, 6))
                {
                    btn.Region = new Region(path);
                }
            };
        }

        private void SafeAddModernHover(Button btn, Color normal, Color hover)
        {
            if (btn == null) return;
            btn.BackColor = normal;
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.MouseEnter += (s, e) => { btn.BackColor = hover; };
            btn.MouseLeave += (s, e) => { btn.BackColor = normal; };
        }

        private void ApplyRoundedCorners(Control control, int radius)
        {
            if (control == null) return;
            control.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = GetRoundedRectangle(control.ClientRectangle, radius))
                {
                    control.Region = new Region(path);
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

        #endregion

        #region Data Loading & Counts

        private void LoadGuestData()
        {
            try
            {
                dataGridView1.Columns.Clear();
                dataGridView1.AutoGenerateColumns = true;

                originalData = db.GetGuestsWithCheckInCount();
                dataGridView1.DataSource = originalData;

                if (dataGridView1.Columns.Contains("Guest_ID"))
                {
                    dataGridView1.Columns["Guest_ID"].HeaderText = "ID";
                    dataGridView1.Columns["Guest_ID"].Width = 90;
                }
                if (dataGridView1.Columns.Contains("Guest_Name"))
                {
                    dataGridView1.Columns["Guest_Name"].HeaderText = "Guest Name";
                    dataGridView1.Columns["Guest_Name"].MinimumWidth = 220;
                }
                if (dataGridView1.Columns.Contains("Contact"))
                {
                    dataGridView1.Columns["Contact"].HeaderText = "Contact";
                    dataGridView1.Columns["Contact"].Width = 200;
                }

                if (dataGridView1.Columns.Contains("Total Records"))
                    FormatTotalRecordsColumn(dataGridView1.Columns["Total Records"]);
                else if (dataGridView1.Columns.Contains("TotalRecords"))
                    FormatTotalRecordsColumn(dataGridView1.Columns["TotalRecords"]);

                if (dataGridView1.Columns.Contains("BookingStatus"))
                {
                    dataGridView1.Columns["BookingStatus"].HeaderText = "Status";
                    dataGridView1.Columns["BookingStatus"].Width = 200;
                }

                dataGridView1.ClearSelection();
                UpdateRecordCount();
                UpdateCheckInCount();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading guest data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatTotalRecordsColumn(DataGridViewColumn col)
        {
            if (col == null) return;
            col.Width = 140;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            col.DefaultCellStyle.ForeColor = Color.FromArgb(13, 110, 253);
            col.DefaultCellStyle.BackColor = Color.FromArgb(232, 244, 255);
        }

        private void UpdateRecordCount()
        {
            // Count actual visible rows in the grid
            visibleRowCount = dataGridView1.Rows.Cast<DataGridViewRow>()
                .Count(row => !row.IsNewRow);

            int totalCount = originalData?.Rows.Count ?? 0;
            if (labelRecordCount != null)
                labelRecordCount.Text = $"Showing {visibleRowCount} of {totalCount} records";
        }

        private void UpdateCheckInCount()
        {
            checkInCount = 0;
            if (originalData != null &&
                (originalData.Columns.Contains("CheckInDate") || originalData.Columns.Contains("BookingStatus")))
            {
                if (originalData.Columns.Contains("CheckInDate"))
                {
                    foreach (DataRow row in originalData.Rows)
                    {
                        if (row["CheckInDate"] != DBNull.Value &&
                            !string.IsNullOrWhiteSpace(row["CheckInDate"].ToString()))
                        {
                            checkInCount++;
                        }
                    }
                }
                else
                {
                    foreach (DataRow row in originalData.Rows)
                    {
                        string status = row["BookingStatus"]?.ToString()?.ToLower() ?? "";
                        if (status == "confirmed" || status == "booked")
                            checkInCount++;
                    }
                }
            }

            if (labelCheckInCount != null)
                labelCheckInCount.Text = $"✓ {checkInCount} guest{(checkInCount != 1 ? "s" : "")} checked in";
        }

        #endregion

        #region Search / Filtering

        private void textBoxSearch_TextChanged(object sender, EventArgs e)
        {
            FilterGuestData();
        }

        private void buttonSearch_Click(object sender, EventArgs e)
        {
            FilterGuestData();
        }

        private void btnClearSearch_Click(object sender, EventArgs e)
        {
            if (textBoxSearch != null)
            {
                textBoxSearch.Clear();
                FilterGuestData();
                textBoxSearch.Focus();
            }
        }

        private void FilterGuestData()
        {
            if (dataGridView1 == null || originalData == null)
                return;

            try
            {
                string query = (textBoxSearch?.Text ?? "").Trim();

                if (string.IsNullOrWhiteSpace(query))
                {
                    // Show all records
                    dataGridView1.DataSource = originalData;
                }
                else
                {
                    // Build filter expression for all columns
                    var filterParts = new System.Collections.Generic.List<string>();

                    foreach (DataColumn col in originalData.Columns)
                    {
                        if (col.DataType == typeof(string))
                        {
                            // Escape single quotes in search query
                            string escapedQuery = query.Replace("'", "''");
                            filterParts.Add($"Convert([{col.ColumnName}], 'System.String') LIKE '%{escapedQuery}%'");
                        }
                        else if (col.DataType == typeof(int) || col.DataType == typeof(long) ||
                                 col.DataType == typeof(decimal) || col.DataType == typeof(double))
                        {
                            // For numeric columns, try exact match
                            if (double.TryParse(query, out _))
                            {
                                filterParts.Add($"Convert([{col.ColumnName}], 'System.String') LIKE '%{query}%'");
                            }
                        }
                    }

                    string filter = string.Join(" OR ", filterParts);

                    DataView dv = new DataView(originalData);
                    dv.RowFilter = filter;
                    dataGridView1.DataSource = dv;
                }

                UpdateRecordCount();
                dataGridView1.ClearSelection();
            }
            catch (Exception ex)
            {
                // Fallback: show all data if filter fails
                dataGridView1.DataSource = originalData;
                UpdateRecordCount();
            }
        }

        #endregion

        #region DataGrid UI (painting/formatting/selection)

        private void dataGridView1_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                e.Paint(e.CellBounds, DataGridViewPaintParts.All & ~DataGridViewPaintParts.Border);
                using (Pen pen = new Pen(Color.FromArgb(233, 236, 239), 1))
                {
                    e.Graphics.DrawLine(pen, e.CellBounds.Left, e.CellBounds.Bottom - 1,
                        e.CellBounds.Right, e.CellBounds.Bottom - 1);
                }
                e.Handled = true;
            }
        }

        private void dataGridView1_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dataGridView1.Columns.Count == 0) return;

            string colName = dataGridView1.Columns[e.ColumnIndex].Name;
            if (colName == "BookingStatus")
            {
                if (e.Value != null)
                {
                    string status = e.Value.ToString().ToLower();
                    e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    e.CellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

                    switch (status)
                    {
                        case "confirmed":
                            e.CellStyle.BackColor = Color.FromArgb(212, 237, 218);
                            e.CellStyle.ForeColor = Color.FromArgb(21, 87, 36);
                            e.CellStyle.SelectionBackColor = Color.FromArgb(198, 233, 206);
                            e.CellStyle.SelectionForeColor = Color.FromArgb(21, 87, 36);
                            e.Value = "✓ Confirmed";
                            break;
                        case "pending":
                            e.CellStyle.BackColor = Color.FromArgb(255, 243, 205);
                            e.CellStyle.ForeColor = Color.FromArgb(133, 100, 4);
                            e.CellStyle.SelectionBackColor = Color.FromArgb(255, 238, 186);
                            e.CellStyle.SelectionForeColor = Color.FromArgb(133, 100, 4);
                            e.Value = "⏳ Pending";
                            break;
                        case "cancelled":
                            e.CellStyle.BackColor = Color.FromArgb(248, 215, 218);
                            e.CellStyle.ForeColor = Color.FromArgb(114, 28, 36);
                            e.CellStyle.SelectionBackColor = Color.FromArgb(245, 198, 203);
                            e.CellStyle.SelectionForeColor = Color.FromArgb(114, 28, 36);
                            e.Value = "✕ Cancelled";
                            break;
                        case "booked":
                            e.CellStyle.BackColor = Color.FromArgb(207, 226, 255);
                            e.CellStyle.ForeColor = Color.FromArgb(13, 60, 128);
                            e.CellStyle.SelectionBackColor = Color.FromArgb(191, 219, 255);
                            e.CellStyle.SelectionForeColor = Color.FromArgb(13, 60, 128);
                            e.Value = "✓ Booked";
                            break;
                    }
                }
            }

            if (e.RowIndex >= 0 && e.RowIndex % 2 == 1)
            {
                if (colName != "BookingStatus")
                {
                    e.CellStyle.BackColor = Color.FromArgb(252, 252, 253);
                }
            }
        }

        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            bool hasSelection = dataGridView1.SelectedRows.Count > 0;
            if (btnEdit != null) btnEdit.Enabled = hasSelection;

            if (!hasSelection)
            {
                selectedGuestId = 0;
                if (btnEdit != null) btnEdit.BackColor = Color.FromArgb(200, 200, 200);
                return;
            }

            DataGridViewRow selectedRow = dataGridView1.SelectedRows[0];
            if (!TryGetCellIntValue(selectedRow, "Guest_ID", out selectedGuestId))
            {
                selectedGuestId = 0;
            }

            if (btnEdit != null) btnEdit.BackColor = Color.FromArgb(255, 193, 7);
        }

        #endregion

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                dataGridView1.Rows[e.RowIndex].Selected = true;

                var row = dataGridView1.Rows[e.RowIndex];
                if (!TryGetCellIntValue(row, "Guest_ID", out selectedGuestId))
                {
                    selectedGuestId = 0;
                }
            }
        }

        #region CRUD: Add / Edit / Delete

        private void buttonAdd_Click(object sender, EventArgs e)
        {
            using (GuestForm addForm = new GuestForm("Add Guest"))
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        db.InsertGuest(addForm.GuestName, addForm.GuestContact);
                        LoadGuestData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error adding guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private string GetCellValueSafe(DataGridViewRow row, string partialColumnName)
        {
            if (row == null || dataGridView1 == null) return "";
            var col = dataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .FirstOrDefault(c => c.Name.ToLower().Contains(partialColumnName.ToLower()));
            return col != null ? row.Cells[col.Index].Value?.ToString() ?? "" : "";
        }

        private void buttonEdit_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a guest to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            int guestId = 0;
            var idCol = dataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .FirstOrDefault(c => c.Name.ToLower().Contains("id"));
            if (idCol != null)
                int.TryParse(row.Cells[idCol.Index].Value?.ToString(), out guestId);

            if (guestId == 0)
            {
                MessageBox.Show("Unable to determine selected guest's ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string currentName = GetCellValueSafe(row, "name");
            string currentContact = GetCellValueSafe(row, "contact");

            using (GuestForm editForm = new GuestForm("Edit Guest", currentName, currentContact))
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        db.UpdateGuest(guestId, editForm.GuestName, editForm.GuestContact);
                        LoadGuestData();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error updating guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void buttonDelete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a guest to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DataGridViewRow row = dataGridView1.SelectedRows[0];

            int guestId = 0;
            var idCol = dataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .FirstOrDefault(c => c.Name.ToLower().Contains("id"));
            if (idCol != null)
                int.TryParse(row.Cells[idCol.Index].Value?.ToString(), out guestId);

            if (guestId == 0)
            {
                MessageBox.Show("Unable to determine selected guest's ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string name = GetCellValueSafe(row, "name");
            string contact = GetCellValueSafe(row, "contact");

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete this guest?\n\nName: {name}\nContact: {contact}\n\nThis action cannot be undone!",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    db.DeleteGuest(guestId);
                    LoadGuestData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        #endregion

        #region Export

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "CSV File (*.csv)|*.csv|Excel File (*.xlsx)|*.xlsx",
                    FileName = $"GuestList_{DateTime.Now:yyyyMMdd_HHmmss}",
                    Title = "Export Guest Data"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    if (saveDialog.FilterIndex == 1)
                    {
                        ExportToCSV(saveDialog.FileName);
                        MessageBox.Show($"Guest data exported successfully to:\n{saveDialog.FileName}", "Export Complete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Excel export requires additional libraries (e.g., EPPlus or ClosedXML).\n\nPlease use CSV export for now.",
                            "Feature Not Available", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ExportToCSV(string filePath)
        {
            using (var writer = new System.IO.StreamWriter(filePath))
            {
                var visibleCols = dataGridView1.Columns.Cast<DataGridViewColumn>()
                    .Where(col => col.Visible && col.Name != "TotalRecords" && col.Name != "Total Records")
                    .ToList();

                var headers = visibleCols.Select(col => $"\"{col.HeaderText}\"");
                writer.WriteLine(string.Join(",", headers));

                foreach (DataGridViewRow row in dataGridView1.Rows)
                {
                    if (row.IsNewRow || !row.Visible) continue;

                    var cells = visibleCols.Select(col =>
                    {
                        var val = row.Cells[col.Index].Value?.ToString() ?? "";
                        val = val.Replace("\"", "\"\"");
                        return $"\"{val}\"";
                    });

                    writer.WriteLine(string.Join(",", cells));
                }
            }
        }

        #endregion

        #region Utilities

        private bool TryGetCellIntValue(DataGridViewRow row, string columnName, out int value)
        {
            value = 0;
            if (row == null || !dataGridView1.Columns.Contains(columnName)) return false;
            var cellVal = row.Cells[columnName].Value;
            if (cellVal == null) return false;
            return int.TryParse(cellVal.ToString(), out value);
        }

        private void WireUpEvents()
        {
            try
            {
                this.Load += GuestManagement_Load;
                dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
                dataGridView1.CellFormatting += dataGridView1_CellFormatting;
                dataGridView1.CellContentClick += dataGridView1_CellContentClick;
                textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error wiring up events: {ex.Message}");
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || e.ColumnIndex < 0)
                    return;

                dataGridView1.ClearSelection();
                dataGridView1.Rows[e.RowIndex].Selected = true;

                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                selectedGuestId = GetGuestIdFromRow(row);

                bool valid = selectedGuestId > 0;
                if (btnEdit != null) btnEdit.Enabled = valid;


                if (valid)
                {
                    btnEdit.BackColor = Color.FromArgb(255, 193, 7);

                }
                else
                {
                    btnEdit.BackColor = Color.FromArgb(200, 200, 200);

                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error selecting guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private int GetGuestIdFromRow(DataGridViewRow row)
        {
            if (row == null) return 0;

            var idColumn = dataGridView1.Columns
                .Cast<DataGridViewColumn>()
                .FirstOrDefault(c => c.Name.ToLower().Contains("id") ||
                                     c.HeaderText.ToLower().Contains("id"));

            if (idColumn != null)
            {
                object val = row.Cells[idColumn.Index].Value;
                if (val != null && int.TryParse(val.ToString(), out int id))
                    return id;
            }

            if (row.Tag != null && int.TryParse(row.Tag.ToString(), out int tagId))
                return tagId;

            return 0;
        }

        #endregion

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dataGridView1.SelectedRows.Count == 0)
                {
                    MessageBox.Show("Please select a guest to archive.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // ✅ Find Guest_ID
                object idValue = null;
                foreach (DataGridViewColumn col in dataGridView1.Columns)
                {
                    if (col.Name.Equals("Guest_ID", StringComparison.OrdinalIgnoreCase) ||
                        col.Name.Equals("ID", StringComparison.OrdinalIgnoreCase))
                    {
                        idValue = dataGridView1.SelectedRows[0].Cells[col.Name].Value;
                        break;
                    }
                }

                if (idValue == null)
                {
                    MessageBox.Show("Could not find Guest ID.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int guestId = Convert.ToInt32(idValue);
                string guestName = GetCellValueSafe(dataGridView1.SelectedRows[0], "name");

                // Confirm
                DialogResult result = MessageBox.Show(
                    $"Archive '{guestName}'?\n\nTheir bookings will remain in the system (Guest_ID set to NULL).",
                    "Confirm Archive",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result != DialogResult.Yes)
                    return;

                // Use a single connection and transaction with using blocks
                string connStr = "Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;TrustServerCertificate=True";

                using (SqlConnection conn = new SqlConnection(connStr))
                {
                    conn.Open();
                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            // Step 1: Ensure guest exists and read data
                            string getGuestQuery = @"
                                SELECT Guest_ID, Guest_Name, Contact, 
                                       ISNULL(Email, '') as Email, 
                                       ISNULL(Username, '') as Username, 
                                       ISNULL(Password, '') as Password
                                FROM Guests
                                WHERE Guest_ID = @GuestID";

                            int gId = 0;
                            string gName = "", gContact = "", gEmail = "", gUsername = "", gPassword = "";

                            using (SqlCommand getCmd = new SqlCommand(getGuestQuery, conn, transaction))
                            {
                                getCmd.Parameters.AddWithValue("@GuestID", guestId);
                                using (SqlDataReader reader = getCmd.ExecuteReader())
                                {
                                    if (!reader.Read())
                                    {
                                        reader.Close();
                                        transaction.Rollback();
                                        MessageBox.Show("Guest not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                                        return;
                                    }

                                    gId = reader.GetInt32(0);
                                    gName = reader.IsDBNull(1) ? "" : reader.GetString(1);
                                    gContact = reader.IsDBNull(2) ? "" : reader.GetString(2);
                                    gEmail = reader.IsDBNull(3) ? "" : reader.GetString(3);
                                    gUsername = reader.IsDBNull(4) ? "" : reader.GetString(4);
                                    gPassword = reader.IsDBNull(5) ? "" : reader.GetString(5);
                                }
                            }

                            // Step 2: Check duplicate in ArchivedGuests by Guest_ID
                            string checkQuery = "SELECT COUNT(*) FROM ArchivedGuests WHERE Guest_ID = @GuestID";
                            using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn, transaction))
                            {
                                checkCmd.Parameters.AddWithValue("@GuestID", gId);
                                int existing = Convert.ToInt32(checkCmd.ExecuteScalar());
                                if (existing > 0)
                                {
                                    transaction.Rollback();
                                    MessageBox.Show("This guest is already archived.", "Already Archived", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    return;
                                }
                            }

                            // Step 3: Insert into ArchivedGuests (include ArchivedDate)
                            string archiveQuery = @"
                                INSERT INTO ArchivedGuests (Guest_ID, Guest_Name, Contact, Email, Username, Password, ArchivedDate)
                                VALUES (@GuestID, @Name, @Contact, @Email, @Username, @Password, GETDATE())";

                            using (SqlCommand archiveCmd = new SqlCommand(archiveQuery, conn, transaction))
                            {
                                archiveCmd.Parameters.AddWithValue("@GuestID", gId);
                                archiveCmd.Parameters.AddWithValue("@Name", string.IsNullOrEmpty(gName) ? (object)DBNull.Value : gName);
                                archiveCmd.Parameters.AddWithValue("@Contact", string.IsNullOrEmpty(gContact) ? (object)DBNull.Value : gContact);
                                archiveCmd.Parameters.AddWithValue("@Email", string.IsNullOrEmpty(gEmail) ? (object)DBNull.Value : gEmail);
                                archiveCmd.Parameters.AddWithValue("@Username", string.IsNullOrEmpty(gUsername) ? (object)DBNull.Value : gUsername);
                                archiveCmd.Parameters.AddWithValue("@Password", string.IsNullOrEmpty(gPassword) ? (object)DBNull.Value : gPassword);
                                archiveCmd.ExecuteNonQuery();
                            }

                            // Step 4: Update Bookings to dissociate (set Guest_ID = NULL)
                            string updateBookingsQuery = @"
                                UPDATE Bookings 
                                SET Guest_ID = NULL 
                                WHERE Guest_ID = @GuestID";

                            using (SqlCommand updateBookingCmd = new SqlCommand(updateBookingsQuery, conn, transaction))
                            {
                                updateBookingCmd.Parameters.AddWithValue("@GuestID", gId);
                                updateBookingCmd.ExecuteNonQuery();
                            }

                            // Step 5: Delete guest from Guests
                            string deleteQuery = "DELETE FROM Guests WHERE Guest_ID = @GuestID";
                            using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                            {
                                deleteCmd.Parameters.AddWithValue("@GuestID", gId);
                                deleteCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();

                            MessageBox.Show($"'{gName}' archived successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // Refresh current grid
                            LoadGuestData();

                            // If ARCHIVE form is open, call its LoadArchivedGuests to refresh it.
                            var archiveForm = Application.OpenForms.Cast<Form>().FirstOrDefault(f => f.GetType().Name.Equals("ARCHIVE", StringComparison.OrdinalIgnoreCase));
                            if (archiveForm != null)
                            {
                                // Try invoking LoadArchivedGuests via reflection (works even if it's private)
                                var method = archiveForm.GetType().GetMethod("LoadArchivedGuests", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
                                method?.Invoke(archiveForm, null);
                            }
                        }
                        catch (Exception ex)
                        {
                            try { transaction.Rollback(); } catch { }
                            MessageBox.Show($"Error archiving guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (SqlException sqlEx)
            {
                MessageBox.Show($"Database error: {sqlEx.Message}\n\nError Code: {sqlEx.Number}",
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ApplyLargerFonts()
        {
            // DataGridView fonts
            if (dataGridView1 != null)
            {
                dataGridView1.DefaultCellStyle.Font = new Font("Segoe UI", 11F);
                dataGridView1.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
                dataGridView1.RowTemplate.Height = 50;
                dataGridView1.ColumnHeadersHeight = 60;
                dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;

            }

            // Button fonts
            if (btnAdd != null) btnAdd.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            if (btnEdit != null) btnEdit.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            if (btnSearch != null) btnSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            if (btnClearSearch != null) btnClearSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            if (btnExport != null) btnExport.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            if (button1 != null) button1.Font = new Font("Segoe UI", 11F, FontStyle.Bold); // Archive button

            // TextBox fonts
            if (textBoxSearch != null) textBoxSearch.Font = new Font("Segoe UI", 11F);

            // Label fonts
            if (labelRecordCount != null) labelRecordCount.Font = new Font("Segoe UI", 10F);
            if (labelCheckInCount != null) labelCheckInCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        }


    }

}
