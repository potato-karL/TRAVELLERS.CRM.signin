using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace signin
{
    public partial class BKARCHIVE : Form
    {
        private string connectionString;
        private int currentPage = 1;
        private int pageSize = 10;
        private int totalRecords = 0;
        private int totalPages = 0;

        public BKARCHIVE()
        {
            InitializeComponent();
            connectionString = "Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;TrustServerCertificate=True";
            // ✅ DON'T keep a persistent connection - create new ones when needed
        }

        private void BKARCHIVE_Load(object sender, EventArgs e)
        {
            CountTotalRecords();
            LoadArchivedGuests();
        }

        private void CountTotalRecords()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM ArchivedGuests", conn);
                    totalRecords = Convert.ToInt32(cmd.ExecuteScalar());
                    totalPages = (int)Math.Ceiling((double)totalRecords / pageSize);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error counting records: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadArchivedGuests()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    int offset = (currentPage - 1) * pageSize;
                    string query = @"
                        SELECT Guest_ID, Guest_Name, Contact 
                        FROM ArchivedGuests 
                        ORDER BY Guest_ID 
                        OFFSET @offset ROWS 
                        FETCH NEXT @pageSize ROWS ONLY";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@offset", offset);
                    cmd.Parameters.AddWithValue("@pageSize", pageSize);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvArchive.DataSource = dt;

                    UpdatePaginationLabel();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading archive: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void UpdatePaginationLabel()
        {
            lblPageInfo.Text = $"Page {currentPage} of {Math.Max(totalPages, 1)}";
            btnPrev.Enabled = currentPage > 1;
            btnNext.Enabled = currentPage < totalPages;
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentPage > 1)
            {
                currentPage--;
                LoadArchivedGuests();
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentPage < totalPages)
            {
                currentPage++;
                LoadArchivedGuests();
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string search = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(search))
            {
                currentPage = 1;
                CountTotalRecords();
                LoadArchivedGuests();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT Guest_ID, Guest_Name, Contact 
                        FROM ArchivedGuests 
                        WHERE Guest_Name LIKE @search OR Contact LIKE @search";

                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@search", "%" + search + "%");

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dgvArchive.DataSource = dt;

                    lblPageInfo.Text = $"Search results: {dt.Rows.Count}";
                    btnPrev.Enabled = false;
                    btnNext.Enabled = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching archive: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            currentPage = 1;
            CountTotalRecords();
            LoadArchivedGuests();
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (dgvArchive.SelectedRows.Count == 0)
            {
                MessageBox.Show("Select a record to restore.", "Notice", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int id = Convert.ToInt32(dgvArchive.SelectedRows[0].Cells["Guest_ID"].Value);
            string guestName = dgvArchive.SelectedRows[0].Cells["Guest_Name"].Value.ToString();

            DialogResult result = MessageBox.Show(
                $"Restore '{guestName}' back to active guests?",
                "Confirm Restore",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlTransaction transaction = conn.BeginTransaction())
                    {
                        try
                        {
                            string getQuery = @"
                                SELECT Guest_Name, Contact, 
                                       ISNULL(Email, '') as Email, 
                                       ISNULL(Username, '') as Username, 
                                       ISNULL(Password, '') as Password
                                FROM ArchivedGuests 
                                WHERE Guest_ID = @id";

                            string contact = "", email = "", username = "", password = "";

                            using (SqlCommand getCmd = new SqlCommand(getQuery, conn, transaction))
                            {
                                getCmd.Parameters.AddWithValue("@id", id);

                                using (SqlDataReader reader = getCmd.ExecuteReader())
                                {
                                    if (reader.Read())
                                    {
                                        guestName = reader["Guest_Name"].ToString();
                                        contact = reader["Contact"].ToString();
                                        email = reader["Email"].ToString();
                                        username = reader["Username"].ToString();
                                        password = reader["Password"].ToString();
                                    }
                                    reader.Close();
                                }
                            }

                            string restoreQuery = @"
                                SET IDENTITY_INSERT Guests ON;
                                INSERT INTO Guests (Guest_ID, Guest_Name, Contact, Email, Username, Password)
                                VALUES (@id, @name, @contact, @email, @username, @password);
                                SET IDENTITY_INSERT Guests OFF;";

                            using (SqlCommand restoreCmd = new SqlCommand(restoreQuery, conn, transaction))
                            {
                                restoreCmd.Parameters.AddWithValue("@id", id);
                                restoreCmd.Parameters.AddWithValue("@name", guestName);
                                restoreCmd.Parameters.AddWithValue("@contact", contact);
                                restoreCmd.Parameters.AddWithValue("@email", email);
                                restoreCmd.Parameters.AddWithValue("@username", username);
                                restoreCmd.Parameters.AddWithValue("@password", password);
                                restoreCmd.ExecuteNonQuery();
                            }

                            string deleteQuery = "DELETE FROM ArchivedGuests WHERE Guest_ID = @id";
                            using (SqlCommand deleteCmd = new SqlCommand(deleteQuery, conn, transaction))
                            {
                                deleteCmd.Parameters.AddWithValue("@id", id);
                                deleteCmd.ExecuteNonQuery();
                            }

                            transaction.Commit();
                            MessageBox.Show($"'{guestName}' restored successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            CountTotalRecords();
                            LoadArchivedGuests();
                        }
                        catch
                        {
                            transaction.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error restoring guest: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
