using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class CHECK_IN : Form
    {
        private DbConnection db = new DbConnection();


        private static int bookingCounter = 1; // Counter for booking numbers


        public CHECK_IN()
        {
            InitializeComponent();

            // ✅ Center form on screen
            this.StartPosition = FormStartPosition.CenterScreen;
            this.WindowState = FormWindowState.Maximized; // Fullscreen

            InitializeDefaults();
        }

        public class ComboBoxItem
        {
            public string Text { get; set; }
            public string Value { get; set; }

            public override string ToString()
            {
                return Text; // shows in dropdown
            }
        }

        private void InitializeDefaults()
        {
            // ✅ Set today's date automatically in Check-in Date textbox
            txtbx_checkindate_checkin.Text = DateTime.Now.ToString("yyyy-MM-dd");

            // ✅ Populate Room Numbers
            cmbx_roomnum_checkin.Items.Clear();
            for (int i = 1; i <= 12; i++)
            {
                cmbx_roomnum_checkin.Items.Add("Room " + i);
            }

            // ✅ Populate Stay Durations
            cmbx_roomrate_checkin.Items.Clear();
            cmbx_roomrate_checkin.Items.Add("1 Hour - ₱200");
            cmbx_roomrate_checkin.Items.Add("2 Hours - ₱400");
            cmbx_roomrate_checkin.Items.Add("3 Hours - ₱600");
            cmbx_roomrate_checkin.Items.Add("6 Hours - ₱1000");
            cmbx_roomrate_checkin.Items.Add("12 Hours - ₱1500");
            cmbx_roomrate_checkin.Items.Add("1 Day - ₱1200");
            cmbx_roomrate_checkin.Items.Add("2 Days - ₱2400");
            cmbx_roomrate_checkin.Items.Add("3 Days - ₱3600");

            // ✅ Make price textbox read-only
            txtbx_totalprice_checkin.ReadOnly = true;

            // ✅ Setup DataGridView (table) for bookings
            dgvBookings = new DataGridView
            {
                Dock = DockStyle.Bottom,
                Height = 250,
                ReadOnly = true,
                AllowUserToAddRows = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            };

            this.Controls.Add(dgvBookings); // Add table to form
        }

        // ✅ When user selects a room → generate confirmation number
        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Only generate new confirmation if not auto-filled
            if (string.IsNullOrEmpty(txtbx_connum_checkin.Text))
            {
                GenerateConfirmationNumber();
            }
        }

        private void GenerateConfirmationNumber()
        {
            string datePart = DateTime.Now.ToString("yyyyMMdd");
            string confirmationNo = $"CONF-{datePart}-{bookingCounter:D3}";
            bookingCounter++;

            txtbx_connum_checkin.Text = confirmationNo;
        }

        // ✅ Show price automatically when duration selected
        private void comboBox2_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbx_roomrate_checkin.SelectedItem is string selected && selected.Contains("₱"))
            {
                txtbx_totalprice_checkin.Text = selected.Split('-')[1].Trim(); // Extract price
            }
            else
            {
                txtbx_totalprice_checkin.Text = string.Empty;
            }
        }

        // ✅ Confirm button → Save booking + show details in Panel2
        private void button1_Click(object sender, EventArgs e)
        {
            if (cmbx_roomnum_checkin.SelectedItem == null || cmbx_roomrate_checkin.SelectedItem == null)
            {
                MessageBox.Show("Please select a Room and a Rate!", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(cmbx_gname_checkin.Text))
            {
                MessageBox.Show("Please select or enter a Guest Name!", "Missing Info", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DateTime checkInDate = DateTime.Parse(txtbx_checkindate_checkin.Text);
                DateTime checkInTime = DateTime.Now;
                string hourlyRate = cmbx_roomrate_checkin.SelectedItem.ToString();
                string roomNumber = cmbx_roomnum_checkin.SelectedItem.ToString();
                string confirmationNo = txtbx_connum_checkin.Text;

                // ✅ Create DB connection
                DbConnection db = new DbConnection();

                // ✅ CHECK IF THIS IS A PRE-BOOKED GUEST FIRST
                bool hasValidBooking = false;
                try
                {
                    DataRow booking = db.GetGuestLatestBooking(cmbx_gname_checkin.Text);
                    if (booking != null &&
                        booking["Status"].ToString() == "Booked" &&
                        booking["ConfirmationNo"].ToString() == confirmationNo &&
                        booking["RoomNumber"].ToString() == roomNumber)
                    {
                        hasValidBooking = true; // This guest has a valid booking for this room
                    }
                }
                catch
                {
                    hasValidBooking = false;
                }

                // ✅ Only check room status for WALK-IN guests (no valid booking)
                if (!hasValidBooking)
                {
                    string status = db.GetRoomStatus(roomNumber);
                    if (status == "Under Maintenance" || status == "Unavailable" || status == "Occupied")
                    {
                        MessageBox.Show($"Room {roomNumber} is currently '{status}' and cannot be checked in.",
                            "Room Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return; // stop the process here
                    }
                }

                // ✅ Proceed with check-in (either pre-booked or walk-in with available room)
                bool success = db.SaveCheckIn(
                    confirmationNo,
                    cmbx_gname_checkin.Text,
                    txtbx_contnum_checkin.Text,
                    roomNumber,
                    checkInDate,
                    checkInTime,
                    0,
                    hourlyRate,
                    "CheckedIn" // Change status from "Booked" to "CheckedIn"
                );

                if (success)
                {
                    MessageBox.Show("Guest checked in successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // ✅ Mark the room as occupied after check-in
                    db.UpdateRoomStatus(roomNumber, "Occupied");

                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Failed to save check-in!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void ClearForm()
        {
            cmbx_gname_checkin.SelectedIndex = -1;
            cmbx_gname_checkin.Text = string.Empty;
            txtbx_contnum_checkin.Clear();
            cmbx_roomnum_checkin.SelectedIndex = -1;
            cmbx_roomrate_checkin.SelectedIndex = -1;
            txtbx_totalprice_checkin.Clear();
            txtbx_connum_checkin.Clear();
            txtbx_checkindate_checkin.Text = DateTime.Now.ToString("yyyy-MM-dd");
        }

        private void LoadGuestNames()
        {
            try
            {
                DbConnection db = new DbConnection();
                DataTable dt = db.GetGuests(); // fetch from database

                cmbx_gname_checkin.Items.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    cmbx_gname_checkin.Items.Add(new ComboBoxItem
                    {
                        Text = row["Guest_Name"].ToString(),
                        Value = row["Contact"].ToString()
                    });
                }

                // ✅ FIXED: Proper AutoComplete settings for DropDownList style
                cmbx_gname_checkin.DropDownStyle = ComboBoxStyle.DropDown; // Allow typing
                cmbx_gname_checkin.AutoCompleteMode = AutoCompleteMode.SuggestAppend;
                cmbx_gname_checkin.AutoCompleteSource = AutoCompleteSource.ListItems;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading guests: " + ex.Message);
            }
        }

        // ✅ FIXED: Complete autofill when guest is selected
        private void cmbx_gname_checkin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbx_gname_checkin.SelectedItem is ComboBoxItem selectedGuest)
            {
                // ✅ Auto-fill contact number
                txtbx_contnum_checkin.Text = selectedGuest.Value;

                try
                {
                    DbConnection db = new DbConnection();
                    DataRow booking = db.GetGuestLatestBooking(selectedGuest.Text);

                    if (booking != null && booking["Status"].ToString() == "Booked")
                    {
                        // ✅ GUEST CAME FROM NEWBOOKING (Booked)
                        txtbx_connum_checkin.Text = booking["ConfirmationNo"].ToString();

                        // ✅ Auto-fill Room Number
                        if (booking.Table.Columns.Contains("RoomNumber") && booking["RoomNumber"] != DBNull.Value)
                        {
                            string room = booking["RoomNumber"].ToString();
                            cmbx_roomnum_checkin.Text = room;
                        }

                        // ✅ Auto-fill Room Rate
                        if (booking.Table.Columns.Contains("RoomRate") && booking["RoomRate"] != DBNull.Value)
                        {
                            string rate = booking["RoomRate"].ToString();
                            cmbx_roomrate_checkin.Text = rate;
                            txtbx_totalprice_checkin.Text = rate;
                        }
                    }
                    else
                    {
                        // 🚶‍♂️ WALK-IN GUEST (no prior booking)
                        GenerateConfirmationNumber();

                        cmbx_roomnum_checkin.SelectedIndex = -1;
                        cmbx_roomrate_checkin.SelectedIndex = -1;
                        txtbx_totalprice_checkin.Clear();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error fetching booking: " + ex.Message,
                        "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    GenerateConfirmationNumber();
                }
            }
        }
        // When user picks a room for a WALK-IN
        private void cmbx_roomnum_checkin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtbx_connum_checkin.Text))
            {
                GenerateConfirmationNumber(); // Create new confirmation number for walk-in
            }
        }

        // When user picks a rate for a WALK-IN
        private void cmbx_roomrate_checkin_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbx_roomrate_checkin.SelectedItem != null)
            {
                string selectedRate = cmbx_roomrate_checkin.SelectedItem.ToString();
                txtbx_totalprice_checkin.Text = selectedRate.Contains("₱")
                    ? selectedRate.Split('₱')[1].Trim()
                    : selectedRate;
            }

            if (string.IsNullOrEmpty(txtbx_connum_checkin.Text))
            {
                GenerateConfirmationNumber(); // Ensure a confirmation number is generated
            }
        }



        // ✅ Empty event handlers
        private void label2_Click(object sender, EventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void label3_Click(object sender, EventArgs e) { }
        private void label4_Click(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void label5_Click(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
        private void label6_Click(object sender, EventArgs e) { }
        private void textBox4_TextChanged(object sender, EventArgs e) { }
        private void label7_Click(object sender, EventArgs e) { }
        private void label9_Click(object sender, EventArgs e) { }
        private void textBox5_TextChanged(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e) { }

        private void CHECK_IN_Load(object sender, EventArgs e)
        {
            LoadGuestNames(); // Load guest names when form loads
        }

        private void panelGuestInfo_Paint(object sender, PaintEventArgs e) { }
        private void labelTitle_Click(object sender, EventArgs e) { }
        private void panelActions_Paint(object sender, PaintEventArgs e) { }
        private void labelBookingDetails_Click(object sender, EventArgs e) { }

        private void panelDateTime_Paint(object sender, PaintEventArgs e)
        {

        }

        private void dgvBookings_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}