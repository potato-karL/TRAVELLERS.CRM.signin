using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class NewBillingForm : Form
    {
        private ComboBox cmbBookings;
        private TextBox txtEmployeeName;
        private TextBox txtTotalAmount;
        private ComboBox cmbPaymentStatus;
        private ComboBox cmbPaymentMethod;
        private TextBox txtNotes;
        private Button btnCreate;
        private Button btnCancel;
        private Label lblRoomNumber;
        private Label lblGuestName;

        public NewBillingForm()
        {
            InitializeComponent();
            LoadAvailableBookings();
        }

        private void InitializeComponent()
        {
            this.Text = "Create New Billing Record";
            this.Size = new Size(500, 450);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Create labels and controls
            Label lblBooking = new Label() { Text = "Select Booking:", Location = new Point(20, 20), Size = new Size(120, 23) };
            cmbBookings = new ComboBox() { Location = new Point(150, 20), Size = new Size(300, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            lblRoomNumber = new Label() { Text = "Room: N/A", Location = new Point(150, 50), Size = new Size(150, 23), ForeColor = Color.Blue };
            lblGuestName = new Label() { Text = "Guest: N/A", Location = new Point(300, 50), Size = new Size(150, 23), ForeColor = Color.Blue };

            Label lblEmployee = new Label() { Text = "Employee Name:", Location = new Point(20, 80), Size = new Size(120, 23) };
            txtEmployeeName = new TextBox() { Location = new Point(150, 80), Size = new Size(300, 23) };

            Label lblAmount = new Label() { Text = "Total Amount:", Location = new Point(20, 120), Size = new Size(120, 23) };
            txtTotalAmount = new TextBox() { Location = new Point(150, 120), Size = new Size(300, 23), ReadOnly = true };

            Label lblPaymentStatus = new Label() { Text = "Payment Status:", Location = new Point(20, 160), Size = new Size(120, 23) };
            cmbPaymentStatus = new ComboBox() { Location = new Point(150, 160), Size = new Size(300, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblPaymentMethod = new Label() { Text = "Payment Method:", Location = new Point(20, 200), Size = new Size(120, 23) };
            cmbPaymentMethod = new ComboBox() { Location = new Point(150, 200), Size = new Size(300, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblNotes = new Label() { Text = "Notes:", Location = new Point(20, 240), Size = new Size(120, 23) };
            txtNotes = new TextBox() { Location = new Point(150, 240), Size = new Size(300, 80), Multiline = true, ScrollBars = ScrollBars.Vertical };

            btnCreate = new Button() { Text = "Create Billing", Location = new Point(250, 340), Size = new Size(100, 30), DialogResult = DialogResult.OK };
            btnCancel = new Button() { Text = "Cancel", Location = new Point(360, 340), Size = new Size(90, 30), DialogResult = DialogResult.Cancel };

            // Style the buttons
            btnCreate.BackColor = Color.LightGreen;
            btnCreate.ForeColor = Color.Black;
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.ForeColor = Color.Black;

            // Add event handlers
            cmbBookings.SelectedIndexChanged += CmbBookings_SelectedIndexChanged;
            btnCreate.Click += BtnCreate_Click;
            this.Load += NewBillingForm_Load;

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                lblBooking, cmbBookings, lblRoomNumber, lblGuestName,
                lblEmployee, txtEmployeeName,
                lblAmount, txtTotalAmount,
                lblPaymentStatus, cmbPaymentStatus,
                lblPaymentMethod, cmbPaymentMethod,
                lblNotes, txtNotes,
                btnCreate, btnCancel
            });
        }

        private void NewBillingForm_Load(object sender, EventArgs e)
        {
            // Populate payment status options
            cmbPaymentStatus.Items.AddRange(new string[] { "Pending", "Paid", "Partially Paid", "Refunded" });
            cmbPaymentStatus.SelectedItem = "Pending";

            // Populate payment method options
            cmbPaymentMethod.Items.AddRange(new string[] { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "Online Payment" });
        }

        private void LoadAvailableBookings()
        {
            try
            {
                DbConnection db = new DbConnection();
                DataTable dt = db.GetBookingsForBilling(); // Get bookings that don't have billing yet

                cmbBookings.DisplayMember = "DisplayText";
                cmbBookings.ValueMember = "BookingID";
                cmbBookings.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading bookings: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CmbBookings_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbBookings.SelectedValue != null && cmbBookings.SelectedItem is DataRowView selectedRow)
            {
                // Update room and guest information
                lblRoomNumber.Text = "Room: " + selectedRow["RoomNumber"].ToString();
                lblGuestName.Text = "Guest: " + selectedRow["Guest_Name"].ToString();

                // Set total amount from booking
                string totalPrice = selectedRow["TotalPrice"].ToString();
                if (totalPrice.StartsWith("₱"))
                {
                    totalPrice = totalPrice.Substring(1); // Remove ₱ symbol
                }
                txtTotalAmount.Text = totalPrice;
            }
        }

        private void BtnCreate_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (cmbBookings.SelectedValue == null)
            {
                MessageBox.Show("Please select a booking!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbBookings.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
            {
                MessageBox.Show("Employee name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployeeName.Focus();
                return;
            }

            if (cmbPaymentStatus.SelectedItem == null)
            {
                MessageBox.Show("Please select a payment status!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbPaymentStatus.Focus();
                return;
            }

            try
            {
                // Get selected booking data
                DataRowView selectedRow = (DataRowView)cmbBookings.SelectedItem;
                int bookingId = Convert.ToInt32(cmbBookings.SelectedValue);
                string roomNumber = selectedRow["RoomNumber"].ToString();
                string guestName = selectedRow["Guest_Name"].ToString();
                decimal totalAmount = Convert.ToDecimal(txtTotalAmount.Text);

                // Create billing record
                DbConnection db = new DbConnection();
                bool success = db.CreateBillingRecord(
                    bookingId,
                    roomNumber,
                    guestName,
                    totalAmount,
                    txtEmployeeName.Text.Trim(),
                    cmbPaymentStatus.SelectedItem.ToString(),
                    cmbPaymentMethod.SelectedItem?.ToString(),
                    txtNotes.Text.Trim()
                );

                if (success)
                {
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to create billing record!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error creating billing record: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}