using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class AMENTIES : Form
    {
        private string currentGuestName;
        private string currentRoomNumber;
        private string currentCheckInId;

        // SQL connection string
        private string connectionString = @"YOUR_CONNECTION_STRING_HERE";

        public AMENTIES()
        {
            InitializeComponent();
        }

        // Constructor to accept guest information from CHECKED_INN
        public AMENTIES(string guestName, string roomNumber, string checkInId)
        {
            InitializeComponent();
            this.currentGuestName = guestName;
            this.currentRoomNumber = roomNumber;
            this.currentCheckInId = checkInId;

            DisplayGuestInfo();
        }

        private void DisplayGuestInfo()
        {
            if (!string.IsNullOrEmpty(currentGuestName))
            {
                this.Text = $"Add Amenities - {currentGuestName} (Room {currentRoomNumber})";
            }
        }

        private void AMENTIES_Load(object sender, EventArgs e)
        {
            DisplayGuestInfo();
        }

        // Deduct item from inventory
        private bool DeductInventory(string itemName, int quantity)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // Check current stock
                    SqlCommand checkCmd = new SqlCommand("SELECT Stock FROM Inventory WHERE ItemName=@name", conn);
                    checkCmd.Parameters.AddWithValue("@name", itemName);
                    int currentStock = (int)checkCmd.ExecuteScalar();

                    if (currentStock >= quantity)
                    {
                        SqlCommand updateCmd = new SqlCommand(
                            "UPDATE Inventory SET Stock=@stock, LastUpdated=GETDATE() WHERE ItemName=@name", conn);
                        updateCmd.Parameters.AddWithValue("@stock", currentStock - quantity);
                        updateCmd.Parameters.AddWithValue("@name", itemName);
                        updateCmd.ExecuteNonQuery();
                        return true;
                    }
                    else
                    {
                        MessageBox.Show($"Not enough {itemName} in stock.", "Stock Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating inventory: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentGuestName))
            {
                MessageBox.Show("Guest information is missing. Please try again.", "Guest Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                // Example: Adding amenities
                string serviceName = "Room Service"; // Example service
                decimal servicePrice = 250.00m; // Example price
                int quantity = 1; // Example quantity for inventory deduction

                // Deduct inventory for specific items
                bool pillowDeducted = DeductInventory("Extra Pillow", quantity);
                bool towelDeducted = DeductInventory("Towel", quantity);

                if (!pillowDeducted || !towelDeducted)
                {
                    // Stop if inventory is insufficient
                    return;
                }

                // Add the charge to database
                DbConnection db = new DbConnection();
                bool success = db.AddServiceCharge(currentGuestName, currentCheckInId, currentRoomNumber, serviceName, servicePrice);

                if (success)
                {
                    MessageBox.Show($"Successfully added {serviceName} (₱{servicePrice:N2}) to {currentGuestName}'s bill!",
                        "Charge Added", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to add charge. Please try again.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding charge: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Optional: You can add separate buttons for each amenity
        private void btnAddPillow_Click(object sender, EventArgs e)
        {
            if (DeductInventory("Extra Pillow", 1))
            {
                MessageBox.Show("Extra Pillow added to guest amenities.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnAddTowel_Click(object sender, EventArgs e)
        {
            if (DeductInventory("Towel", 1))
            {
                MessageBox.Show("Towel added to guest amenities.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click_1(object sender, EventArgs e)
        {

        }

        private void pictureBox6_Click(object sender, EventArgs e)
        {

        }
    }
}