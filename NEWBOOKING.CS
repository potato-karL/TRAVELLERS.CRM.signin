using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class NEWBOOKING : Form
    {
        // Reference to parent form (for refreshing bookings)
        private BOOKINGTRANSACTION parentForm;

        // Store logged-in guest ID (nullable so admin can also book without guest ID)
        private int? currentGuestId;

        // Helper class to bind room + availability
        private class RoomItem
        {
            public string RoomNumber { get; set; }
            public bool IsAvailable { get; set; }
            public string Status { get; set; }

            public override string ToString()
            {
                if (Status == "Under Maintenance")
                    return $"{RoomNumber} - Under Maintenance";
                else if (Status == "Occupied")
                    return $"{RoomNumber} - Occupied";
                else
                    return $"{RoomNumber} - Available";
            }
        }


        // Default constructor (designer needs this)
        public NEWBOOKING()
        {
            InitializeComponent();
            InitializeRoomRates();
            this.Load += NEWBOOKING_Load;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            button1.Click += button1_Click;
            textBox4.KeyPress += textBox4_KeyPress; // Add KeyPress event for contact number
        }

        // Constructor for Admin use (with parent refresh only)
        public NEWBOOKING(BOOKINGTRANSACTION parent = null)
        {
            InitializeComponent();
            InitializeRoomRates();
            this.Load += NEWBOOKING_Load;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            button1.Click += button1_Click;
            textBox4.KeyPress += textBox4_KeyPress; // Add KeyPress event for contact number
            this.parentForm = parent;
        }

        // Constructor for Guest login
        public NEWBOOKING(int? guestId = null, BOOKINGTRANSACTION parent = null)
        {
            InitializeComponent();
            InitializeRoomRates();
            this.Load += NEWBOOKING_Load;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            button1.Click += button1_Click;
            textBox4.KeyPress += textBox4_KeyPress; // Add KeyPress event for contact number

            this.currentGuestId = guestId;
            this.parentForm = parent;
        }

        private void InitializeRoomRates()
        {
            cmbx_roomrate_booking.Items.Clear();
            cmbx_roomrate_booking.Items.Add("1 Hour - ₱200");
            cmbx_roomrate_booking.Items.Add("2 Hours - ₱400");
            cmbx_roomrate_booking.Items.Add("3 Hours - ₱600");
            cmbx_roomrate_booking.Items.Add("6 Hours - ₱1000");
            cmbx_roomrate_booking.Items.Add("12 Hours - ₱1500");
            cmbx_roomrate_booking.Items.Add("1 Day - ₱1200");
            cmbx_roomrate_booking.Items.Add("2 Days - ₱2400");
            cmbx_roomrate_booking.Items.Add("3 Days - ₱3600");
        }

        private void NEWBOOKING_Load(object sender, EventArgs e)
        {
            LoadRoomsWithStatus();
            AutoFillDateTime();

            if (currentGuestId.HasValue)
            {
                AutoFillGuestInfo(currentGuestId.Value);
            }
        }

        private void GenerateBookingNumber(string roomName)
        {
            string bookingNumber = $"BN-{roomName.Replace(" ", "")}-{DateTime.Now:yyyyMMddHHmmss}";
            textBox1.Text = bookingNumber;
        }

        private void LoadRoomsWithStatus()
        {
            comboBox1.Items.Clear();
            DbConnection db = new DbConnection();
            for (int i = 1; i <= 12; i++)
            {
                string RoomNumber = $"Room {i}";
                bool available = db.IsRoomAvailableInDB(RoomNumber);
                string status = db.GetRoomStatus(RoomNumber);

                comboBox1.Items.Add(new RoomItem
                {
                    RoomNumber = RoomNumber,
                    IsAvailable = status == "Available",
                    Status = status
                });

            }



            comboBox1.SelectedIndex = -1; // ✅ no auto-select → prevents unwanted popup
        }

        private void AutoFillDateTime()
        {
            dateTimePicker1.Value = DateTime.Now;
            textBox6.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            var selectedRoom = comboBox1.SelectedItem as RoomItem;
            if (selectedRoom != null)
            {
                // 🔹 ADD THIS PART
                if (selectedRoom.Status == "Under Maintenance")
                {
                    textBox2.Text = "Under Maintenance";
                    textBox2.ForeColor = Color.OrangeRed;

                    MessageBox.Show($"{selectedRoom.RoomNumber} is currently under maintenance. Please choose another room.",
                                    "Room Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 🔹 Your existing code (example)
                textBox2.Text = selectedRoom.Status;
                textBox2.ForeColor = Color.Black;
            }
        }

        // ✅ NEW: KeyPress event to allow only numbers in contact number field
        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Allow only digits, backspace, and control keys
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                e.Handled = true; // Block the character
                MessageBox.Show("Contact number can only contain numbers. Letters and special characters are not allowed.",
                                "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void cmbx_roomrate_booking_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbx_roomrate_booking.SelectedItem is string selected && selected.Contains("₱"))
            {
                txtbx_totalprice_booking.Text = selected.Split('-')[1].Trim();
            }
            else
            {
                txtbx_totalprice_booking.Text = string.Empty;
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedItem is not RoomItem selectedRoom)
            {
                MessageBox.Show("Please select a valid room.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(textBox3.Text) || string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Please enter both guest name and contact number.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ✅ NEW: Additional validation to check if contact number contains only digits
            if (!IsNumeric(textBox4.Text))
            {
                MessageBox.Show("Contact number must contain only numbers. Please remove any letters or special characters.",
                                "Invalid Contact Number", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox4.Focus();
                return;
            }

            if (cmbx_roomrate_booking.SelectedItem == null)
            {
                MessageBox.Show("Please select a room rate.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 🔑 Double-check in DB before saving
            DbConnection db = new DbConnection();
            if (!db.IsRoomAvailableInDB(selectedRoom.RoomNumber))
            {
                MessageBox.Show($"Booking failed: {selectedRoom.RoomNumber} is already occupied.",
                                "Booking Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                string confirmationNo = textBox1.Text;
                string guestName = textBox3.Text;
                string contactNo = textBox4.Text;
                DateTime checkInDate = dateTimePicker1.Value.Date;
                string checkInTime = DateTime.Now.ToString("HH:mm");

                string roomRateText = cmbx_roomrate_booking.SelectedItem.ToString();
                decimal roomRate = 0;

                if (roomRateText.Contains("₱"))
                {
                    string pricePart = roomRateText.Split('₱')[1].Trim();
                    decimal.TryParse(pricePart, out roomRate);
                }

                int? guestId = currentGuestId;

                bool success = db.SaveBooking(
                    confirmationNo,
                    guestName,
                    contactNo,
                    selectedRoom.RoomNumber,
                    checkInDate,
                    checkInTime,
                    "Booked",
                    roomRate,
                    guestId,
                    out string errorMessage
                );

                if (success)
                {
                    db.MarkRoomAsOccupiedInDB(selectedRoom.RoomNumber);
                    textBox2.Text = "Active";
                    textBox2.ForeColor = Color.Blue;

                    MessageBox.Show($"Booking confirmed!\n\nRoom: {selectedRoom.RoomNumber}\nBooking No: {confirmationNo}",
                                    "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    RefreshAllBookingTransactionForms();
                    LoadRoomsWithStatus();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Failed to save booking to database.\nError: " + errorMessage,
                                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred: {ex.Message}", "Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // ✅ NEW: Helper method to validate if string contains only numbers
        private bool IsNumeric(string text)
        {
            if (string.IsNullOrWhiteSpace(text))
                return false;

            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        private void AutoFillGuestInfo(int guestId)
        {
            try
            {
                DbConnection db = new DbConnection();
                DataRow guestRow = db.GetGuestById(guestId);

                if (guestRow != null)
                {
                    textBox3.Text = guestRow["Guest_Name"].ToString();
                    textBox4.Text = guestRow["Contact"].ToString();

                    textBox3.ReadOnly = false;
                    textBox4.ReadOnly = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error fetching guest info: " + ex.Message,
                    "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RefreshAllBookingTransactionForms()
        {
            foreach (Form form in Application.OpenForms)
                if (form is BOOKINGTRANSACTION bookingForm)
                    bookingForm.RefreshBookings();
        }

        private void ClearForm()
        {
            textBox1.Text = "";
            textBox2.Text = "";
            textBox3.Text = "";
            textBox4.Text = "";
            txtbx_totalprice_booking.Text = "";
            cmbx_roomrate_booking.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;

            comboBox1.SelectedIndex = -1;
        }

        // Empty handlers for designer
        private void label1_Click(object sender, EventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label8_Click(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void textBox6_TextChanged(object sender, EventArgs e) { }
        private void NEWBOOKING_Load_1(object sender, EventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void NEWBOOKING_Load_2(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void textBox5_TextChanged_1(object sender, EventArgs e) { }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox1.Text, out _) && textBox1.Text != "")
            {
                MessageBox.Show("Please enter numbers only!", "Invalid Input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                textBox1.Text = ""; // clear invalid input
            }
        }

    }
}