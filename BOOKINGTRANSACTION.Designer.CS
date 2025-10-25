namespace signin
{
    partial class BOOKINGTRANSACTION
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
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            lblTitle = new Label();
            panelFilter = new Panel();
            btn_newbooking_booktransact = new Button();
            btn_Filter = new Button();
            lblTo = new Label();
            dtpTo = new DateTimePicker();
            lblFrom = new Label();
            dtpFrom = new DateTimePicker();
            panelSearch = new Panel();
            btn_Search = new Button();
            txt_Search = new TextBox();
            lblSearch = new Label();
            panelMain = new Panel();
            dgvBookings = new DataGridView();
            panelPagination = new Panel();
            btn_NextPage = new Button();
            lbl_PageInfo = new Label();
            btn_PrevPage = new Button();
            panelHeader.SuspendLayout();
            panelFilter.SuspendLayout();
            panelSearch.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvBookings).BeginInit();
            panelPagination.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.White;
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(30, 20, 30, 20);
            panelHeader.Size = new Size(1400, 90);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 30);
            lblTitle.Location = new Point(30, 40);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(273, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "HELLO ADMIN!";
            // 
            // panelFilter
            // 
            panelFilter.BackColor = Color.FromArgb(248, 249, 250);
            panelFilter.Controls.Add(btn_newbooking_booktransact);
            panelFilter.Controls.Add(btn_Filter);
            panelFilter.Controls.Add(lblTo);
            panelFilter.Controls.Add(dtpTo);
            panelFilter.Controls.Add(lblFrom);
            panelFilter.Controls.Add(dtpFrom);
            panelFilter.Dock = DockStyle.Top;
            panelFilter.Location = new Point(0, 90);
            panelFilter.Name = "panelFilter";
            panelFilter.Padding = new Padding(30, 12, 30, 12);
            panelFilter.Size = new Size(1400, 60);
            panelFilter.TabIndex = 1;
            panelFilter.Paint += panelFilter_Paint;
            // 
            // btn_newbooking_booktransact
            // 
            btn_newbooking_booktransact.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_newbooking_booktransact.BackColor = Color.FromArgb(34, 197, 94);
            btn_newbooking_booktransact.Cursor = Cursors.Hand;
            btn_newbooking_booktransact.FlatAppearance.BorderSize = 0;
            btn_newbooking_booktransact.FlatStyle = FlatStyle.Flat;
            btn_newbooking_booktransact.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btn_newbooking_booktransact.ForeColor = Color.White;
            btn_newbooking_booktransact.Location = new Point(1238, 9);
            btn_newbooking_booktransact.Name = "btn_newbooking_booktransact";
            btn_newbooking_booktransact.Size = new Size(150, 42);
            btn_newbooking_booktransact.TabIndex = 1;
            btn_newbooking_booktransact.Text = "+ New Booking";
            btn_newbooking_booktransact.UseVisualStyleBackColor = false;
            btn_newbooking_booktransact.Click += btn_newbooking_booktransact_Click;
            // 
            // btn_Filter
            // 
            btn_Filter.BackColor = Color.FromArgb(59, 130, 246);
            btn_Filter.Cursor = Cursors.Hand;
            btn_Filter.FlatAppearance.BorderSize = 0;
            btn_Filter.FlatStyle = FlatStyle.Flat;
            btn_Filter.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Filter.ForeColor = Color.White;
            btn_Filter.Location = new Point(654, 16);
            btn_Filter.Name = "btn_Filter";
            btn_Filter.Size = new Size(100, 30);
            btn_Filter.TabIndex = 6;
            btn_Filter.Text = "Filter";
            btn_Filter.UseVisualStyleBackColor = false;
            btn_Filter.Click += btnFilter_Click;
            // 
            // lblTo
            // 
            lblTo.AutoSize = true;
            lblTo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTo.ForeColor = Color.FromArgb(73, 80, 87);
            lblTo.Location = new Point(379, 22);
            lblTo.Name = "lblTo";
            lblTo.Size = new Size(29, 19);
            lblTo.TabIndex = 4;
            lblTo.Text = "To:";
            // 
            // dtpTo
            // 
            dtpTo.CalendarMonthBackground = Color.White;
            dtpTo.Font = new Font("Segoe UI", 10F);
            dtpTo.Format = DateTimePickerFormat.Short;
            dtpTo.Location = new Point(424, 16);
            dtpTo.Name = "dtpTo";
            dtpTo.Size = new Size(180, 25);
            dtpTo.TabIndex = 5;
            // 
            // lblFrom
            // 
            lblFrom.AutoSize = true;
            lblFrom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblFrom.ForeColor = Color.FromArgb(73, 80, 87);
            lblFrom.Location = new Point(30, 20);
            lblFrom.Name = "lblFrom";
            lblFrom.Size = new Size(48, 19);
            lblFrom.TabIndex = 2;
            lblFrom.Text = "From:";
            // 
            // dtpFrom
            // 
            dtpFrom.CalendarMonthBackground = Color.White;
            dtpFrom.Font = new Font("Segoe UI", 10F);
            dtpFrom.Format = DateTimePickerFormat.Short;
            dtpFrom.Location = new Point(84, 16);
            dtpFrom.Name = "dtpFrom";
            dtpFrom.Size = new Size(180, 25);
            dtpFrom.TabIndex = 3;
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(btn_Search);
            panelSearch.Controls.Add(txt_Search);
            panelSearch.Controls.Add(lblSearch);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 150);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(30, 15, 30, 15);
            panelSearch.Size = new Size(1400, 64);
            panelSearch.TabIndex = 2;
            // 
            // btn_Search
            // 
            btn_Search.BackColor = Color.FromArgb(99, 102, 241);
            btn_Search.Cursor = Cursors.Hand;
            btn_Search.FlatAppearance.BorderSize = 0;
            btn_Search.FlatStyle = FlatStyle.Flat;
            btn_Search.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_Search.ForeColor = Color.White;
            btn_Search.Location = new Point(520, 15);
            btn_Search.Name = "btn_Search";
            btn_Search.Size = new Size(100, 30);
            btn_Search.TabIndex = 2;
            btn_Search.Text = "🔍 Search";
            btn_Search.UseVisualStyleBackColor = false;
            btn_Search.Click += btn_Search_Click;
            // 
            // txt_Search
            // 
            txt_Search.Font = new Font("Segoe UI", 11F);
            txt_Search.Location = new Point(100, 16);
            txt_Search.Name = "txt_Search";
            txt_Search.PlaceholderText = "Search by Confirmation, Guest, Room, Contact, or Status...";
            txt_Search.Size = new Size(400, 27);
            txt_Search.TabIndex = 1;
            txt_Search.KeyDown += txt_Search_KeyDown;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(73, 80, 87);
            lblSearch.Location = new Point(30, 19);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(59, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(dgvBookings);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 214);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(30, 20, 30, 20);
            panelMain.Size = new Size(1400, 546);
            panelMain.TabIndex = 3;
            // 
            // dgvBookings
            // 
            dgvBookings.AllowUserToAddRows = false;
            dgvBookings.AllowUserToDeleteRows = false;
            dgvBookings.AllowUserToResizeRows = false;
            dgvBookings.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvBookings.BackgroundColor = Color.White;
            dgvBookings.BorderStyle = BorderStyle.None;
            dgvBookings.CellBorderStyle = DataGridViewCellBorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle1.Padding = new Padding(15, 12, 15, 12);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvBookings.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvBookings.ColumnHeadersHeight = 50;
            dgvBookings.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.Padding = new Padding(15, 10, 15, 10);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvBookings.DefaultCellStyle = dataGridViewCellStyle2;
            dgvBookings.Dock = DockStyle.Fill;
            dgvBookings.EnableHeadersVisualStyles = false;
            dgvBookings.GridColor = Color.FromArgb(233, 236, 239);
            dgvBookings.Location = new Point(30, 20);
            dgvBookings.MultiSelect = false;
            dgvBookings.Name = "dgvBookings";
            dgvBookings.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvBookings.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvBookings.RowHeadersVisible = false;
            dgvBookings.RowTemplate.Height = 55;
            dgvBookings.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvBookings.Size = new Size(1340, 506);
            dgvBookings.TabIndex = 0;
            dgvBookings.CellContentClick += dgvBookings_CellContentClick;
            dgvBookings.CellFormatting += dgvBookings_CellFormatting;
            dgvBookings.CellPainting += dgvBookings_CellPainting;
            // 
            // panelPagination
            // 
            panelPagination.BackColor = Color.White;
            panelPagination.Controls.Add(btn_NextPage);
            panelPagination.Controls.Add(lbl_PageInfo);
            panelPagination.Controls.Add(btn_PrevPage);
            panelPagination.Dock = DockStyle.Bottom;
            panelPagination.Location = new Point(0, 760);
            panelPagination.Name = "panelPagination";
            panelPagination.Padding = new Padding(30, 10, 30, 10);
            panelPagination.Size = new Size(1400, 50);
            panelPagination.TabIndex = 4;
            // 
            // btn_NextPage
            // 
            btn_NextPage.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btn_NextPage.BackColor = Color.FromArgb(107, 114, 128);
            btn_NextPage.Cursor = Cursors.Hand;
            btn_NextPage.FlatAppearance.BorderSize = 0;
            btn_NextPage.FlatStyle = FlatStyle.Flat;
            btn_NextPage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_NextPage.ForeColor = Color.White;
            btn_NextPage.Location = new Point(1280, 10);
            btn_NextPage.Name = "btn_NextPage";
            btn_NextPage.Size = new Size(100, 30);
            btn_NextPage.TabIndex = 2;
            btn_NextPage.Text = "Next >";
            btn_NextPage.UseVisualStyleBackColor = false;
            btn_NextPage.Click += btn_NextPage_Click;
            // 
            // lbl_PageInfo
            // 
            lbl_PageInfo.Anchor = AnchorStyles.Top;
            lbl_PageInfo.AutoSize = true;
            lbl_PageInfo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lbl_PageInfo.ForeColor = Color.FromArgb(73, 80, 87);
            lbl_PageInfo.Location = new Point(640, 15);
            lbl_PageInfo.Name = "lbl_PageInfo";
            lbl_PageInfo.Size = new Size(88, 20);
            lbl_PageInfo.TabIndex = 1;
            lbl_PageInfo.Text = "Page 1 of 1";
            lbl_PageInfo.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // btn_PrevPage
            // 
            btn_PrevPage.BackColor = Color.FromArgb(107, 114, 128);
            btn_PrevPage.Cursor = Cursors.Hand;
            btn_PrevPage.FlatAppearance.BorderSize = 0;
            btn_PrevPage.FlatStyle = FlatStyle.Flat;
            btn_PrevPage.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btn_PrevPage.ForeColor = Color.White;
            btn_PrevPage.Location = new Point(30, 10);
            btn_PrevPage.Name = "btn_PrevPage";
            btn_PrevPage.Size = new Size(100, 30);
            btn_PrevPage.TabIndex = 0;
            btn_PrevPage.Text = "< Previous";
            btn_PrevPage.UseVisualStyleBackColor = false;
            btn_PrevPage.Click += btn_PrevPage_Click;
            // 
            // BOOKINGTRANSACTION
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1400, 810);
            Controls.Add(panelMain);
            Controls.Add(panelPagination);
            Controls.Add(panelSearch);
            Controls.Add(panelFilter);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "BOOKINGTRANSACTION";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Booking Transaction";
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFilter.ResumeLayout(false);
            panelFilter.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvBookings).EndInit();
            panelPagination.ResumeLayout(false);
            panelPagination.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Button btn_newbooking_booktransact;
        private Panel panelFilter;
        private Label lblFrom;
        private DateTimePicker dtpFrom;
        private Label lblTo;
        private DateTimePicker dtpTo;
        private Button btn_Filter;
        private Panel panelSearch;
        private Label lblSearch;
        private TextBox txt_Search;
        private Button btn_Search;
        private Panel panelMain;
        private DataGridView dgvBookings;
        private Panel panelPagination;
        private Button btn_PrevPage;
        private Label lbl_PageInfo;
        private Button btn_NextPage;
    }
}