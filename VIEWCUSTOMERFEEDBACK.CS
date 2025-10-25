using System;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.IO;

namespace signin
{
    public partial class VIEWCUSTOMERFEEDBACK : Form
    {
        private DbConnection dbConnection;
        private DataTable feedbackTable;
        private DataTable filteredData;

        // Pagination variables
        private int currentPage = 1;
        private int recordsPerPage = 10;
        private int totalPages = 0;

        public VIEWCUSTOMERFEEDBACK()
        {
            InitializeComponent();
            dbConnection = new DbConnection();
            ApplyModernStyling();
        }

        private void ApplyModernStyling()
        {
            // Add hover effects to buttons
            AddModernHover(btnSearch, Color.FromArgb(99, 102, 241), Color.FromArgb(79, 70, 229));
            AddModernHover(btnRefresh, Color.FromArgb(34, 197, 94), Color.FromArgb(22, 163, 74));
            AddModernHover(btnExport, Color.FromArgb(59, 130, 246), Color.FromArgb(37, 99, 235));
            AddModernHover(btnDelete, Color.FromArgb(239, 68, 68), Color.FromArgb(220, 38, 38));
            AddModernHover(btnReply, Color.FromArgb(16, 185, 129), Color.FromArgb(5, 150, 105));
            AddModernHover(btn_PrevPage, Color.FromArgb(107, 114, 128), Color.FromArgb(75, 85, 99));
            AddModernHover(btn_NextPage, Color.FromArgb(107, 114, 128), Color.FromArgb(75, 85, 99));

            // Round button corners
            RoundButton(btnSearch, 6);
            RoundButton(btnRefresh, 6);
            RoundButton(btnExport, 6);
            RoundButton(btnDelete, 6);
            RoundButton(btnReply, 6);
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

        private void VIEWCUSTOMERFEEDBACK_Load(object sender, EventArgs e)
        {
            SetupDataGridView();
            LoadFeedbackData();
            ClearDetailPanel();
        }

        private void LoadFeedbackData()
        {
            try
            {
                feedbackTable = dbConnection.GetCustomerFeedback();

                if (feedbackTable == null || feedbackTable.Rows.Count == 0)
                {
                    lblTotalRecords.Text = "Total Feedback: 0";
                    dgvFeedback.DataSource = null;
                    filteredData = new DataTable();
                    UpdatePaginationControls();
                    return;
                }

                filteredData = feedbackTable.Copy();
                currentPage = 1;
                DisplayPage();
                UpdatePaginationControls();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading feedback data: {ex.Message}\n\nPlease check:\n1. Database connection\n2. GetCustomerFeedback() method\n3. Table exists",
                              "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DisplayPage()
        {
            if (filteredData == null || filteredData.Rows.Count == 0)
            {
                dgvFeedback.DataSource = null;
                lblTotalRecords.Text = "Total Feedback: 0";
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

            dgvFeedback.DataSource = pageData;
            dgvFeedback.Refresh();
            Application.DoEvents();

            SetupColumns();

            // Update status text
            lblTotalRecords.Text = $"Showing {startIndex + 1}-{endIndex} of {filteredData.Rows.Count} feedback (Page {currentPage} of {totalPages})";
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

        private void btn_PrevPage_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                DisplayPage();
                UpdatePaginationControls();
                ClearDetailPanel();
            }
        }

        private void btn_NextPage_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                DisplayPage();
                UpdatePaginationControls();
                ClearDetailPanel();
            }
        }

        private void SetupDataGridView()
        {
            dgvFeedback.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFeedback.MultiSelect = false;
            dgvFeedback.ReadOnly = true;
            dgvFeedback.AllowUserToAddRows = false;
            dgvFeedback.AllowUserToDeleteRows = false;
            dgvFeedback.RowHeadersVisible = false;
            dgvFeedback.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFeedback.SelectionChanged += DgvFeedback_SelectionChanged;
        }

        private void SetupColumns()
        {
            if (dgvFeedback.Columns.Count > 0)
            {
                // Hide ID columns
                if (dgvFeedback.Columns.Contains("Feedback_ID"))
                    dgvFeedback.Columns["Feedback_ID"].Visible = false;
                if (dgvFeedback.Columns.Contains("Guest_ID"))
                    dgvFeedback.Columns["Guest_ID"].Visible = false;

                // Hide Message and Date columns (will show in detail panel)
                if (dgvFeedback.Columns.Contains("Message"))
                    dgvFeedback.Columns["Message"].Visible = false;
                if (dgvFeedback.Columns.Contains("Date_Submitted"))
                    dgvFeedback.Columns["Date_Submitted"].Visible = false;

                // Configure visible columns
                if (dgvFeedback.Columns.Contains("Guest_Name"))
                {
                    dgvFeedback.Columns["Guest_Name"].HeaderText = "Guest Name";
                    dgvFeedback.Columns["Guest_Name"].Width = 150;
                }

                if (dgvFeedback.Columns.Contains("Email"))
                {
                    dgvFeedback.Columns["Email"].HeaderText = "Email Address";
                    dgvFeedback.Columns["Email"].Width = 200;
                }

                if (dgvFeedback.Columns.Contains("Subject"))
                {
                    dgvFeedback.Columns["Subject"].HeaderText = "Contact Number";
                    dgvFeedback.Columns["Subject"].Width = 130;
                }

                // Remove existing Rating column if it exists
                if (dgvFeedback.Columns.Contains("Rating"))
                {
                    dgvFeedback.Columns.Remove("Rating");
                }

                // Add Rating column
                DataGridViewTextBoxColumn ratingCol = new DataGridViewTextBoxColumn();
                ratingCol.Name = "Rating";
                ratingCol.HeaderText = "Rating";
                ratingCol.Width = 120;
                ratingCol.DefaultCellStyle.Font = new Font("Segoe UI", 12F);
                ratingCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
                ratingCol.DefaultCellStyle.ForeColor = Color.FromArgb(251, 191, 36);
                dgvFeedback.Columns.Add(ratingCol);

                // Populate rating column from Message field
                PopulateRatingColumn();
            }
        }

        private void PopulateRatingColumn()
        {
            foreach (DataGridViewRow row in dgvFeedback.Rows)
            {
                if (row.Cells["Message"].Value != null)
                {
                    string message = row.Cells["Message"].Value.ToString();
                    int rating = ExtractRatingFromMessage(message);
                    row.Cells["Rating"].Value = GetStarDisplay(rating);
                }
            }
        }

        private int ExtractRatingFromMessage(string message)
        {
            // Extract rating from "Rating: X Star(s)" format
            if (message.StartsWith("Rating: "))
            {
                string ratingPart = message.Split('\n')[0];
                string numberStr = ratingPart.Replace("Rating: ", "").Split(' ')[0];
                if (int.TryParse(numberStr, out int rating))
                {
                    return rating;
                }
            }
            return 0;
        }

        private string ExtractCommentFromMessage(string message)
        {
            // Extract comment from message
            if (message.Contains("Comment: "))
            {
                int commentIndex = message.IndexOf("Comment: ") + 9;
                return message.Substring(commentIndex);
            }
            return "No comment provided.";
        }

        private string GetStarDisplay(int rating)
        {
            if (rating == 0) return "No rating";

            StringBuilder stars = new StringBuilder();
            for (int i = 1; i <= 5; i++)
            {
                stars.Append(i <= rating ? "★" : "☆");
            }
            return stars.ToString();
        }

        private void DgvFeedback_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvFeedback.SelectedRows.Count > 0)
            {
                DisplayFeedbackDetails(dgvFeedback.SelectedRows[0]);
            }
        }

