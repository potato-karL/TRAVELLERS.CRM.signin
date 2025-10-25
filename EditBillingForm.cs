using System;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class EditBillingForm : Form
    {
        private int billingId;
        private TextBox txtRoomNumber;
        private TextBox txtGuestName;
        private TextBox txtEmployeeName;
        private TextBox txtTotalAmount;
        private ComboBox cmbPaymentStatus;
        private ComboBox cmbPaymentMethod;
        private TextBox txtNotes;
        private Button btnSave;
        private Button btnCancel;

        public EditBillingForm(int billingId, string roomNumber, string guestName,
                              string employeeName, decimal totalAmount, string paymentStatus)
        {
            this.billingId = billingId;
            InitializeComponent();
            PopulateFields(roomNumber, guestName, employeeName, totalAmount, paymentStatus);
        }

        private void InitializeComponent()
        {
            this.Text = "Edit Billing Record";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterParent;
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // Create labels and controls
            Label lblRoom = new Label() { Text = "Room Number:", Location = new Point(20, 20), Size = new Size(120, 23) };
            txtRoomNumber = new TextBox() { Location = new Point(150, 20), Size = new Size(300, 23), ReadOnly = true, BackColor = Color.LightGray };

            Label lblGuest = new Label() { Text = "Guest Name:", Location = new Point(20, 60), Size = new Size(120, 23) };
            txtGuestName = new TextBox() { Location = new Point(150, 60), Size = new Size(300, 23), ReadOnly = true, BackColor = Color.LightGray };

            Label lblEmployee = new Label() { Text = "Employee Name:", Location = new Point(20, 100), Size = new Size(120, 23) };
            txtEmployeeName = new TextBox() { Location = new Point(150, 100), Size = new Size(300, 23) };

            Label lblAmount = new Label() { Text = "Total Amount:", Location = new Point(20, 140), Size = new Size(120, 23) };
            txtTotalAmount = new TextBox() { Location = new Point(150, 140), Size = new Size(300, 23) };

            Label lblPaymentStatus = new Label() { Text = "Payment Status:", Location = new Point(20, 180), Size = new Size(120, 23) };
            cmbPaymentStatus = new ComboBox() { Location = new Point(150, 180), Size = new Size(300, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblPaymentMethod = new Label() { Text = "Payment Method:", Location = new Point(20, 220), Size = new Size(120, 23) };
            cmbPaymentMethod = new ComboBox() { Location = new Point(150, 220), Size = new Size(300, 23), DropDownStyle = ComboBoxStyle.DropDownList };

            Label lblNotes = new Label() { Text = "Notes:", Location = new Point(20, 260), Size = new Size(120, 23) };
            txtNotes = new TextBox() { Location = new Point(150, 260), Size = new Size(300, 60), Multiline = true, ScrollBars = ScrollBars.Vertical };

            btnSave = new Button() { Text = "Save Changes", Location = new Point(250, 340), Size = new Size(100, 30), DialogResult = DialogResult.OK };
            btnCancel = new Button() { Text = "Cancel", Location = new Point(360, 340), Size = new Size(90, 30), DialogResult = DialogResult.Cancel };

            // Style the buttons
            btnSave.BackColor = Color.LightGreen;
            btnSave.ForeColor = Color.Black;
            btnCancel.BackColor = Color.LightCoral;
            btnCancel.ForeColor = Color.Black;

            // Add event handlers
            btnSave.Click += BtnSave_Click;
            this.Load += EditBillingForm_Load;

            // Add controls to form
            this.Controls.AddRange(new Control[] {
                lblRoom, txtRoomNumber,
                lblGuest, txtGuestName,
                lblEmployee, txtEmployeeName,
                lblAmount, txtTotalAmount,
                lblPaymentStatus, cmbPaymentStatus,
                lblPaymentMethod, cmbPaymentMethod,
                lblNotes, txtNotes,
                btnSave, btnCancel
            });
        }

        private void EditBillingForm_Load(object sender, EventArgs e)
        {
            // Populate payment status options
            cmbPaymentStatus.Items.AddRange(new string[] { "Pending", "Paid", "Partially Paid", "Refunded" });

            // Populate payment method options
            cmbPaymentMethod.Items.AddRange(new string[] { "Cash", "Credit Card", "Debit Card", "Bank Transfer", "Online Payment" });

            // Load existing billing data to populate additional fields
            LoadBillingData();
        }

        private void LoadBillingData()
        {
            try
            {
                DbConnection db = new DbConnection();
                var billingData = db.GetBillingById(billingId);

                if (billingData != null)
                {
                    // Set payment method and notes from database
                    if (billingData["PaymentMethod"] != DBNull.Value)
                        cmbPaymentMethod.SelectedItem = billingData["PaymentMethod"].ToString();

                    if (billingData["Notes"] != DBNull.Value)
                        txtNotes.Text = billingData["Notes"].ToString();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading billing data: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void PopulateFields(string roomNumber, string guestName, string employeeName,
                                  decimal totalAmount, string paymentStatus)
        {
            txtRoomNumber.Text = roomNumber;
            txtGuestName.Text = guestName;
            txtEmployeeName.Text = employeeName;
            txtTotalAmount.Text = totalAmount.ToString("F2");

            // Set payment status
            if (!string.IsNullOrEmpty(paymentStatus))
            {
                cmbPaymentStatus.SelectedItem = paymentStatus;
            }
            else
            {
                cmbPaymentStatus.SelectedItem = "Pending"; // Default status
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            // Validate inputs
            if (string.IsNullOrWhiteSpace(txtEmployeeName.Text))
            {
                MessageBox.Show("Employee name is required!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEmployeeName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtTotalAmount.Text) || !decimal.TryParse(txtTotalAmount.Text, out decimal amount))
            {
                MessageBox.Show("Please enter a valid total amount!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtTotalAmount.Focus();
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
                // Update billing record
                DbConnection db = new DbConnection();
                bool success = db.UpdateBillingRecord(
                    billingId,
                    txtEmployeeName.Text.Trim(),
                    amount,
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
                    MessageBox.Show("Failed to update billing record!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error updating billing record: {ex.Message}", "Database Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}