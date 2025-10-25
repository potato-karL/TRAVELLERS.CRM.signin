using System;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    partial class PAYMENT : Form
    {
        private System.ComponentModel.IContainer components = null;

        private Label lblTitle, lblGuest, lblMode, lblCheckIn, lblCheckOut, lblTotal, lblReference, lblNote;
        private TextBox txtGuestName, txtTotalPrice, txtReference, txtChange, txtAmountReceived;
        private ComboBox cmbMode;
        private DateTimePicker dtpCheckIn, dtpCheckOut;
        private Button btnConfirm;
        private Panel panelPayment;
        private Label label2, label1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblTitle = new Label();
            panelPayment = new Panel();
            txtChange = new TextBox();
            label2 = new Label();
            label1 = new Label();
            txtAmountReceived = new TextBox();
            lblGuest = new Label();
            txtGuestName = new TextBox();
            lblMode = new Label();
            cmbMode = new ComboBox();
            lblCheckIn = new Label();
            dtpCheckIn = new DateTimePicker();
            lblCheckOut = new Label();
            dtpCheckOut = new DateTimePicker();
            lblTotal = new Label();
            txtTotalPrice = new TextBox();
            lblReference = new Label();
            txtReference = new TextBox();
            lblNote = new Label();
            btnConfirm = new Button();
            panelPayment.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.BackColor = Color.FromArgb(44, 62, 80);
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(0, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(595, 80);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "💳 Payment Form";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelPayment
            // 
            panelPayment.BackColor = Color.WhiteSmoke;
            panelPayment.BorderStyle = BorderStyle.FixedSingle;
            panelPayment.Controls.Add(txtChange);
            panelPayment.Controls.Add(label2);
            panelPayment.Controls.Add(label1);
            panelPayment.Controls.Add(txtAmountReceived);
            panelPayment.Controls.Add(lblGuest);
            panelPayment.Controls.Add(txtGuestName);
            panelPayment.Controls.Add(lblMode);
            panelPayment.Controls.Add(cmbMode);
            panelPayment.Controls.Add(lblCheckIn);
            panelPayment.Controls.Add(dtpCheckIn);
            panelPayment.Controls.Add(lblCheckOut);
            panelPayment.Controls.Add(dtpCheckOut);
            panelPayment.Controls.Add(lblTotal);
            panelPayment.Controls.Add(txtTotalPrice);
            panelPayment.Controls.Add(lblReference);
            panelPayment.Controls.Add(txtReference);
            panelPayment.Controls.Add(lblNote);
            panelPayment.Controls.Add(btnConfirm);
            panelPayment.Location = new Point(40, 100);
            panelPayment.Name = "panelPayment";
            panelPayment.Padding = new Padding(20);
            panelPayment.Size = new Size(496, 524);
            panelPayment.TabIndex = 1;
            // 
            // txtChange
            // 
            txtChange.Font = new Font("Segoe UI", 11F);
            txtChange.Location = new Point(250, 278);
            txtChange.Name = "txtChange";
            txtChange.ReadOnly = true;
            txtChange.Size = new Size(170, 27);
            txtChange.TabIndex = 17;
            // 
            // label2
            // 
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = SystemColors.ActiveCaptionText;
            label2.Location = new Point(250, 252);
            label2.Name = "label2";
            label2.Size = new Size(100, 23);
            label2.TabIndex = 18;
            label2.Text = "Total Change:";
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = SystemColors.ActiveCaptionText;
            label1.Location = new Point(30, 252);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 19;
            label1.Text = "Amount Received (₱)";
            // 
            // txtAmountReceived
            // 
            txtAmountReceived.Font = new Font("Segoe UI", 11F);
            txtAmountReceived.Location = new Point(30, 278);
            txtAmountReceived.Name = "txtAmountReceived";
            txtAmountReceived.Size = new Size(152, 27);
            txtAmountReceived.TabIndex = 20;
            txtAmountReceived.TextChanged += txtAmountReceived_TextChanged;
            // 
            // lblGuest
            // 
            lblGuest.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblGuest.ForeColor = SystemColors.ActiveCaptionText;
            lblGuest.Location = new Point(30, 8);
            lblGuest.Name = "lblGuest";
            lblGuest.Size = new Size(100, 23);
            lblGuest.TabIndex = 21;
            lblGuest.Text = "Guest Name";
            // 
            // txtGuestName
            // 
            txtGuestName.Font = new Font("Segoe UI", 11F);
            txtGuestName.Location = new Point(30, 34);
            txtGuestName.Name = "txtGuestName";
            txtGuestName.Size = new Size(420, 27);
            txtGuestName.TabIndex = 22;
            // 
            // lblMode
            // 
            lblMode.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblMode.ForeColor = SystemColors.ActiveCaptionText;
            lblMode.Location = new Point(30, 64);
            lblMode.Name = "lblMode";
            lblMode.Size = new Size(100, 23);
            lblMode.TabIndex = 23;
            lblMode.Text = "Mode of Payment";
            // 
            // cmbMode
            // 
            cmbMode.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbMode.Items.AddRange(new object[] { "Cash", "GCash", "PayMaya", "Bank Transfer (BDO/BPI)", "Others" });
            cmbMode.Location = new Point(30, 90);
            cmbMode.Name = "cmbMode";
            cmbMode.Size = new Size(420, 23);
            cmbMode.TabIndex = 24;
            // 
            // lblCheckIn
            // 
            lblCheckIn.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCheckIn.ForeColor = SystemColors.ActiveCaptionText;
            lblCheckIn.Location = new Point(30, 125);
            lblCheckIn.Name = "lblCheckIn";
            lblCheckIn.Size = new Size(100, 23);
            lblCheckIn.TabIndex = 25;
            lblCheckIn.Text = "Check-in Date";
            // 
            // dtpCheckIn
            // 
            dtpCheckIn.Location = new Point(30, 151);
            dtpCheckIn.Name = "dtpCheckIn";
            dtpCheckIn.Size = new Size(200, 23);
            dtpCheckIn.TabIndex = 26;
            // 
            // lblCheckOut
            // 
            lblCheckOut.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblCheckOut.ForeColor = SystemColors.ActiveCaptionText;
            lblCheckOut.Location = new Point(250, 125);
            lblCheckOut.Name = "lblCheckOut";
            lblCheckOut.Size = new Size(100, 23);
            lblCheckOut.TabIndex = 27;
            lblCheckOut.Text = "Check-out Date";
            // 
            // dtpCheckOut
            // 
            dtpCheckOut.Location = new Point(250, 151);
            dtpCheckOut.Name = "dtpCheckOut";
            dtpCheckOut.Size = new Size(200, 23);
            dtpCheckOut.TabIndex = 28;
            // 
            // lblTotal
            // 
            lblTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotal.ForeColor = SystemColors.ActiveCaptionText;
            lblTotal.Location = new Point(30, 186);
            lblTotal.Name = "lblTotal";
            lblTotal.Size = new Size(100, 23);
            lblTotal.TabIndex = 29;
            lblTotal.Text = "Total Price (₱)";
            // 
            // txtTotalPrice
            // 
            txtTotalPrice.Font = new Font("Segoe UI", 11F);
            txtTotalPrice.Location = new Point(30, 212);
            txtTotalPrice.Name = "txtTotalPrice";
            txtTotalPrice.Size = new Size(420, 27);
            txtTotalPrice.TabIndex = 30;
            // 
            // lblReference
            // 
            lblReference.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblReference.ForeColor = SystemColors.ActiveCaptionText;
            lblReference.Location = new Point(30, 345);
            lblReference.Name = "lblReference";
            lblReference.Size = new Size(100, 23);
            lblReference.TabIndex = 31;
            lblReference.Text = "Reference Number";
            // 
            // txtReference
            // 
            txtReference.Font = new Font("Segoe UI", 11F);
            txtReference.Location = new Point(23, 371);
            txtReference.Name = "txtReference";
            txtReference.Size = new Size(420, 27);
            txtReference.TabIndex = 32;
            // 
            // lblNote
            // 
            lblNote.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblNote.ForeColor = Color.DimGray;
            lblNote.Location = new Point(23, 424);
            lblNote.Name = "lblNote";
            lblNote.Size = new Size(420, 40);
            lblNote.TabIndex = 33;
            lblNote.Text = "💡 Please present proof of payment upon check-in if using GCash, PayMaya, or Bank Transfer.";
            // 
            // btnConfirm
            // 
            btnConfirm.BackColor = Color.FromArgb(44, 62, 80);
            btnConfirm.Cursor = Cursors.Hand;
            btnConfirm.FlatAppearance.BorderSize = 0;
            btnConfirm.FlatStyle = FlatStyle.Flat;
            btnConfirm.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnConfirm.ForeColor = Color.White;
            btnConfirm.Location = new Point(23, 467);
            btnConfirm.Name = "btnConfirm";
            btnConfirm.Size = new Size(420, 45);
            btnConfirm.TabIndex = 34;
            btnConfirm.Text = "✅ Confirm Payment";
            btnConfirm.UseVisualStyleBackColor = false;
            // 
            // PAYMENT
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(595, 650);
            Controls.Add(lblTitle);
            Controls.Add(panelPayment);
            Name = "PAYMENT";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Payment";
            Load += PAYMENT_Load;
            panelPayment.ResumeLayout(false);
            panelPayment.PerformLayout();
            ResumeLayout(false);
        }
    }
}
