using System;
using System.Windows.Forms;

namespace signin
{
    public partial class EditBookingForm : Form
    {
        private string confirmationNo;
        private string roomNumber;
        private string guestName;
        private string contact;
        private string checkInDate;
        private string status;

        public EditBookingForm(string confirmationNo, string roomNumber,
                               string guestName, string contactNumber,
                               string checkInDate, string status)
        {
            InitializeComponent();
            this.confirmationNo = confirmationNo;
            this.roomNumber = roomNumber;
            this.guestName = guestName;
            this.contact = contactNumber;
            this.checkInDate = checkInDate;
            this.status = status;

            // Populate dropdowns
            cmbRoomNumber.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cmbRoomNumber.Items.Add("Room " + i);

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "Confirmed", "Checked-In", "Completed", "Cancelled" });

            PopulateFields(confirmationNo, roomNumber, guestName, contactNumber, checkInDate, status);
        }

        private void EditBookingForm_Load(object sender, EventArgs e)
        {
            cmbRoomNumber.Items.Clear();
            for (int i = 1; i <= 12; i++)
                cmbRoomNumber.Items.Add("Room " + i);

            cmbStatus.Items.Clear();
            cmbStatus.Items.AddRange(new string[] { "Confirmed", "Checked-In", "Completed", "Cancelled" });
        }

        private void PopulateFields(string confirmationNo, string roomNumber, string guestName,
                                    string contactNumber, string checkInDate, string status)
        {
            txtConfirmationNo.Text = confirmationNo;
            txtGuestName.Text = guestName;
            txtContactNumber.Text = contactNumber;

            if (!string.IsNullOrEmpty(roomNumber))
            {
                cmbRoomNumber.SelectedIndex = -1;
                int index = cmbRoomNumber.FindStringExact(roomNumber.Trim());
                if (index >= 0)
                    cmbRoomNumber.SelectedIndex = index;
                else
                    cmbRoomNumber.Items.Add(roomNumber.Trim());
            }

            if (DateTime.TryParse(checkInDate, out DateTime date))
                dtpCheckInDate.Value = date;

            if (!string.IsNullOrEmpty(status))
            {
                int statusIndex = cmbStatus.FindStringExact(status.Trim());
                if (statusIndex >= 0)
                    cmbStatus.SelectedIndex = statusIndex;
                else
                    cmbStatus.SelectedItem = "Confirmed";
            }
            else
            {
                cmbStatus.SelectedItem = "Confirmed";
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtGuestName.Text))
            {
                MessageBox.Show("Guest name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContactNumber.Text))
            {
                MessageBox.Show("Contact number is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbRoomNumber.SelectedItem == null)
            {
                MessageBox.Show("Please select a room!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cmbStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a status!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedStatus = cmbStatus.SelectedItem.ToString().Trim().ToLower();
            string confirmationMessage = selectedStatus switch
            {
                "confirmed" => "Do you want to confirm this booking?",
                "checked-in" => "Are you sure you want to mark this guest as checked in?",
                "completed" => "Are you sure you want to mark this booking as completed?",
                "cancelled" => "Are you sure you want to cancel this booking?",
                _ => "Save changes to this booking?"
            };

            DialogResult confirm = MessageBox.Show(confirmationMessage, "Confirm Action",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (confirm == DialogResult.No)
            {
                MessageBox.Show("Action cancelled.", "Cancelled", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            try
            {
                DbConnection db = new DbConnection();
                bool success = db.UpdateBookingByConfirmationNo(
                    confirmationNo,
                    txtGuestName.Text.Trim(),
                    txtContactNumber.Text.Trim(),
                    cmbRoomNumber.SelectedItem.ToString(),
                    dtpCheckInDate.Value,
                    cmbStatus.SelectedItem.ToString()
                );

                if (success)
                {
                    string successMessage = selectedStatus switch
                    {
                        "confirmed" => "Booking has been successfully confirmed!",
                        "checked-in" => "Guest has been successfully checked in!",
                        "completed" => "Booking has been successfully completed!",
                        "cancelled" => "Booking has been successfully cancelled!",
                        _ => "Booking updated successfully!"
                    };

                    MessageBox.Show(successMessage, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to update booking!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating booking: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtpCheckInDate_ValueChanged(object sender, EventArgs e)
        {
            // Optional logic
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
