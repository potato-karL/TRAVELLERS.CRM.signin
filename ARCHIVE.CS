using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace signin
{
    public partial class ARCHIVE : Form
    {
        // ✅ Update this to your actual SQL Server if needed
        private string connectionString = "Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;TrustServerCertificate=True";

        public ARCHIVE()
        {
            InitializeComponent();
        }

        private void ARCHIVE_Load(object sender, EventArgs e)
        {
            LoadArchivedGuests();
            SetupRestoreButton();
        }

        // ✅ Add Restore button column dynamically
        private void SetupRestoreButton()
        {
            if (!dgvArchive.Columns.Contains("RestoreGuest"))
            {
                DataGridViewButtonColumn restoreBtn = new DataGridViewButtonColumn
                {
                    Name = "RestoreGuest",
                    HeaderText = "Action",
                    Text = "Restore",
                    UseColumnTextForButtonValue = true,
                    Width = 100
                };
                dgvArchive.Columns.Add(restoreBtn);
            }

            dgvArchive.CellClick += dgvArchive_CellClick;
        }

        // ✅ Load archived guest data
        private void LoadArchivedGuests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT Guest_ID, 
                               Guest_Name, 
                               Contact, 
                               ISNULL(Email, '') AS Email,
                               ISNULL(Username, '') AS Username,
                               CONVERT(VARCHAR(20), ArchivedDate, 120) AS ArchivedDate
                        FROM ArchivedGuests
                        ORDER BY ArchivedDate DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvArchive.DataSource = dt;

                        // ✅ Format column headers
                        FormatArchiveGrid(dt);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading archived guests: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ Grid formatting helper
        private void FormatArchiveGrid(DataTable dt)
        {
            if (dgvArchive.Columns["Guest_ID"] != null)
            {
                dgvArchive.Columns["Guest_ID"].HeaderText = "Guest ID";
                dgvArchive.Columns["Guest_ID"].Width = 80;
            }
            if (dgvArchive.Columns["Guest_Name"] != null)
            {
                dgvArchive.Columns["Guest_Name"].HeaderText = "Guest Name";
                dgvArchive.Columns["Guest_Name"].Width = 150;
            }
            if (dgvArchive.Columns["Contact"] != null)
            {
                dgvArchive.Columns["Contact"].HeaderText = "Contact";
                dgvArchive.Columns["Contact"].Width = 120;
            }
            if (dgvArchive.Columns["Email"] != null)
            {
                dgvArchive.Columns["Email"].HeaderText = "Email";
                dgvArchive.Columns["Email"].Width = 180;
            }
            if (dgvArchive.Columns["Username"] != null)
            {
                dgvArchive.Columns["Username"].HeaderText = "Username";
                dgvArchive.Columns["Username"].Width = 120;
            }
            if (dgvArchive.Columns["ArchivedDate"] != null)
            {
                dgvArchive.Columns["ArchivedDate"].HeaderText = "Archived Date";
                dgvArchive.Columns["ArchivedDate"].Width = 150;
            }

            if (lblPageInfo != null)
                lblPageInfo.Text = $"Total: {dt.Rows.Count} archived guests";
        }

        // ✅ Handle restore button clicks
        private void dgvArchive_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = dgvArchive.Columns[e.ColumnIndex].Name;

            if (columnName == "RestoreGuest")
            {
                try
                {
                    int guestId = Convert.ToInt32(dgvArchive.Rows[e.RowIndex].Cells["Guest_ID"].Value);
                    string guestName = dgvArchive.Rows[e.RowIndex].Cells["Guest_Name"].Value.ToString();

                    DialogResult result = MessageBox.Show(
                        $"Restore '{guestName}' back to active guests?",
                        "Confirm Restore",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        RestoreGuest(guestId, guestName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // ✅ Restore guest from ArchivedGuests to Guests (FIXED - NO IDENTITY INSERT)
        private void RestoreGuest(int guestId, string guestName)
        {
            SqlConnection conn = null;
            SqlTransaction transaction = null;

            try
            {
                conn = new SqlConnection(connectionString);
                conn.Open();
                transaction = conn.BeginTransaction();

                // Step 1: Get full guest data from ArchivedGuests
                string contact = "", email = "", username = "", password = "";

                string getQuery = @"
                    SELECT Contact, 
                           ISNULL(Email,'') AS Email, 
                           ISNULL(Username,'') AS Username, 
                           ISNULL(Password,'') AS Password
                    FROM ArchivedGuests 
                    WHERE Guest_ID = @GuestID";

                using (SqlCommand getCmd = new SqlCommand(getQuery, conn, transaction))
                {
                    getCmd.Parameters.AddWithValue("@GuestID", guestId);

                    using (SqlDataReader reader = getCmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            contact = reader["Contact"].ToString();
                            email = reader["Email"].ToString();
                            username = reader["Username"].ToString();
                            password = reader["Password"].ToString();
                        }
                        else
                        {
                            transaction.Rollback();
                            MessageBox.Show("Guest data not found in archive.",
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }
                }

                // Step 2: Check for duplicates by Name + Contact
                string checkDuplicateQuery = @"
                    SELECT COUNT(*) 
                    FROM Guests 
                    WHERE Guest_Name = @Name AND Contact = @Contact";

                using (SqlCommand checkCmd = new SqlCommand(checkDuplicateQuery, conn, transaction))
                {
                    checkCmd.Parameters.AddWithValue("@Name", guestName);
                    checkCmd.Parameters.AddWithValue("@Contact", contact);
                    int existing = (int)checkCmd.ExecuteScalar();

                    if (existing > 0)
                    {
                        transaction.Rollback();
                        MessageBox.Show($"A guest with the name '{guestName}' and contact '{contact}' already exists in active guests.",
                            "Duplicate Found", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Step 3: Insert back to Guests WITHOUT Guest_ID (let SQL auto-generate new ID)
                string restoreQuery = @"
                    INSERT INTO Guests (Guest_Name, Contact, Email, Username, Password)
                    VALUES (@Name, @Contact, @Email, @Username, @Password)";

                using (SqlCommand restoreCmd = new SqlCommand(restoreQuery, conn, transaction))
                {
                    restoreCmd.Parameters.AddWithValue("@Name", guestName);
                    restoreCmd.Parameters.AddWithValue("@Contact", string.IsNullOrWhiteSpace(contact) ? (object)DBNull.Value : contact);
                    restoreCmd.Parameters.AddWithValue("@Email", string.IsNullOrWhiteSpace(email) ? (object)DBNull.Value : email);
                    restoreCmd.Parameters.AddWithValue("@Username", string.IsNullOrWhiteSpace(username) ? (object)DBNull.Value : username);
                    restoreCmd.Parameters.AddWithValue("@Password", string.IsNullOrWhiteSpace(password) ? (object)DBNull.Value : password);
                    restoreCmd.ExecuteNonQuery();
                }

                // Step 4: Remove from ArchivedGuests
                string deleteQuery = "DELETE FROM ArchivedGuests WHERE Guest_ID = @GuestID";
                using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                {
                    deleteCmd.Parameters.AddWithValue("@GuestID", guestId);
                    deleteCmd.ExecuteNonQuery();
                }

                transaction.Commit();

                // Step 5: Show success message with details
                MessageBox.Show($"✅ '{guestName}' restored successfully!\n\n" +
                    $"📞 Contact: {(string.IsNullOrWhiteSpace(contact) ? "N/A" : contact)}\n" +
                    $"📧 Email: {(string.IsNullOrWhiteSpace(email) ? "N/A" : email)}\n" +
                    $"👤 Username: {(string.IsNullOrWhiteSpace(username) ? "N/A" : username)}\n\n" +
                    $"A new Guest ID has been assigned automatically.",
                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Step 6: Refresh the archive grid
                LoadArchivedGuests();

                // Step 7: Refresh GuestManagement form if open
                RefreshGuestManagementForm();
            }
            catch (SqlException sqlEx)
            {
                try { transaction?.Rollback(); } catch { }
                MessageBox.Show($"Database error: {sqlEx.Message}\n\nError Number: {sqlEx.Number}",
                    "SQL Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                try { transaction?.Rollback(); } catch { }
                MessageBox.Show($"Error restoring guest: {ex.Message}",
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                transaction?.Dispose();
                if (conn?.State == ConnectionState.Open)
                {
                    conn.Close();
                    conn.Dispose();
                }
            }
        }

        // ✅ Refresh GuestManagement form if it's open
        private void RefreshGuestManagementForm()
        {
            try
            {
                foreach (Form openForm in Application.OpenForms)
                {
                    if (openForm.Name == "GuestManagement" || openForm.GetType().Name == "GuestManagement")
                    {
                        // Try to call LoadGuestData method if it exists
                        var method = openForm.GetType().GetMethod("LoadGuestData");
                        if (method != null)
                        {
                            method.Invoke(openForm, null);
                        }
                        break;
                    }
                }
            }
            catch
            {
                // Silently fail if form not found or method doesn't exist
            }
        }

        // ✅ Search functionality
        private void SearchGuests()
        {
            string search = txtSearch?.Text?.Trim() ?? "";

            if (string.IsNullOrEmpty(search))
            {
                LoadArchivedGuests();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = @"
                        SELECT Guest_ID, 
                               Guest_Name, 
                               Contact, 
                               ISNULL(Email, '') AS Email,
                               ISNULL(Username, '') AS Username,
                               CONVERT(VARCHAR(20), ArchivedDate, 120) AS ArchivedDate
                        FROM ArchivedGuests
                        WHERE Guest_Name LIKE @Search 
                           OR Contact LIKE @Search
                           OR Email LIKE @Search
                           OR Username LIKE @Search
                        ORDER BY ArchivedDate DESC";

                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, conn))
                    {
                        adapter.SelectCommand.Parameters.AddWithValue("@Search", "%" + search + "%");
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dgvArchive.DataSource = dt;

                        if (lblPageInfo != null)
                            lblPageInfo.Text = $"Found: {dt.Rows.Count} guests";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Search error: {ex.Message}");
            }
        }

        // ✅ Button events
        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchGuests();
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            SearchGuests();
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch?.Clear();
            LoadArchivedGuests();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgvArchive.SelectedRows.Count > 0)
            {
                try
                {
                    int guestId = Convert.ToInt32(dgvArchive.SelectedRows[0].Cells["Guest_ID"].Value);
                    string guestName = dgvArchive.SelectedRows[0].Cells["Guest_Name"].Value.ToString();

                    DialogResult result = MessageBox.Show(
                        $"Restore '{guestName}' back to active guests?",
                        "Confirm Restore",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        RestoreGuest(guestId, guestName);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Please select a guest to restore.",
                    "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}