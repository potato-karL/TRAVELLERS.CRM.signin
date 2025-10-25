namespace signin
{
    partial class CHECK_IN
    {
        private System.ComponentModel.IContainer components = null;

        // Remove any existing dgvBookings declaration from your .cs file
        // and use only this one declaration:
        private System.Windows.Forms.DataGridView dgvBookings;

        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Panel panelGuestInfo;
        private System.Windows.Forms.Label labelGuestInfo;
        private System.Windows.Forms.TextBox txtbx_connum_checkin;
        private System.Windows.Forms.Label labelConfirmationNumber;
        private System.Windows.Forms.ComboBox cmbx_gname_checkin;
        private System.Windows.Forms.Label labelGuestName;
        private System.Windows.Forms.TextBox txtbx_contnum_checkin;
        private System.Windows.Forms.Label labelContactNumber;
        private System.Windows.Forms.Panel panelBookingDetails;
        private System.Windows.Forms.Label labelBookingDetails;
        private System.Windows.Forms.ComboBox cmbx_roomnum_checkin;
        private System.Windows.Forms.Label labelRoomNumber;
        private System.Windows.Forms.ComboBox cmbx_roomrate_checkin;
        private System.Windows.Forms.Label labelRoomRate;
        private System.Windows.Forms.TextBox txtbx_totalprice_checkin;
        private System.Windows.Forms.Label labelTotalPrice;
        private System.Windows.Forms.Panel panelDateTime;
        private System.Windows.Forms.Label labelDateTimeInfo;
        private System.Windows.Forms.TextBox txtbx_checkindate_checkin;
        private System.Windows.Forms.Label labelCheckInDate;
        private System.Windows.Forms.DateTimePicker dtpCheckInTime;
        private System.Windows.Forms.Label labelCheckInTime;
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button buttonConfirm;
        private System.Windows.Forms.Button buttonClear;
        private System.Windows.Forms.Button buttonCancel;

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
            dgvBookings = new DataGridView();
            panelActions = new Panel();
            buttonCancel = new Button();
            buttonClear = new Button();
            buttonConfirm = new Button();
            panelDateTime = new Panel();
            dtpCheckInTime = new DateTimePicker();
            labelCheckInTime = new Label();
            txtbx_checkindate_checkin = new TextBox();
            labelCheckInDate = new Label();
            labelDateTimeInfo = new Label();
            panelBookingDetails = new Panel();
            txtbx_totalprice_checkin = new TextBox();
            labelTotalPrice = new Label();
            cmbx_roomrate_checkin = new ComboBox();
            labelRoomRate = new Label();
            cmbx_roomnum_checkin = new ComboBox();
            labelRoomNumber = new Label();
            labelBookingDetails = new Label();
            panelGuestInfo = new Panel();
            txtbx_contnum_checkin = new TextBox();
            labelContactNumber = new Label();
            cmbx_gname_checkin = new ComboBox();
            labelGuestName = new Label();
            txtbx_connum_checkin = new TextBox();
            labelConfirmationNumber = new Label();
            labelGuestInfo = new Label();
            panelHeader = new Panel();
            labelTitle = new Label();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            panelActions.SuspendLayout();
            panelDateTime.SuspendLayout();
            panelBookingDetails.SuspendLayout();
            panelGuestInfo.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panelMain.BackColor = Color.WhiteSmoke;
            panelMain.BorderStyle = BorderStyle.FixedSingle;
            panelMain.Controls.Add(dgvBookings);
            panelMain.Controls.Add(panelActions);
            panelMain.Controls.Add(panelDateTime);
            panelMain.Controls.Add(panelBookingDetails);
            panelMain.Controls.Add(panelGuestInfo);
            panelMain.Controls.Add(panelHeader);
            panelMain.Location = new Point(0, -13);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(20);
            panelMain.Size = new Size(1189, 813);
            panelMain.TabIndex = 0;
            // 
            // dgvBookings
            // 
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.BackgroundColor = Color.White;
            dgvBookings.BorderStyle = BorderStyle.None;
            dgvBookings.ColumnHeadersHeight = 35;
            dgvBookings.Dock = DockStyle.Fill;
            dgvBookings.GridColor = Color.LightGray;
            dgvBookings.Location = new Point(20, 500);
            dgvBookings.Name = "dgvBookings";
            dgvBookings.ReadOnly = true;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.Size = new Size(1147, 291);
            dgvBookings.TabIndex = 5;
            dgvBookings.CellContentClick += dgvBookings_CellContentClick;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.BorderStyle = BorderStyle.FixedSingle;
            panelActions.Controls.Add(buttonCancel);
            panelActions.Controls.Add(buttonClear);
            panelActions.Controls.Add(buttonConfirm);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(20, 420);
            panelActions.Name = "panelActions";
            panelActions.Padding = new Padding(15);
            panelActions.Size = new Size(1147, 80);
            panelActions.TabIndex = 4;
            panelActions.Paint += panelActions_Paint;
            // 
            // buttonCancel
            // 
            buttonCancel.BackColor = Color.White;
            buttonCancel.FlatStyle = FlatStyle.Flat;
            buttonCancel.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonCancel.ForeColor = Color.Black;
            buttonCancel.Location = new Point(306, 18);
            buttonCancel.Name = "buttonCancel";
            buttonCancel.Size = new Size(131, 45);
            buttonCancel.TabIndex = 2;
            buttonCancel.Text = "Cancel";
            buttonCancel.UseVisualStyleBackColor = false;
            buttonCancel.Click += buttonCancel_Click;
            // 
            // buttonClear
            // 
            buttonClear.BackColor = Color.FromArgb(44, 62, 80);
            buttonClear.FlatStyle = FlatStyle.Flat;
            buttonClear.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            buttonClear.ForeColor = Color.White;
            buttonClear.Location = new Point(169, 17);
            buttonClear.Name = "buttonClear";
            buttonClear.Size = new Size(131, 45);
            buttonClear.TabIndex = 1;
            buttonClear.Text = "Clear Form";
            buttonClear.UseVisualStyleBackColor = false;
            buttonClear.Click += buttonClear_Click;
            // 
            // buttonConfirm
            // 
            buttonConfirm.BackColor = Color.FromArgb(39, 174, 96);
            buttonConfirm.FlatStyle = FlatStyle.Flat;
            buttonConfirm.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            buttonConfirm.ForeColor = Color.White;
            buttonConfirm.Location = new Point(25, 17);
            buttonConfirm.Name = "buttonConfirm";
            buttonConfirm.Size = new Size(131, 45);
            buttonConfirm.TabIndex = 0;
            buttonConfirm.Text = "confirm";
            buttonConfirm.UseVisualStyleBackColor = false;
            buttonConfirm.Click += button1_Click;
            // 
            // panelDateTime
            // 
            panelDateTime.BackColor = Color.White;
            panelDateTime.BorderStyle = BorderStyle.FixedSingle;
            panelDateTime.Controls.Add(dtpCheckInTime);
            panelDateTime.Controls.Add(labelCheckInTime);
            panelDateTime.Controls.Add(txtbx_checkindate_checkin);
            panelDateTime.Controls.Add(labelCheckInDate);
            panelDateTime.Controls.Add(labelDateTimeInfo);
            panelDateTime.Dock = DockStyle.Top;
            panelDateTime.Location = new Point(20, 320);
            panelDateTime.Name = "panelDateTime";
            panelDateTime.Padding = new Padding(15);
            panelDateTime.Size = new Size(1147, 100);
            panelDateTime.TabIndex = 3;
            panelDateTime.Paint += panelDateTime_Paint;
            // 
            // dtpCheckInTime
            // 
            dtpCheckInTime.CustomFormat = "HH:mm:ss";
            dtpCheckInTime.Font = new Font("Segoe UI", 10F);
            dtpCheckInTime.Format = DateTimePickerFormat.Time;
            dtpCheckInTime.Location = new Point(463, 58);
            dtpCheckInTime.Name = "dtpCheckInTime";
            dtpCheckInTime.ShowUpDown = true;
            dtpCheckInTime.Size = new Size(120, 25);
            dtpCheckInTime.TabIndex = 4;
            // 
            // labelCheckInTime
            // 
            labelCheckInTime.AutoSize = true;
            labelCheckInTime.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelCheckInTime.Location = new Point(350, 58);
            labelCheckInTime.Name = "labelCheckInTime";
            labelCheckInTime.Size = new Size(107, 19);
            labelCheckInTime.TabIndex = 3;
            labelCheckInTime.Text = "Check-in Time:";
            // 
            // txtbx_checkindate_checkin
            // 
            txtbx_checkindate_checkin.Font = new Font("Segoe UI", 10F);
            txtbx_checkindate_checkin.Location = new Point(150, 55);
            txtbx_checkindate_checkin.Name = "txtbx_checkindate_checkin";
            txtbx_checkindate_checkin.Size = new Size(150, 25);
            txtbx_checkindate_checkin.TabIndex = 2;
            // 
            // labelCheckInDate
            // 
            labelCheckInDate.AutoSize = true;
            labelCheckInDate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelCheckInDate.Location = new Point(25, 58);
            labelCheckInDate.Name = "labelCheckInDate";
            labelCheckInDate.Size = new Size(105, 19);
            labelCheckInDate.TabIndex = 1;
            labelCheckInDate.Text = "Check-in Date:";
            // 
            // labelDateTimeInfo
            // 
            labelDateTimeInfo.BackColor = Color.FromArgb(44, 62, 80);
            labelDateTimeInfo.Dock = DockStyle.Top;
            labelDateTimeInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelDateTimeInfo.ForeColor = Color.White;
            labelDateTimeInfo.Location = new Point(15, 15);
            labelDateTimeInfo.Name = "labelDateTimeInfo";
            labelDateTimeInfo.Padding = new Padding(10, 0, 0, 0);
            labelDateTimeInfo.Size = new Size(1115, 30);
            labelDateTimeInfo.TabIndex = 0;
            labelDateTimeInfo.Text = "DATE & TIME INFORMATION";
            labelDateTimeInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelBookingDetails
            // 
            panelBookingDetails.BackColor = Color.White;
            panelBookingDetails.BorderStyle = BorderStyle.FixedSingle;
            panelBookingDetails.Controls.Add(txtbx_totalprice_checkin);
            panelBookingDetails.Controls.Add(labelTotalPrice);
            panelBookingDetails.Controls.Add(cmbx_roomrate_checkin);
            panelBookingDetails.Controls.Add(labelRoomRate);
            panelBookingDetails.Controls.Add(cmbx_roomnum_checkin);
            panelBookingDetails.Controls.Add(labelRoomNumber);
            panelBookingDetails.Controls.Add(labelBookingDetails);
            panelBookingDetails.Dock = DockStyle.Top;
            panelBookingDetails.Location = new Point(20, 200);
            panelBookingDetails.Name = "panelBookingDetails";
            panelBookingDetails.Padding = new Padding(15);
            panelBookingDetails.Size = new Size(1147, 120);
            panelBookingDetails.TabIndex = 2;
            // 
            // txtbx_totalprice_checkin
            // 
            txtbx_totalprice_checkin.BackColor = Color.White;
            txtbx_totalprice_checkin.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            txtbx_totalprice_checkin.ForeColor = Color.White;
            txtbx_totalprice_checkin.Location = new Point(780, 55);
            txtbx_totalprice_checkin.Name = "txtbx_totalprice_checkin";
            txtbx_totalprice_checkin.ReadOnly = true;
            txtbx_totalprice_checkin.Size = new Size(150, 32);
            txtbx_totalprice_checkin.TabIndex = 6;
            txtbx_totalprice_checkin.TextAlign = HorizontalAlignment.Center;
            // 
            // labelTotalPrice
            // 
            labelTotalPrice.AutoSize = true;
            labelTotalPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelTotalPrice.ForeColor = Color.FromArgb(44, 62, 80);
            labelTotalPrice.Location = new Point(680, 62);
            labelTotalPrice.Name = "labelTotalPrice";
            labelTotalPrice.Size = new Size(94, 21);
            labelTotalPrice.TabIndex = 5;
            labelTotalPrice.Text = "Total Price:";
            // 
            // cmbx_roomrate_checkin
            // 
            cmbx_roomrate_checkin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbx_roomrate_checkin.Font = new Font("Segoe UI", 10F);
            cmbx_roomrate_checkin.FormattingEnabled = true;
            cmbx_roomrate_checkin.Location = new Point(450, 60);
            cmbx_roomrate_checkin.Name = "cmbx_roomrate_checkin";
            cmbx_roomrate_checkin.Size = new Size(200, 25);
            cmbx_roomrate_checkin.TabIndex = 4;
            cmbx_roomrate_checkin.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // labelRoomRate
            // 
            labelRoomRate.AutoSize = true;
            labelRoomRate.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelRoomRate.Location = new Point(350, 63);
            labelRoomRate.Name = "labelRoomRate";
            labelRoomRate.Size = new Size(87, 19);
            labelRoomRate.TabIndex = 3;
            labelRoomRate.Text = "Room Rate:";
            // 
            // cmbx_roomnum_checkin
            // 
            cmbx_roomnum_checkin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbx_roomnum_checkin.Font = new Font("Segoe UI", 10F);
            cmbx_roomnum_checkin.FormattingEnabled = true;
            cmbx_roomnum_checkin.Location = new Point(150, 60);
            cmbx_roomnum_checkin.Name = "cmbx_roomnum_checkin";
            cmbx_roomnum_checkin.Size = new Size(150, 25);
            cmbx_roomnum_checkin.TabIndex = 2;
            cmbx_roomnum_checkin.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // labelRoomNumber
            // 
            labelRoomNumber.AutoSize = true;
            labelRoomNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelRoomNumber.Location = new Point(25, 63);
            labelRoomNumber.Name = "labelRoomNumber";
            labelRoomNumber.Size = new Size(113, 19);
            labelRoomNumber.TabIndex = 1;
            labelRoomNumber.Text = "Room Number:";
            // 
            // labelBookingDetails
            // 
            labelBookingDetails.BackColor = Color.FromArgb(44, 62, 80);
            labelBookingDetails.Dock = DockStyle.Top;
            labelBookingDetails.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelBookingDetails.ForeColor = Color.White;
            labelBookingDetails.Location = new Point(15, 15);
            labelBookingDetails.Name = "labelBookingDetails";
            labelBookingDetails.Padding = new Padding(10, 0, 0, 0);
            labelBookingDetails.Size = new Size(1115, 30);
            labelBookingDetails.TabIndex = 0;
            labelBookingDetails.Text = "BOOKING DETAILS";
            labelBookingDetails.TextAlign = ContentAlignment.MiddleLeft;
            labelBookingDetails.Click += labelBookingDetails_Click;
            // 
            // panelGuestInfo
            // 
            panelGuestInfo.BackColor = Color.White;
            panelGuestInfo.BorderStyle = BorderStyle.FixedSingle;
            panelGuestInfo.Controls.Add(txtbx_contnum_checkin);
            panelGuestInfo.Controls.Add(labelContactNumber);
            panelGuestInfo.Controls.Add(cmbx_gname_checkin);
            panelGuestInfo.Controls.Add(labelGuestName);
            panelGuestInfo.Controls.Add(txtbx_connum_checkin);
            panelGuestInfo.Controls.Add(labelConfirmationNumber);
            panelGuestInfo.Controls.Add(labelGuestInfo);
            panelGuestInfo.Dock = DockStyle.Top;
            panelGuestInfo.Location = new Point(20, 80);
            panelGuestInfo.Name = "panelGuestInfo";
            panelGuestInfo.Padding = new Padding(15);
            panelGuestInfo.Size = new Size(1147, 120);
            panelGuestInfo.TabIndex = 1;
            panelGuestInfo.Paint += panelGuestInfo_Paint;
            // 
            // txtbx_contnum_checkin
            // 
            txtbx_contnum_checkin.Font = new Font("Segoe UI", 10F);
            txtbx_contnum_checkin.Location = new Point(910, 60);
            txtbx_contnum_checkin.Name = "txtbx_contnum_checkin";
            txtbx_contnum_checkin.Size = new Size(150, 25);
            txtbx_contnum_checkin.TabIndex = 6;
            // 
            // labelContactNumber
            // 
            labelContactNumber.AutoSize = true;
            labelContactNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelContactNumber.Location = new Point(780, 63);
            labelContactNumber.Name = "labelContactNumber";
            labelContactNumber.Size = new Size(124, 19);
            labelContactNumber.TabIndex = 5;
            labelContactNumber.Text = "Contact Number:";
            // 
            // cmbx_gname_checkin
            // 
            cmbx_gname_checkin.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbx_gname_checkin.Font = new Font("Segoe UI", 10F);
            cmbx_gname_checkin.FormattingEnabled = true;
            cmbx_gname_checkin.Location = new Point(550, 60);
            cmbx_gname_checkin.Name = "cmbx_gname_checkin";
            cmbx_gname_checkin.Size = new Size(200, 25);
            cmbx_gname_checkin.TabIndex = 4;
            cmbx_gname_checkin.SelectedIndexChanged += cmbx_gname_checkin_SelectedIndexChanged;
            // 
            // labelGuestName
            // 
            labelGuestName.AutoSize = true;
            labelGuestName.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelGuestName.Location = new Point(450, 63);
            labelGuestName.Name = "labelGuestName";
            labelGuestName.Size = new Size(94, 19);
            labelGuestName.TabIndex = 3;
            labelGuestName.Text = "Guest Name:";
            // 
            // txtbx_connum_checkin
            // 
            txtbx_connum_checkin.Font = new Font("Segoe UI", 10F);
            txtbx_connum_checkin.Location = new Point(200, 60);
            txtbx_connum_checkin.Name = "txtbx_connum_checkin";
            txtbx_connum_checkin.ReadOnly = true;
            txtbx_connum_checkin.Size = new Size(200, 25);
            txtbx_connum_checkin.TabIndex = 2;
            // 
            // labelConfirmationNumber
            // 
            labelConfirmationNumber.AutoSize = true;
            labelConfirmationNumber.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelConfirmationNumber.Location = new Point(25, 63);
            labelConfirmationNumber.Name = "labelConfirmationNumber";
            labelConfirmationNumber.Size = new Size(161, 19);
            labelConfirmationNumber.TabIndex = 1;
            labelConfirmationNumber.Text = "Confirmation Number:";
            // 
            // labelGuestInfo
            // 
            labelGuestInfo.BackColor = Color.FromArgb(44, 62, 80);
            labelGuestInfo.Dock = DockStyle.Top;
            labelGuestInfo.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            labelGuestInfo.ForeColor = Color.White;
            labelGuestInfo.Location = new Point(15, 15);
            labelGuestInfo.Name = "labelGuestInfo";
            labelGuestInfo.Padding = new Padding(10, 0, 0, 0);
            labelGuestInfo.Size = new Size(1115, 30);
            labelGuestInfo.TabIndex = 0;
            labelGuestInfo.Text = "GUEST INFORMATION";
            labelGuestInfo.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(44, 62, 80);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(20, 20);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1147, 60);
            panelHeader.TabIndex = 0;
            // 
            // labelTitle
            // 
            labelTitle.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            labelTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(0, 0);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(1147, 60);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "GUEST CHECK-IN";
            labelTitle.TextAlign = ContentAlignment.MiddleCenter;
            labelTitle.Click += labelTitle_Click;
            // 
            // CHECK_IN
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1172, 798);
            Controls.Add(panelMain);
            Name = "CHECK_IN";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Guest Check-In";
            WindowState = FormWindowState.Maximized;
            Load += CHECK_IN_Load;
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            panelActions.ResumeLayout(false);
            panelDateTime.ResumeLayout(false);
            panelDateTime.PerformLayout();
            panelBookingDetails.ResumeLayout(false);
            panelBookingDetails.PerformLayout();
            panelGuestInfo.ResumeLayout(false);
            panelGuestInfo.PerformLayout();
            panelHeader.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        // Event handlers for new buttons - add these to your CHECK_IN.cs file
        private void buttonClear_Click(object sender, System.EventArgs e)
        {
            cmbx_gname_checkin.Items.Clear();
            txtbx_contnum_checkin.Clear();
            cmbx_roomnum_checkin.SelectedIndex = -1;
            cmbx_roomrate_checkin.SelectedIndex = -1;
            txtbx_totalprice_checkin.Clear();
            txtbx_checkindate_checkin.Text = System.DateTime.Now.ToString("yyyy-MM-dd");
            dtpCheckInTime.Value = System.DateTime.Now;
            txtbx_connum_checkin.Clear();
        }

        private void buttonCancel_Click(object sender, System.EventArgs e)
        {
            this.Close();
        }
    }

}