using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace signin
{
    public partial class BILLING : Form
    {
        private string currentGuestName;
        private string connectionString =
     @"Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;TrustServerCertificate=True";

        public BILLING()
        {
            InitializeComponent();
            LoadAvailableServices();
            SetupEventHandlers();
        }

        // Constructor to accept guest data from CHECKED_INN
        public BILLING(string guestName, string bookingId, string roomNumber, string checkInTime, string hourlyRate)
        {
            InitializeComponent();
            this.currentGuestName = guestName;

            // Auto-fill booking information
            textBoxGuestName.Text = guestName;
            textBoxBookingID.Text = bookingId;
            textBoxRoomNumber.Text = roomNumber;
            textBoxCheckInTime.Text = checkInTime;

            // Store hourly rate in a hidden textbox or variable
            textBoxRate.Text = hourlyRate;

            LoadAvailableServices();
            SetupEventHandlers();

            // Load room stay charge
            LoadRoomCharge(checkInTime, hourlyRate);

            // Load additional service charges
            LoadGuestCharges(guestName);
        }

        private void SetupEventHandlers()
        {
            textBoxGuestName.TextChanged += textBoxGuestName_TextChanged;
            buttonAddService.Click += buttonAddService_Click;
            comboBoxServices.SelectedIndexChanged += comboBoxServices_SelectedIndexChanged;
            buttonGenerateBill.Click += buttonGenerateBill_Click;
            buttonProcessPayment.Click += buttonProcessPayment_Click;
            dataGridViewCharges.CellContentClick += dataGridViewCharges_CellContentClick;
        }

        private void LoadAvailableServices()
        {
            comboBoxServices.Items.Clear();

            // Load services from Inventory database
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT ItemName, Stock FROM Inventory WHERE Stock > 0 ORDER BY ItemName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string itemName = reader["ItemName"].ToString();
                        int stock = Convert.ToInt32(reader["Stock"]);

                        // Set prices based on item (you can also store prices in database)
                        decimal price = GetItemPrice(itemName);

                        comboBoxServices.Items.Add($"{itemName} - ₱{price} (Stock: {stock})");
                    }
                }

                // Add additional services that aren't inventory items
                comboBoxServices.Items.Add("Room Service - ₱250");
                comboBoxServices.Items.Add("Game Room Access - ₱100");
                comboBoxServices.Items.Add("Massage Service - ₱500");
                comboBoxServices.Items.Add("Pet-Friendly Service - ₱200");
                comboBoxServices.Items.Add("Swimming Pool Access - ₱150");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading services: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private decimal GetItemPrice(string itemName)
        {
            // Define prices for inventory items
            switch (itemName.ToLower())
            {
                case "pillow":
                    return 50;
                case "towel":
                    return 30;
                case "soap":
                    return 20;
                case "shampoo":
                    return 25;
                default:
                    return 50;
            }
        }

        private void textBoxGuestName_TextChanged(object sender, EventArgs e)
        {
            string guestName = textBoxGuestName.Text.Trim();

            if (!string.IsNullOrEmpty(guestName) && guestName.Length > 2)
            {
                LoadGuestDetailsFromName(guestName);
            }
        }

        private void LoadRoomCharge(string checkInTime, string hourlyRate)
        {
            try
            {
                DateTime checkIn = DateTime.Parse(checkInTime);
                DateTime now = DateTime.Now;

                double totalHours = (now - checkIn).TotalHours;
                if (totalHours < 1) totalHours = 1; // Minimum 1 hour

                decimal rate = decimal.Parse(hourlyRate.Replace("₱", "").Replace("/ Hr", "").Trim());
                decimal roomCharge = rate * (decimal)totalHours;

                // Add to DataGridView as "Room Stay"
                dataGridViewCharges.Rows.Add(
                    "Room Stay",
                    $"Stayed {Math.Ceiling(totalHours)} hr(s)",
                    1,
                    $"₱{rate:N2}",
                    $"₱{roomCharge:N2}",
                    "Fixed"
                );

                CalculateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error calculating room charge: {ex.Message}");
            }
        }

        private void LoadGuestDetailsFromName(string guestName)
        {
            try
            {
                DbConnection db = new DbConnection();
                DataTable guestDetails = db.GetGuestDetailsByName(guestName);

                if (guestDetails.Rows.Count > 0)
                {
                    DataRow row = guestDetails.Rows[0];
                    textBoxBookingID.Text = row["BookingID"].ToString();
                    textBoxRoomNumber.Text = row["RoomNumber"].ToString();
                    textBoxCheckInTime.Text = row["CheckInTime"].ToString();
                    LoadGuestCharges(guestName);
                }
            }
            catch (Exception ex)
            {
                // Handle silently - user might still be typing
            }
        }

        private void LoadGuestCharges(string guestName)
        {
            try
            {
                DbConnection db = new DbConnection();
                DataTable charges = db.GetGuestServiceCharges(guestName);

                // ⚠️ Do NOT clear everything, only remove service rows
                for (int i = dataGridViewCharges.Rows.Count - 1; i >= 0; i--)
                {
                    var row = dataGridViewCharges.Rows[i];
                    if (row.Cells[0].Value != null &&
                        row.Cells[0].Value.ToString() != "Room Stay")
                    {
                        dataGridViewCharges.Rows.RemoveAt(i);
                    }
                }

                // Append services
                foreach (DataRow row in charges.Rows)
                {
                    string serviceName = row["ServiceName"].ToString();
                    decimal servicePrice = Convert.ToDecimal(row["ServicePrice"]);
                    DateTime chargeDate = Convert.ToDateTime(row["ChargeDate"]);

                    // Get quantity - default to 1 if not available
                    int quantity = 1;
                    if (row.Table.Columns.Contains("Quantity") && row["Quantity"] != DBNull.Value)
                    {
                        quantity = Convert.ToInt32(row["Quantity"]);
                    }

                    // Calculate unit price (ServicePrice might be total already)
                    decimal unitPrice = servicePrice / quantity;

                    dataGridViewCharges.Rows.Add(
                        serviceName,
                        $"Added on {chargeDate:dd/MM/yyyy}",
                        quantity,
                        $"₱{unitPrice:N2}",
                        $"₱{servicePrice:N2}",
                        "Remove"
                    );
                }

                CalculateTotals();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading charges: {ex.Message}");
            }
        }

        private void comboBoxServices_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (comboBoxServices.SelectedItem != null)
            {
                string selectedService = comboBoxServices.SelectedItem.ToString();
                string[] parts = selectedService.Split('-');
                if (parts.Length > 1)
                {
                    // Extract price from "₱250 (Stock: 10)" format
                    string priceSection = parts[1].Trim();
                    if (priceSection.Contains("("))
                    {
                        priceSection = priceSection.Substring(0, priceSection.IndexOf("(")).Trim();
                    }
                    textBoxRate.Text = priceSection;
                }
            }
        }

        private void buttonAddService_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxGuestName.Text))
            {
                MessageBox.Show("Please enter a guest name first.", "Guest Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (comboBoxServices.SelectedItem == null)
            {
                MessageBox.Show("Please select a service.", "Service Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string selectedService = comboBoxServices.SelectedItem.ToString();
                string[] parts = selectedService.Split('-');
                string serviceName = parts[0].Trim();

                // Extract price
                string priceSection = parts[1].Trim();
                if (priceSection.Contains("("))
                {
                    priceSection = priceSection.Substring(0, priceSection.IndexOf("(")).Trim();
                }
                string priceString = priceSection.Replace("₱", "").Trim();
                decimal servicePrice = decimal.Parse(priceString);

                int quantity = (int)numericUpDownQuantity.Value;
                decimal totalAmount = servicePrice * quantity;

                // Check if this is an inventory item
                bool isInventoryItem = IsInventoryItem(serviceName);

                if (isInventoryItem)
                {
                    // Check stock availability
                    int availableStock = GetInventoryStock(serviceName);
                    if (availableStock < quantity)
                    {
                        MessageBox.Show($"Insufficient stock! Available: {availableStock}", "Stock Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    // Deduct from inventory
                    bool stockDeducted = DeductInventoryStock(serviceName, quantity);
                    if (!stockDeducted)
                    {
                        MessageBox.Show("Failed to update inventory.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                DbConnection db = new DbConnection();
                DataTable guestDetails = db.GetGuestDetailsByName(textBoxGuestName.Text);

                if (guestDetails.Rows.Count == 0)
                {
                    MessageBox.Show("Guest not found in system.", "Guest Not Found",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string checkInId = guestDetails.Rows[0]["BookingID"].ToString();
                string roomNumber = guestDetails.Rows[0]["RoomNumber"].ToString();

                // ✅ FIX: Store quantity in database by adding it directly to DataGridView first
                // This way we maintain quantity without relying on database
                bool success = db.AddServiceCharge(textBoxGuestName.Text, checkInId, roomNumber, serviceName, totalAmount);

                if (success)
                {
                    // ✅ Add directly to DataGridView with correct quantity
                    dataGridViewCharges.Rows.Add(
                        serviceName,
                        $"Added on {DateTime.Now:dd/MM/yyyy}",
                        quantity,  // ✅ This is the actual quantity entered
                        $"₱{servicePrice:N2}",
                        $"₱{totalAmount:N2}",
                        "Remove"
                    );

                    CalculateTotals();

                    MessageBox.Show($"{textBoxGuestName.Text} charged ₱{totalAmount:N2} for {serviceName}!\n" +
                        (isInventoryItem ? $"Inventory updated: {quantity} item(s) deducted." : ""),
                        "Charge Added Successfully", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    LoadAvailableServices(); // Refresh services to show updated stock
                    comboBoxServices.SelectedIndex = -1;
                    numericUpDownQuantity.Value = 1;
                    textBoxRate.Clear();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error adding service: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool IsInventoryItem(string itemName)
        {
            string[] inventoryItems = { "Pillow", "Towel", "Soap", "Shampoo" };
            return Array.Exists(inventoryItems, item => item.Equals(itemName, StringComparison.OrdinalIgnoreCase));
        }

        private int GetInventoryStock(string itemName)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Stock FROM Inventory WHERE ItemName = @itemName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@itemName", itemName);
                    object result = cmd.ExecuteScalar();
                    return result != null ? Convert.ToInt32(result) : 0;
                }
            }
            catch
            {
                return 0;
            }
        }

        private bool DeductInventoryStock(string itemName, int quantity)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Inventory 
                                   SET Stock = Stock - @quantity, 
                                       LastUpdated = GETDATE() 
                                   WHERE ItemName = @itemName AND Stock >= @quantity";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@itemName", itemName);
                    cmd.Parameters.AddWithValue("@quantity", quantity);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private bool RestoreInventoryStock(string itemName, int quantity)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE Inventory 
                                   SET Stock = Stock + @quantity, 
                                       LastUpdated = GETDATE() 
                                   WHERE ItemName = @itemName";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@itemName", itemName);
                    cmd.Parameters.AddWithValue("@quantity", quantity);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch
            {
                return false;
            }
        }

        private void CalculateTotals()
        {
            decimal subtotal = 0;

            foreach (DataGridViewRow row in dataGridViewCharges.Rows)
            {
                if (row.Cells[4].Value != null) // Column 4 = Amount
                {
                    string amountString = row.Cells[4].Value.ToString().Replace("₱", "").Replace(",", "");
                    if (decimal.TryParse(amountString, out decimal amount))
                    {
                        subtotal += amount;
                    }
                }
            }

            // Service charge 1%
            decimal serviceCharge = subtotal * 0.01m;

            // VAT 2%
            decimal vat = (subtotal + serviceCharge) * 0.02m;

            decimal total = subtotal + serviceCharge + vat;

            labelSubtotalAmount.Text = $"₱{subtotal:N2}";
            labelServiceChargeAmount.Text = $"₱{serviceCharge:N2}";
            labelVATAmount.Text = $"₱{vat:N2}";
            labelTotalAmount.Text = $"₱{total:N2}";
        }

        private void buttonGenerateBill_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxGuestName.Text))
            {
                MessageBox.Show("Please select a guest first.", "Guest Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            MessageBox.Show($"Bill generated for {textBoxGuestName.Text}\nTotal: {labelTotalAmount.Text}",
                "Bill Generated", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonProcessPayment_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(textBoxGuestName.Text))
            {
                MessageBox.Show("Please select a guest first.", "Guest Required",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Collect the data you want to pass
            int checkInId = int.TryParse(textBoxBookingID.Text, out int parsedId) ? parsedId : 0;
            string guestName = textBoxGuestName.Text;
            string roomNumber = textBoxRoomNumber.Text;
            string hourlyRate = "";
            decimal billingTotal = decimal.TryParse(labelTotalAmount.Text.Replace("₱", "").Replace(",", ""), out decimal total) ? total : 0;

            // Add missing arguments
            int guestId = 0; // You may need to fetch this from database
            string bookingNo = textBoxBookingID.Text;

            // Open payment form with updated constructor
            PAYMENT paymentForm = new PAYMENT(checkInId, guestName, roomNumber, hourlyRate, billingTotal, guestId, bookingNo);
            paymentForm.ShowDialog();
        }

        // ✅ COMPLETELY FIXED: Remove button - prevents crash after deletion
        private void dataGridViewCharges_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            // Check if click is on a valid row and column
            if (e.RowIndex < 0 || e.ColumnIndex < 0)
                return;

            // Check if the row still exists (prevents crash)
            if (e.RowIndex >= dataGridViewCharges.Rows.Count)
                return;

            try
            {
                // Get the column name
                string columnName = dataGridViewCharges.Columns[e.ColumnIndex].Name;

                // Check if it's the Action column
                if (columnName == "columnAction" || e.ColumnIndex == 5) // Column 5 = Action
                {
                    DataGridViewRow row = dataGridViewCharges.Rows[e.RowIndex];

                    // ✅ Get values BEFORE any operations
                    string serviceName = row.Cells[0].Value?.ToString() ?? "";
                    string actionText = row.Cells[5].Value?.ToString() ?? "";

                    // Get quantity before deletion
                    int quantity = 1;
                    if (row.Cells[2].Value != null)
                    {
                        int.TryParse(row.Cells[2].Value.ToString(), out quantity);
                    }

                    // Don't allow removing "Room Stay" or items marked as "Fixed"
                    if (actionText == "Fixed" || serviceName == "Room Stay")
                    {
                        MessageBox.Show("Room Stay charge cannot be removed.", "Cannot Remove",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    // Confirm removal
                    var result = MessageBox.Show($"Remove {serviceName} from charges?",
                        "Confirm Removal",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (result == DialogResult.Yes)
                    {
                        // Store if it's inventory item BEFORE removing row
                        bool isInventory = IsInventoryItem(serviceName);

                        // ✅ Remove the row FIRST
                        dataGridViewCharges.Rows.RemoveAt(e.RowIndex);

                        // ✅ THEN restore inventory (after row is deleted)
                        if (isInventory)
                        {
                            RestoreInventoryStock(serviceName, quantity);
                            LoadAvailableServices(); // Refresh services to show updated stock
                        }

                        // Recalculate totals
                        CalculateTotals();

                        MessageBox.Show($"{serviceName} removed successfully!" +
                            (isInventory ? $"\n{quantity} item(s) restored to inventory." : ""),
                            "Removed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error removing charge: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Empty event handlers required by Designer
        private void panelTotals_Paint(object sender, PaintEventArgs e) { }
        private void labelTotalAmount_Click(object sender, EventArgs e) { }
        private void labelVATText_Click(object sender, EventArgs e) { }
        private void labelServiceChargeAmount_Click(object sender, EventArgs e) { }
        private void labelSubtotalAmount_Click(object sender, EventArgs e) { }
        private void labelSubtotalText_Click(object sender, EventArgs e) { }
        private void labelTotals_Click(object sender, EventArgs e) { }
        private void labelRate_Click(object sender, EventArgs e) { }
        private void textBoxRate_TextChanged(object sender, EventArgs e) { }
        private void numericUpDownQuantity_ValueChanged(object sender, EventArgs e) { }
        private void labelQuantity_Click(object sender, EventArgs e) { }
        private void labelService_Click(object sender, EventArgs e) { }
        private void labelCharges_Click(object sender, EventArgs e) { }
        private void panelBookingInfo_Paint(object sender, PaintEventArgs e) { }
        private void textBoxCheckInTime_TextChanged(object sender, EventArgs e) { }
        private void labelCheckInTime_Click(object sender, EventArgs e) { }
        private void textBoxRoomNumber_TextChanged(object sender, EventArgs e) { }
        private void labelRoomNumber_Click(object sender, EventArgs e) { }
        private void labelGuestName_Click(object sender, EventArgs e) { }
        private void textBoxBookingID_TextChanged(object sender, EventArgs e) { }
        private void labelBookingID_Click(object sender, EventArgs e) { }
        private void labelBookingInfo_Click(object sender, EventArgs e) { }
        private void labelTitle_Click(object sender, EventArgs e) { }
        private void labelVATAmount_Click(object sender, EventArgs e) { }
        private void labelServiceChargeText_Click(object sender, EventArgs e) { }
        private void labelTotalText_Click(object sender, EventArgs e) { }
        private void buttonPrintBill_Click(object sender, EventArgs e) { }
    }
}