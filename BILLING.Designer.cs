namespace signin
{
    partial class BILLING
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelMain = new Panel();
            panelActions = new Panel();
            buttonProcessPayment = new Button();
            buttonPrintBill = new Button();
            buttonGenerateBill = new Button();
            panelTotals = new Panel();
            labelTotalAmount = new Label();
            labelTotalText = new Label();
            labelVATAmount = new Label();
            labelVATText = new Label();
            labelServiceChargeAmount = new Label();
            labelServiceChargeText = new Label();
            labelSubtotalAmount = new Label();
            labelSubtotalText = new Label();
            labelTotals = new Label();
            panelAddService = new Panel();
            buttonAddService = new Button();
            textBoxRate = new TextBox();
            labelRate = new Label();
            numericUpDownQuantity = new NumericUpDown();
            labelQuantity = new Label();
            comboBoxServices = new ComboBox();
            labelService = new Label();
            panelCharges = new Panel();
            dataGridViewCharges = new DataGridView();
            columnService = new DataGridViewTextBoxColumn();
            columnDescription = new DataGridViewTextBoxColumn();
            columnQuantity = new DataGridViewTextBoxColumn();
            columnRate = new DataGridViewTextBoxColumn();
            columnAmount = new DataGridViewTextBoxColumn();
            columnAction = new DataGridViewButtonColumn();
            labelCharges = new Label();
            panelBookingInfo = new Panel();
            textBoxGuestId = new TextBox();
            textBoxCheckInTime = new TextBox();
            labelCheckInTime = new Label();
            textBoxRoomNumber = new TextBox();
            labelRoomNumber = new Label();
            textBoxGuestName = new TextBox();
            labelGuestName = new Label();
            textBoxBookingID = new TextBox();
            labelBookingID = new Label();
            labelBookingInfo = new Label();
            panelHeader = new Panel();
            labelTitle = new Label();
            panelMain.SuspendLayout();
            panelActions.SuspendLayout();
            panelTotals.SuspendLayout();
            panelAddService.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).BeginInit();
            panelCharges.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridViewCharges).BeginInit();
            panelBookingInfo.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.AutoSize = true;
            panelMain.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            panelMain.BackColor = Color.WhiteSmoke;
            panelMain.Controls.Add(panelActions);
            panelMain.Controls.Add(panelTotals);
            panelMain.Controls.Add(panelAddService);
            panelMain.Controls.Add(panelCharges);
            panelMain.Controls.Add(panelBookingInfo);
            panelMain.Controls.Add(panelHeader);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(20);
            panelMain.Size = new Size(1267, 800);
            panelMain.TabIndex = 0;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.BorderStyle = BorderStyle.FixedSingle;
            panelActions.Controls.Add(buttonProcessPayment);
            panelActions.Controls.Add(buttonPrintBill);
            panelActions.Controls.Add(buttonGenerateBill);
            panelActions.Dock = DockStyle.Fill;
            panelActions.Location = new Point(20, 700);
            panelActions.Name = "panelActions";
            panelActions.Padding = new Padding(15);
            panelActions.Size = new Size(1227, 80);
            panelActions.TabIndex = 5;
            // 
            // buttonProcessPayment
            // 
            buttonProcessPayment.BackColor = Color.FromArgb(39, 174, 96);
            buttonProcessPayment.FlatStyle = FlatStyle.Flat;
            buttonProcessPayment.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonProcessPayment.ForeColor = Color.White;
            buttonProcessPayment.Location = new Point(690, 20);
            buttonProcessPayment.Name = "buttonProcessPayment";
            buttonProcessPayment.Size = new Size(150, 40);
            buttonProcessPayment.TabIndex = 2;
            buttonProcessPayment.Text = "Process Payment";
            buttonProcessPayment.UseVisualStyleBackColor = false;
            buttonProcessPayment.Click += buttonProcessPayment_Click;
            // 
            // buttonPrintBill
            // 
            buttonPrintBill.BackColor = Color.Gray;
            buttonPrintBill.FlatStyle = FlatStyle.Flat;
            buttonPrintBill.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonPrintBill.ForeColor = Color.White;
            buttonPrintBill.Location = new Point(520, 20);
            buttonPrintBill.Name = "buttonPrintBill";
            buttonPrintBill.Size = new Size(150, 40);
            buttonPrintBill.TabIndex = 1;
            buttonPrintBill.Text = "Print Bill";
            buttonPrintBill.UseVisualStyleBackColor = false;
            // 
            // buttonGenerateBill
            // 
            buttonGenerateBill.BackColor = Color.FromArgb(44, 62, 80);
            buttonGenerateBill.FlatStyle = FlatStyle.Flat;
            buttonGenerateBill.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonGenerateBill.ForeColor = Color.White;
            buttonGenerateBill.Location = new Point(350, 20);
            buttonGenerateBill.Name = "buttonGenerateBill";
            buttonGenerateBill.Size = new Size(150, 40);
            buttonGenerateBill.TabIndex = 0;
            buttonGenerateBill.Text = "Generate Bill";
            buttonGenerateBill.UseVisualStyleBackColor = false;
            buttonGenerateBill.Click += buttonGenerateBill_Click;
            // 
            // panelTotals
            // 
            panelTotals.BackColor = Color.White;
            panelTotals.BorderStyle = BorderStyle.FixedSingle;
            panelTotals.Controls.Add(labelTotalAmount);
            panelTotals.Controls.Add(labelTotalText);
            panelTotals.Controls.Add(labelVATAmount);
            panelTotals.Controls.Add(labelVATText);
            panelTotals.Controls.Add(labelServiceChargeAmount);
            panelTotals.Controls.Add(labelServiceChargeText);
            panelTotals.Controls.Add(labelSubtotalAmount);
            panelTotals.Controls.Add(labelSubtotalText);
            panelTotals.Controls.Add(labelTotals);
            panelTotals.Dock = DockStyle.Top;
            panelTotals.Location = new Point(20, 580);
            panelTotals.Name = "panelTotals";
            panelTotals.Padding = new Padding(15);
            panelTotals.Size = new Size(1227, 120);
            panelTotals.TabIndex = 4;
            panelTotals.Paint += panelTotals_Paint;
            // 
            // labelTotalAmount
            // 
            labelTotalAmount.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            labelTotalAmount.ForeColor = Color.Black;
            labelTotalAmount.Location = new Point(1020, 85);
            labelTotalAmount.Name = "labelTotalAmount";
            labelTotalAmount.Size = new Size(120, 30);
            labelTotalAmount.TabIndex = 8;
            labelTotalAmount.Text = "₱0.00";
            labelTotalAmount.TextAlign = ContentAlignment.MiddleRight;
            labelTotalAmount.Click += labelTotalAmount_Click;
            // 
            // labelTotalText
            // 
            labelTotalText.AutoSize = true;
            labelTotalText.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelTotalText.ForeColor = Color.Black;
            labelTotalText.Location = new Point(980, 65);
            labelTotalText.Name = "labelTotalText";
            labelTotalText.Size = new Size(73, 25);
            labelTotalText.TabIndex = 7;
            labelTotalText.Text = "TOTAL:";
            labelTotalText.Click += labelTotalText_Click;
            // 
            // labelVATAmount
            // 
            labelVATAmount.Font = new Font("Segoe UI", 10F);
            labelVATAmount.Location = new Point(875, 95);
            labelVATAmount.Name = "labelVATAmount";
            labelVATAmount.Size = new Size(75, 19);
            labelVATAmount.TabIndex = 6;
            labelVATAmount.Text = "₱0.00";
            labelVATAmount.TextAlign = ContentAlignment.MiddleRight;
            labelVATAmount.Click += labelVATAmount_Click;
            // 
            // labelVATText
            // 
            labelVATText.AutoSize = true;
            labelVATText.Font = new Font("Segoe UI", 10F);
            labelVATText.Location = new Point(750, 95);
            labelVATText.Name = "labelVATText";
            labelVATText.Size = new Size(66, 19);
            labelVATText.TabIndex = 5;
            labelVATText.Text = "VAT (2%):";
            labelVATText.Click += labelVATText_Click;
            // 
            // labelServiceChargeAmount
            // 
            labelServiceChargeAmount.Font = new Font("Segoe UI", 10F);
            labelServiceChargeAmount.Location = new Point(875, 75);
            labelServiceChargeAmount.Name = "labelServiceChargeAmount";
            labelServiceChargeAmount.Size = new Size(75, 19);
            labelServiceChargeAmount.TabIndex = 4;
            labelServiceChargeAmount.Text = "₱0.00";
            labelServiceChargeAmount.TextAlign = ContentAlignment.MiddleRight;
            labelServiceChargeAmount.Click += labelServiceChargeAmount_Click;
            // 
            // labelServiceChargeText
            // 
            labelServiceChargeText.AutoSize = true;
            labelServiceChargeText.Font = new Font("Segoe UI", 10F);
            labelServiceChargeText.Location = new Point(750, 75);
            labelServiceChargeText.Name = "labelServiceChargeText";
            labelServiceChargeText.Size = new Size(133, 19);
            labelServiceChargeText.TabIndex = 3;
            labelServiceChargeText.Text = "Service Charge (1%):";
            labelServiceChargeText.Click += labelServiceChargeText_Click;
            // 
            // labelSubtotalAmount
            // 
            labelSubtotalAmount.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelSubtotalAmount.Location = new Point(850, 55);
            labelSubtotalAmount.Name = "labelSubtotalAmount";
            labelSubtotalAmount.Size = new Size(100, 20);
            labelSubtotalAmount.TabIndex = 2;
            labelSubtotalAmount.Text = "₱0.00";
            labelSubtotalAmount.TextAlign = ContentAlignment.MiddleRight;
            labelSubtotalAmount.Click += labelSubtotalAmount_Click;
            // 
            // labelSubtotalText
            // 
            labelSubtotalText.AutoSize = true;
            labelSubtotalText.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelSubtotalText.Location = new Point(750, 55);
            labelSubtotalText.Name = "labelSubtotalText";
            labelSubtotalText.Size = new Size(72, 20);
            labelSubtotalText.TabIndex = 1;
            labelSubtotalText.Text = "Subtotal:";
            labelSubtotalText.Click += labelSubtotalText_Click;
            // 
            // labelTotals
            // 
            labelTotals.BackColor = Color.FromArgb(44, 62, 80);
            labelTotals.Dock = DockStyle.Top;
            labelTotals.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTotals.ForeColor = Color.White;
            labelTotals.Location = new Point(15, 15);
            labelTotals.Name = "labelTotals";
            labelTotals.Padding = new Padding(10, 0, 0, 0);
            labelTotals.Size = new Size(1195, 30);
            labelTotals.TabIndex = 0;
            labelTotals.Text = "BILLING TOTALS";
            labelTotals.TextAlign = ContentAlignment.MiddleLeft;
            labelTotals.Click += labelTotals_Click;
            // 
            // panelAddService
            // 
            panelAddService.BackColor = Color.White;
            panelAddService.BorderStyle = BorderStyle.FixedSingle;
            panelAddService.Controls.Add(buttonAddService);
            panelAddService.Controls.Add(textBoxRate);
            panelAddService.Controls.Add(labelRate);
            panelAddService.Controls.Add(numericUpDownQuantity);
            panelAddService.Controls.Add(labelQuantity);
            panelAddService.Controls.Add(comboBoxServices);
            panelAddService.Controls.Add(labelService);
            panelAddService.Dock = DockStyle.Top;
            panelAddService.Location = new Point(20, 500);
            panelAddService.Name = "panelAddService";
            panelAddService.Padding = new Padding(15);
            panelAddService.Size = new Size(1227, 80);
            panelAddService.TabIndex = 3;
            // 
            // buttonAddService
            // 
            buttonAddService.BackColor = Color.FromArgb(39, 174, 96);
            buttonAddService.FlatStyle = FlatStyle.Flat;
            buttonAddService.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            buttonAddService.ForeColor = Color.White;
            buttonAddService.Location = new Point(760, 20);
            buttonAddService.Name = "buttonAddService";
            buttonAddService.Size = new Size(100, 35);
            buttonAddService.TabIndex = 6;
            buttonAddService.Text = "Add Service";
            buttonAddService.UseVisualStyleBackColor = false;
            buttonAddService.Click += buttonAddService_Click;
            // 
            // textBoxRate
            // 
            textBoxRate.Font = new Font("Segoe UI", 10F);
            textBoxRate.Location = new Point(630, 25);
            textBoxRate.Name = "textBoxRate";
            textBoxRate.Size = new Size(100, 25);
            textBoxRate.TabIndex = 5;
            textBoxRate.TextChanged += textBoxRate_TextChanged;
            // 
            // labelRate
            // 
            labelRate.AutoSize = true;
            labelRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelRate.Location = new Point(580, 28);
            labelRate.Name = "labelRate";
            labelRate.Size = new Size(43, 19);
            labelRate.TabIndex = 4;
            labelRate.Text = "Rate:";
            labelRate.Click += labelRate_Click;
            // 
            // numericUpDownQuantity
            // 
            numericUpDownQuantity.Font = new Font("Segoe UI", 10F);
            numericUpDownQuantity.Location = new Point(470, 25);
            numericUpDownQuantity.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownQuantity.Name = "numericUpDownQuantity";
            numericUpDownQuantity.Size = new Size(80, 25);
            numericUpDownQuantity.TabIndex = 3;
            numericUpDownQuantity.Value = new decimal(new int[] { 1, 0, 0, 0 });
            numericUpDownQuantity.ValueChanged += numericUpDownQuantity_ValueChanged;
            // 
            // labelQuantity
            // 
            labelQuantity.AutoSize = true;
            labelQuantity.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelQuantity.Location = new Point(400, 28);
            labelQuantity.Name = "labelQuantity";
            labelQuantity.Size = new Size(70, 19);
            labelQuantity.TabIndex = 2;
            labelQuantity.Text = "Quantity:";
            labelQuantity.Click += labelQuantity_Click;
            // 
            // comboBoxServices
            // 
            comboBoxServices.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxServices.Font = new Font("Segoe UI", 10F);
            comboBoxServices.FormattingEnabled = true;
            comboBoxServices.Location = new Point(120, 25);
            comboBoxServices.Name = "comboBoxServices";
            comboBoxServices.Size = new Size(250, 25);
            comboBoxServices.TabIndex = 1;
            comboBoxServices.SelectedIndexChanged += comboBoxServices_SelectedIndexChanged;
            // 
            // labelService
            // 
            labelService.AutoSize = true;
            labelService.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelService.Location = new Point(25, 28);
            labelService.Name = "labelService";
            labelService.Size = new Size(63, 19);
            labelService.TabIndex = 0;
            labelService.Text = "Service:";
            labelService.Click += labelService_Click;
            // 
            // panelCharges
            // 
            panelCharges.BackColor = Color.White;
            panelCharges.BorderStyle = BorderStyle.FixedSingle;
            panelCharges.Controls.Add(dataGridViewCharges);
            panelCharges.Controls.Add(labelCharges);
            panelCharges.Dock = DockStyle.Top;
            panelCharges.Location = new Point(20, 200);
            panelCharges.Name = "panelCharges";
            panelCharges.Padding = new Padding(15);
            panelCharges.Size = new Size(1227, 300);
            panelCharges.TabIndex = 2;
            // 
            // dataGridViewCharges
            // 
            dataGridViewCharges.AllowUserToAddRows = false;
            dataGridViewCharges.BackgroundColor = Color.White;
            dataGridViewCharges.BorderStyle = BorderStyle.None;
            dataGridViewCharges.ColumnHeadersHeight = 40;
            dataGridViewCharges.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCharges.Columns.AddRange(new DataGridViewColumn[] { columnService, columnDescription, columnQuantity, columnRate, columnAmount, columnAction });
            dataGridViewCharges.Dock = DockStyle.Fill;
            dataGridViewCharges.GridColor = Color.LightGray;
            dataGridViewCharges.Location = new Point(15, 45);
            dataGridViewCharges.Name = "dataGridViewCharges";
            dataGridViewCharges.ReadOnly = true;
            dataGridViewCharges.RowHeadersVisible = false;
            dataGridViewCharges.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridViewCharges.Size = new Size(1195, 238);
            dataGridViewCharges.TabIndex = 1;
            dataGridViewCharges.CellContentClick += dataGridViewCharges_CellContentClick;
            // 
            // columnService
            // 
            columnService.HeaderText = "Service/Item";
            columnService.Name = "columnService";
            columnService.ReadOnly = true;
            columnService.Width = 200;
            // 
            // columnDescription
            // 
            columnDescription.HeaderText = "Description";
            columnDescription.Name = "columnDescription";
            columnDescription.ReadOnly = true;
            columnDescription.Width = 300;
            // 
            // columnQuantity
            // 
            columnQuantity.HeaderText = "Qty";
            columnQuantity.Name = "columnQuantity";
            columnQuantity.ReadOnly = true;
            columnQuantity.Width = 80;
            // 
            // columnRate
            // 
            columnRate.HeaderText = "Rate";
            columnRate.Name = "columnRate";
            columnRate.ReadOnly = true;
            columnRate.Width = 120;
            // 
            // columnAmount
            // 
            columnAmount.HeaderText = "Amount";
            columnAmount.Name = "columnAmount";
            columnAmount.ReadOnly = true;
            columnAmount.Width = 120;
            // 
            // columnAction
            // 
            columnAction.HeaderText = "Action";
            columnAction.Name = "columnAction";
            columnAction.ReadOnly = true;
            columnAction.Text = "Remove";
            columnAction.UseColumnTextForButtonValue = true;
            columnAction.Width = 80;
            // 
            // labelCharges
            // 
            labelCharges.BackColor = Color.FromArgb(44, 62, 80);
            labelCharges.Dock = DockStyle.Top;
            labelCharges.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelCharges.ForeColor = Color.White;
            labelCharges.Location = new Point(15, 15);
            labelCharges.Name = "labelCharges";
            labelCharges.Padding = new Padding(10, 0, 0, 0);
            labelCharges.Size = new Size(1195, 30);
            labelCharges.TabIndex = 0;
            labelCharges.Text = "CHARGES BREAKDOWN";
            labelCharges.TextAlign = ContentAlignment.MiddleLeft;
            labelCharges.Click += labelCharges_Click;
            // 
            // panelBookingInfo
            // 
            panelBookingInfo.BackColor = Color.White;
            panelBookingInfo.BorderStyle = BorderStyle.FixedSingle;
            panelBookingInfo.Controls.Add(textBoxGuestId);
            panelBookingInfo.Controls.Add(textBoxCheckInTime);
            panelBookingInfo.Controls.Add(labelCheckInTime);
            panelBookingInfo.Controls.Add(textBoxRoomNumber);
            panelBookingInfo.Controls.Add(labelRoomNumber);
            panelBookingInfo.Controls.Add(textBoxGuestName);
            panelBookingInfo.Controls.Add(labelGuestName);
            panelBookingInfo.Controls.Add(textBoxBookingID);
            panelBookingInfo.Controls.Add(labelBookingID);
            panelBookingInfo.Controls.Add(labelBookingInfo);
            panelBookingInfo.Dock = DockStyle.Top;
            panelBookingInfo.Location = new Point(20, 80);
            panelBookingInfo.Name = "panelBookingInfo";
            panelBookingInfo.Padding = new Padding(15);
            panelBookingInfo.Size = new Size(1227, 120);
            panelBookingInfo.TabIndex = 1;
            panelBookingInfo.Paint += panelBookingInfo_Paint;
            // 
            // textBoxGuestId
            // 
            textBoxGuestId.Location = new Point(18, 91);
            textBoxGuestId.Name = "textBoxGuestId";
            textBoxGuestId.Size = new Size(100, 23);
            textBoxGuestId.TabIndex = 1;
            textBoxGuestId.Visible = false;
            // 
            // textBoxCheckInTime
            // 
            textBoxCheckInTime.Font = new Font("Segoe UI", 10F);
            textBoxCheckInTime.Location = new Point(1002, 63);
            textBoxCheckInTime.Name = "textBoxCheckInTime";
            textBoxCheckInTime.ReadOnly = true;
            textBoxCheckInTime.Size = new Size(100, 25);
            textBoxCheckInTime.TabIndex = 8;
            textBoxCheckInTime.TextChanged += textBoxCheckInTime_TextChanged;
            // 
            // labelCheckInTime
            // 
            labelCheckInTime.AutoSize = true;
            labelCheckInTime.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelCheckInTime.Location = new Point(889, 63);
            labelCheckInTime.Name = "labelCheckInTime";
            labelCheckInTime.Size = new Size(107, 19);
            labelCheckInTime.TabIndex = 7;
            labelCheckInTime.Text = "Check-in Time:";
            labelCheckInTime.Click += labelCheckInTime_Click;
            // 
            // textBoxRoomNumber
            // 
            textBoxRoomNumber.Font = new Font("Segoe UI", 10F);
            textBoxRoomNumber.Location = new Point(764, 63);
            textBoxRoomNumber.Name = "textBoxRoomNumber";
            textBoxRoomNumber.ReadOnly = true;
            textBoxRoomNumber.Size = new Size(100, 25);
            textBoxRoomNumber.TabIndex = 6;
            textBoxRoomNumber.TextChanged += textBoxRoomNumber_TextChanged;
            // 
            // labelRoomNumber
            // 
            labelRoomNumber.AutoSize = true;
            labelRoomNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelRoomNumber.Location = new Point(650, 63);
            labelRoomNumber.Name = "labelRoomNumber";
            labelRoomNumber.Size = new Size(113, 19);
            labelRoomNumber.TabIndex = 5;
            labelRoomNumber.Text = "Room Number:";
            labelRoomNumber.Click += labelRoomNumber_Click;
            // 
            // textBoxGuestName
            // 
            textBoxGuestName.Font = new Font("Segoe UI", 10F);
            textBoxGuestName.Location = new Point(444, 63);
            textBoxGuestName.Name = "textBoxGuestName";
            textBoxGuestName.ReadOnly = true;
            textBoxGuestName.Size = new Size(200, 25);
            textBoxGuestName.TabIndex = 4;
            textBoxGuestName.TextChanged += textBoxGuestName_TextChanged;
            // 
            // labelGuestName
            // 
            labelGuestName.AutoSize = true;
            labelGuestName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelGuestName.Location = new Point(340, 63);
            labelGuestName.Name = "labelGuestName";
            labelGuestName.Size = new Size(94, 19);
            labelGuestName.TabIndex = 3;
            labelGuestName.Text = "Guest Name:";
            labelGuestName.Click += labelGuestName_Click;
            // 
            // textBoxBookingID
            // 
            textBoxBookingID.Font = new Font("Segoe UI", 10F);
            textBoxBookingID.Location = new Point(120, 60);
            textBoxBookingID.Name = "textBoxBookingID";
            textBoxBookingID.ReadOnly = true;
            textBoxBookingID.Size = new Size(200, 25);
            textBoxBookingID.TabIndex = 2;
            textBoxBookingID.TextChanged += textBoxBookingID_TextChanged;
            // 
            // labelBookingID
            // 
            labelBookingID.AutoSize = true;
            labelBookingID.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelBookingID.Location = new Point(25, 63);
            labelBookingID.Name = "labelBookingID";
            labelBookingID.Size = new Size(87, 19);
            labelBookingID.TabIndex = 1;
            labelBookingID.Text = "Booking ID:";
            labelBookingID.Click += labelBookingID_Click;
            // 
            // labelBookingInfo
            // 
            labelBookingInfo.BackColor = Color.FromArgb(44, 62, 80);
            labelBookingInfo.Dock = DockStyle.Top;
            labelBookingInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelBookingInfo.ForeColor = Color.White;
            labelBookingInfo.Location = new Point(15, 15);
            labelBookingInfo.Name = "labelBookingInfo";
            labelBookingInfo.Padding = new Padding(10, 0, 0, 0);
            labelBookingInfo.Size = new Size(1195, 30);
            labelBookingInfo.TabIndex = 0;
            labelBookingInfo.Text = "BOOKING INFORMATION";
            labelBookingInfo.TextAlign = ContentAlignment.MiddleLeft;
            labelBookingInfo.Click += labelBookingInfo_Click;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(44, 62, 80);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(20, 20);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1227, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.Dock = DockStyle.Fill;
            labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(1227, 60);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "BILLING MANAGEMENT";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Click += labelTitle_Click;
            // 
            // BILLING
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1267, 800);
            Controls.Add(panelMain);
            Name = "BILLING";
            Text = "Billing Management";
            WindowState = FormWindowState.Maximized;
            panelMain.ResumeLayout(false);
            panelActions.ResumeLayout(false);
            panelTotals.ResumeLayout(false);
            panelTotals.PerformLayout();
            panelAddService.ResumeLayout(false);
            panelAddService.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numericUpDownQuantity).EndInit();
            panelCharges.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridViewCharges).EndInit();
            panelBookingInfo.ResumeLayout(false);
            panelBookingInfo.PerformLayout();
            panelHeader.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelBookingInfo;
        private System.Windows.Forms.TextBox textBoxCheckInTime;
        private System.Windows.Forms.Label labelCheckInTime;
        private System.Windows.Forms.TextBox textBoxRoomNumber;
        private System.Windows.Forms.Label labelRoomNumber;
        private System.Windows.Forms.TextBox textBoxGuestName;
        private System.Windows.Forms.Label labelGuestName;
        private System.Windows.Forms.TextBox textBoxBookingID;
        private System.Windows.Forms.Label labelBookingID;
        private System.Windows.Forms.Label labelBookingInfo;
        private System.Windows.Forms.Panel panelCharges;
        private System.Windows.Forms.DataGridView dataGridViewCharges;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnService;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnDescription;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnRate;
        private System.Windows.Forms.DataGridViewTextBoxColumn columnAmount;
        private System.Windows.Forms.DataGridViewButtonColumn columnAction;
        private System.Windows.Forms.Label labelCharges;
        private System.Windows.Forms.Panel panelAddService;
        private System.Windows.Forms.Button buttonAddService;
        private System.Windows.Forms.TextBox textBoxRate;
        private System.Windows.Forms.Label labelRate;
        private System.Windows.Forms.NumericUpDown numericUpDownQuantity;
        private System.Windows.Forms.Label labelQuantity;
        private System.Windows.Forms.ComboBox comboBoxServices;
        private System.Windows.Forms.Label labelService;
        private System.Windows.Forms.Panel panelTotals;
        private System.Windows.Forms.Label labelTotalAmount;
        private System.Windows.Forms.Label labelTotalText;
        private System.Windows.Forms.Label labelVATAmount;
        private System.Windows.Forms.Label labelVATText;
        private System.Windows.Forms.Label labelServiceChargeAmount;
        private System.Windows.Forms.Label labelServiceChargeText;
        private System.Windows.Forms.Label labelSubtotalAmount;
        private System.Windows.Forms.Label labelSubtotalText;
        private System.Windows.Forms.Label labelTotals;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button buttonProcessPayment;
        private System.Windows.Forms.Button buttonPrintBill;
        private System.Windows.Forms.Button buttonGenerateBill;
        private TextBox textBoxGuestId;
    }
}