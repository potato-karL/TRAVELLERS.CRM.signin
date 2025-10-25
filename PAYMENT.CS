using System;
using System.Globalization;
using System.Windows.Forms;

namespace signin
{
    public partial class PAYMENT : Form
    {
        // --- Private fields to store data passed from CHECKED_INN ---
        private int checkInId;
        private string guestName;
        private string roomNumber;
        private string hourlyRate;
        private decimal billingTotal;
        private int guestId;
        private string bookingNo;

        // --- Default constructor (Designer support) ---
        public PAYMENT()
        {
            InitializeComponent();
            InitializeCustomControls();
        }

        // --- Constructor with parameters ---
        public PAYMENT(int checkInId, string guestName, string roomNumber, string hourlyRate, decimal billingTotal, int guestId, string bookingNo)
        {
            InitializeComponent();
            InitializeCustomControls();

            this.checkInId = checkInId;
            this.guestName = guestName;
            this.roomNumber = roomNumber;
            this.hourlyRate = hourlyRate;
            this.billingTotal = billingTotal;
            this.guestId = guestId;
            this.bookingNo = bookingNo;
        }

        // --- Custom initialization for controls ---
        private void InitializeCustomControls()
        {
            // Add items to ComboBox
            cmbMode.Items.Clear();
            cmbMode.Items.AddRange(new string[] { "Cash", "GCash", "PayMaya" });
            cmbMode.SelectedIndex = 0;

            // Hook button event
            btnConfirm.Click += btnConfirm_Click;
            txtAmountReceived.TextChanged += txtAmountReceived_TextChanged;
        }

        // --- Load event ---
        private void PAYMENT_Load(object sender, EventArgs e)
        {
            txtGuestName.Text = this.guestName;
            txtReference.Text = $"REF-{guestId}-{bookingNo}";
            dtpCheckIn.Value = DateTime.Now;
            dtpCheckOut.Value = DateTime.Now;

            decimal finalTotal = billingTotal;

            // Add hourly rate if present
            if (!string.IsNullOrEmpty(hourlyRate) && hourlyRate.Contains("₱"))
            {
                string[] parts = hourlyRate.Split('₱');
                if (parts.Length > 1 && decimal.TryParse(parts[1].Trim(), out decimal hourlyAmount))
                    finalTotal += hourlyAmount;
            }

            txtTotalPrice.Text = finalTotal.ToString("N2");
        }

        // --- Confirm Payment Button ---
        private void btnConfirm_Click(object sender, EventArgs e)
        {
            try
            {
                // --- Validation ---
                if (string.IsNullOrWhiteSpace(txtGuestName.Text))
                {
                    MessageBox.Show("Guest name is required.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cmbMode.SelectedItem == null)
                {
                    MessageBox.Show("Please select a payment mode.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string mode = cmbMode.SelectedItem.ToString();

                // Reference required for e-wallet
                if ((mode == "GCash" || mode == "PayMaya") && string.IsNullOrWhiteSpace(txtReference.Text))
                {
                    MessageBox.Show("Reference number is required for e-wallet payments.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Parse total and received amount
                if (!decimal.TryParse(txtTotalPrice.Text, out decimal totalPrice))
                {
                    MessageBox.Show("Invalid total price.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (!decimal.TryParse(txtAmountReceived.Text, out decimal amountReceived))
                {
                    MessageBox.Show("Please enter a valid amount received.", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // --- Check if received amount is less than total ---
                if (amountReceived < totalPrice)
                {
                    MessageBox.Show(
                        "Insufficient payment. The amount received is less than the total price.",
                        "Payment Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );
                    return;
                }

                // --- Process Payment ---
                DbConnection db = new DbConnection();
                bool success = db.ProcessCheckOut(checkInId, guestName, mode, totalPrice, txtReference.Text);

                if (success)
                {
                    MessageBox.Show("Payment successful and guest has been checked out!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Failed to process payment.", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // --- Calculate change in real-time ---
        private void txtAmountReceived_TextChanged(object sender, EventArgs e)
        {
            if (decimal.TryParse(txtTotalPrice.Text, out decimal total) &&
                decimal.TryParse(txtAmountReceived.Text, out decimal received))
            {
                decimal change = received - total;
                txtChange.Text = change >= 0 ? change.ToString("N2") : "0.00";
            }
            else
            {
                txtChange.Text = "0.00";
            }
        }

        // --- Optional Paint/Label events ---
        private void panelPayment_Paint(object sender, PaintEventArgs e) { }
        private void label2_Click(object sender, EventArgs e) { }
    }
}