        private void DisplayFeedbackDetails(DataGridViewRow row)
        {
            string name = row.Cells["Guest_Name"].Value?.ToString() ?? "";
            string email = row.Cells["Email"].Value?.ToString() ?? "";
            string contact = row.Cells["Subject"].Value?.ToString() ?? "";
            string message = row.Cells["Message"].Value?.ToString() ?? "";
            string dateSubmitted = row.Cells["Date_Submitted"].Value?.ToString() ?? "";

            int rating = ExtractRatingFromMessage(message);
            string comment = ExtractCommentFromMessage(message);

            lblDetailName.Text = $"Name: {name}";
            lblDetailEmail.Text = $"Email: {email}";
            lblDetailContact.Text = $"Contact: {contact}";
            lblDetailRating.Text = $"Rating: {GetStarDisplay(rating)}";

            if (DateTime.TryParse(dateSubmitted, out DateTime dt))
            {
                lblDetailDate.Text = $"Date: {dt:MMMM dd, yyyy hh:mm tt}";
            }
            else
            {
                lblDetailDate.Text = $"Date: {dateSubmitted}";
            }

            txtDetailComment.Text = comment;

            panelDetails.Visible = true;
        }

        private void ClearDetailPanel()
        {
            lblDetailName.Text = "Name: -";
            lblDetailEmail.Text = "Email: -";
            lblDetailContact.Text = "Contact: -";
            lblDetailRating.Text = "Rating: -";
            lblDetailDate.Text = "Date: -";
            txtDetailComment.Text = "Select a feedback to view details.";
            panelDetails.Visible = false;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchText = txt_Search.Text.Trim().ToLower();

            if (string.IsNullOrEmpty(searchText))
            {
                filteredData = feedbackTable.Copy();
                currentPage = 1;
                DisplayPage();
                UpdatePaginationControls();
                return;
            }

            try
            {
                if (feedbackTable == null || feedbackTable.Rows.Count == 0)
                {
                    MessageBox.Show("No data available to search.", "Info",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                // Create filtered table
                DataTable searchResults = feedbackTable.Clone();

                foreach (DataRow row in feedbackTable.Rows)
                {
                    bool matchFound = false;

                    if (row["Guest_Name"] != DBNull.Value &&
                        row["Guest_Name"].ToString().ToLower().Contains(searchText))
                        matchFound = true;

                    if (row["Email"] != DBNull.Value &&
                        row["Email"].ToString().ToLower().Contains(searchText))
                        matchFound = true;

                    if (row["Subject"] != DBNull.Value &&
                        row["Subject"].ToString().ToLower().Contains(searchText))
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

        private void txtSearch_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                btnSearch_Click(sender, e);
                e.Handled = true;
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (feedbackTable == null || feedbackTable.Rows.Count == 0)
                {
                    MessageBox.Show("No feedback data to export.", "No Data",
                                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                SaveFileDialog sfd = new SaveFileDialog();
                sfd.Filter = "CSV files (*.csv)|*.csv";
                sfd.FileName = $"CustomerFeedback_{DateTime.Now:yyyyMMdd_HHmmss}.csv";

                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    StringBuilder sb = new StringBuilder();

                    // Headers
                    sb.AppendLine("Name,Email,Contact,Rating,Comment,Date Submitted");

                    // Data - use filteredData to export what's currently displayed
                    DataTable dataToExport = filteredData ?? feedbackTable;

                    foreach (DataRow row in dataToExport.Rows)
                    {
                        string name = row["Guest_Name"]?.ToString() ?? "";
                        string email = row["Email"]?.ToString() ?? "";
                        string contact = row["Subject"]?.ToString() ?? "";
                        string message = row["Message"]?.ToString() ?? "";
                        string date = row["Date_Submitted"]?.ToString() ?? "";

                        int rating = ExtractRatingFromMessage(message);
                        string comment = ExtractCommentFromMessage(message);

                        // Escape quotes in CSV
                        name = name.Replace("\"", "\"\"");
                        email = email.Replace("\"", "\"\"");
                        contact = contact.Replace("\"", "\"\"");
                        comment = comment.Replace("\"", "\"\"");

                        sb.AppendLine($"\"{name}\",\"{email}\",\"{contact}\",{rating},\"{comment}\",\"{date}\"");
                    }

                    File.WriteAllText(sfd.FileName, sb.ToString());
                    MessageBox.Show($"Feedback exported successfully!\n\nFile saved to:\n{sfd.FileName}",
                                    "Export Complete",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error exporting data: {ex.Message}", "Export Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvFeedback.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a feedback to delete.", "No Selection",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string guestName = dgvFeedback.SelectedRows[0].Cells["Guest_Name"].Value?.ToString() ?? "Unknown";

            DialogResult result = MessageBox.Show(
                $"Are you sure you want to delete feedback from '{guestName}'?\n\n" +
                "This action cannot be undone.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                try
                {
                    int feedbackId = Convert.ToInt32(dgvFeedback.SelectedRows[0].Cells["Feedback_ID"].Value);

                    // Implement delete in DbConnection class
                    bool success = dbConnection.DeleteFeedback(feedbackId);

                    if (success)
                    {
                        MessageBox.Show("Feedback deleted successfully!", "Success",
                                      MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadFeedbackData();
                        ClearDetailPanel();
                    }
                    else
                    {
                        MessageBox.Show("Failed to delete feedback.", "Error",
                                      MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error deleting feedback: {ex.Message}", "Error",
                                  MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnReply_Click(object sender, EventArgs e)
        {
            if (dgvFeedback.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a feedback to reply to.", "No Selection",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string email = dgvFeedback.SelectedRows[0].Cells["Email"].Value?.ToString() ?? "";
            string name = dgvFeedback.SelectedRows[0].Cells["Guest_Name"].Value?.ToString() ?? "";

            if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("No email address found for this feedback.", "No Email",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string subject = $"Re: Your Feedback - Thank You {name}";
                string mailto = $"mailto:{email}?subject={Uri.EscapeDataString(subject)}";
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = mailto,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening email client: {ex.Message}\n\nEmail: {email}",
                              "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txt_Search.Clear();
            LoadFeedbackData();
            ClearDetailPanel();
        }

        private void VIEWCUSTOMERFEEDBACK_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Optional: Handle form closing
        }

        private void dgvFeedback_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Optional: handle cell clicks if needed
        }
    }
}