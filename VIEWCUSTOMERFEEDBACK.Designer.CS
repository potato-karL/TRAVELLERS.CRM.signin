namespace signin
{
    partial class VIEWCUSTOMERFEEDBACK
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
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            panelHeader = new Panel();
            lblTitle = new Label();
            panelSearch = new Panel();
            lblTotalRecords = new Label();
            btnRefresh = new Button();
            btnSearch = new Button();
            txt_Search = new TextBox();
            lblSearch = new Label();
            panelMain = new Panel();
            panelDetails = new Panel();
            btnReply = new Button();
            btnDelete = new Button();
            btnExport = new Button();
            txtDetailComment = new TextBox();
            lblCommentLabel = new Label();
            lblDetailDate = new Label();
            lblDetailRating = new Label();
            lblDetailContact = new Label();
            lblDetailEmail = new Label();
            lblDetailName = new Label();
            lblDetailTitle = new Label();
            dgvFeedback = new DataGridView();
            panelPagination = new Panel();
            btn_NextPage = new Button();
            lbl_PageInfo = new Label();
            btn_PrevPage = new Button();
            panelHeader.SuspendLayout();
            panelSearch.SuspendLayout();
            panelMain.SuspendLayout();
            panelDetails.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).BeginInit();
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
            panelHeader.Size = new Size(1400, 98);
            panelHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 26F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 30, 30);
            lblTitle.Location = new Point(0, 48);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(452, 47);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📋 CUSTOMER FEEDBACK";
            // 
            // panelSearch
            // 
            panelSearch.BackColor = Color.White;
            panelSearch.Controls.Add(lblTotalRecords);
            panelSearch.Controls.Add(btnRefresh);
            panelSearch.Controls.Add(btnSearch);
            panelSearch.Controls.Add(txt_Search);
            panelSearch.Controls.Add(lblSearch);
            panelSearch.Dock = DockStyle.Top;
            panelSearch.Location = new Point(0, 98);
            panelSearch.Name = "panelSearch";
            panelSearch.Padding = new Padding(30, 15, 30, 15);
            panelSearch.Size = new Size(1400, 82);
            panelSearch.TabIndex = 1;
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTotalRecords.ForeColor = Color.FromArgb(73, 80, 87);
            lblTotalRecords.Location = new Point(786, 58);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(127, 19);
            lblTotalRecords.TabIndex = 4;
            lblTotalRecords.Text = "Total Feedback: 0";
            // 
            // btnRefresh
            // 
            btnRefresh.BackColor = Color.FromArgb(34, 197, 94);
            btnRefresh.Cursor = Cursors.Hand;
            btnRefresh.FlatAppearance.BorderSize = 0;
            btnRefresh.FlatStyle = FlatStyle.Flat;
            btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRefresh.ForeColor = Color.White;
            btnRefresh.Location = new Point(618, 39);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(110, 35);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "🔄 Refresh";
            btnRefresh.UseVisualStyleBackColor = false;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(44, 62, 80);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(489, 39);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 35);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // txt_Search
            // 
            txt_Search.Font = new Font("Segoe UI", 11F);
            txt_Search.Location = new Point(95, 46);
            txt_Search.Name = "txt_Search";
            txt_Search.PlaceholderText = "Search by name, email, or contact...";
            txt_Search.Size = new Size(370, 27);
            txt_Search.TabIndex = 1;
            txt_Search.KeyPress += txtSearch_KeyPress;
            // 
            // lblSearch
            // 
            lblSearch.AutoSize = true;
            lblSearch.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblSearch.ForeColor = Color.FromArgb(73, 80, 87);
            lblSearch.Location = new Point(33, 49);
            lblSearch.Name = "lblSearch";
            lblSearch.Size = new Size(59, 20);
            lblSearch.TabIndex = 0;
            lblSearch.Text = "Search:";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.FromArgb(248, 249, 250);
            panelMain.Controls.Add(panelDetails);
            panelMain.Controls.Add(dgvFeedback);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 180);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(30, 20, 30, 20);
            panelMain.Size = new Size(1400, 580);
            panelMain.TabIndex = 2;
            // 
            // panelDetails
            // 
            panelDetails.BackColor = Color.White;
            panelDetails.BorderStyle = BorderStyle.FixedSingle;
            panelDetails.Controls.Add(btnReply);
            panelDetails.Controls.Add(btnDelete);
            panelDetails.Controls.Add(btnExport);
            panelDetails.Controls.Add(txtDetailComment);
            panelDetails.Controls.Add(lblCommentLabel);
            panelDetails.Controls.Add(lblDetailDate);
            panelDetails.Controls.Add(lblDetailRating);
            panelDetails.Controls.Add(lblDetailContact);
            panelDetails.Controls.Add(lblDetailEmail);
            panelDetails.Controls.Add(lblDetailName);
            panelDetails.Controls.Add(lblDetailTitle);
            panelDetails.Location = new Point(850, 20);
            panelDetails.Name = "panelDetails";
            panelDetails.Size = new Size(520, 550);
            panelDetails.TabIndex = 1;
            panelDetails.Visible = false;
            // 
            // btnReply
            // 
            btnReply.BackColor = Color.FromArgb(16, 185, 129);
            btnReply.Cursor = Cursors.Hand;
            btnReply.FlatAppearance.BorderSize = 0;
            btnReply.FlatStyle = FlatStyle.Flat;
            btnReply.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnReply.ForeColor = Color.White;
            btnReply.Location = new Point(350, 470);
            btnReply.Name = "btnReply";
            btnReply.Size = new Size(145, 45);
            btnReply.TabIndex = 10;
            btnReply.Text = "✉️ Reply Email";
            btnReply.UseVisualStyleBackColor = false;
            btnReply.Click += btnReply_Click;
            // 
            // btnDelete
            // 
            btnDelete.BackColor = Color.FromArgb(239, 68, 68);
            btnDelete.Cursor = Cursors.Hand;
            btnDelete.FlatAppearance.BorderSize = 0;
            btnDelete.FlatStyle = FlatStyle.Flat;
            btnDelete.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDelete.ForeColor = Color.White;
            btnDelete.Location = new Point(185, 470);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(145, 45);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "🗑️ Archive";
            btnDelete.UseVisualStyleBackColor = false;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnExport
            // 
            btnExport.BackColor = Color.FromArgb(44, 62, 80);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(20, 470);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(145, 45);
            btnExport.TabIndex = 8;
            btnExport.Text = "📊 Export CSV";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // txtDetailComment
            // 
            txtDetailComment.BackColor = Color.FromArgb(248, 249, 250);
            txtDetailComment.BorderStyle = BorderStyle.FixedSingle;
            txtDetailComment.Font = new Font("Segoe UI", 10F);
            txtDetailComment.ForeColor = Color.FromArgb(30, 30, 30);
            txtDetailComment.Location = new Point(20, 270);
            txtDetailComment.Multiline = true;
            txtDetailComment.Name = "txtDetailComment";
            txtDetailComment.ReadOnly = true;
            txtDetailComment.ScrollBars = ScrollBars.Vertical;
            txtDetailComment.Size = new Size(475, 180);
            txtDetailComment.TabIndex = 7;
            txtDetailComment.Text = "Select a feedback to view details.";
            // 
            // lblCommentLabel
            // 
            lblCommentLabel.AutoSize = true;
            lblCommentLabel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblCommentLabel.ForeColor = Color.FromArgb(30, 30, 30);
            lblCommentLabel.Location = new Point(20, 240);
            lblCommentLabel.Name = "lblCommentLabel";
            lblCommentLabel.Size = new Size(82, 20);
            lblCommentLabel.TabIndex = 6;
            lblCommentLabel.Text = "Comment:";
            // 
            // lblDetailDate
            // 
            lblDetailDate.AutoSize = true;
            lblDetailDate.Font = new Font("Segoe UI", 9F);
            lblDetailDate.ForeColor = Color.FromArgb(107, 114, 128);
            lblDetailDate.Location = new Point(20, 205);
            lblDetailDate.Name = "lblDetailDate";
            lblDetailDate.Size = new Size(42, 15);
            lblDetailDate.TabIndex = 5;
            lblDetailDate.Text = "Date: -";
            // 
            // lblDetailRating
            // 
            lblDetailRating.AutoSize = true;
            lblDetailRating.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDetailRating.ForeColor = Color.FromArgb(251, 191, 36);
            lblDetailRating.Location = new Point(20, 170);
            lblDetailRating.Name = "lblDetailRating";
            lblDetailRating.Size = new Size(88, 25);
            lblDetailRating.TabIndex = 4;
            lblDetailRating.Text = "Rating: -";
            // 
            // lblDetailContact
            // 
            lblDetailContact.AutoSize = true;
            lblDetailContact.Font = new Font("Segoe UI", 10F);
            lblDetailContact.ForeColor = Color.FromArgb(73, 80, 87);
            lblDetailContact.Location = new Point(20, 140);
            lblDetailContact.Name = "lblDetailContact";
            lblDetailContact.Size = new Size(70, 19);
            lblDetailContact.TabIndex = 3;
            lblDetailContact.Text = "Contact: -";
            // 
            // lblDetailEmail
            // 
            lblDetailEmail.AutoSize = true;
            lblDetailEmail.Font = new Font("Segoe UI", 10F);
            lblDetailEmail.ForeColor = Color.FromArgb(73, 80, 87);
            lblDetailEmail.Location = new Point(20, 110);
            lblDetailEmail.Name = "lblDetailEmail";
            lblDetailEmail.Size = new Size(54, 19);
            lblDetailEmail.TabIndex = 2;
            lblDetailEmail.Text = "Email: -";
            // 
            // lblDetailName
            // 
            lblDetailName.AutoSize = true;
            lblDetailName.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblDetailName.ForeColor = Color.FromArgb(30, 30, 30);
            lblDetailName.Location = new Point(20, 80);
            lblDetailName.Name = "lblDetailName";
            lblDetailName.Size = new Size(65, 20);
            lblDetailName.TabIndex = 1;
            lblDetailName.Text = "Name: -";
            // 
            // lblDetailTitle
            // 
            lblDetailTitle.BackColor = Color.FromArgb(99, 102, 241);
            lblDetailTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblDetailTitle.ForeColor = Color.White;
            lblDetailTitle.Location = new Point(0, 0);
            lblDetailTitle.Name = "lblDetailTitle";
            lblDetailTitle.Size = new Size(518, 60);
            lblDetailTitle.TabIndex = 0;
            lblDetailTitle.Text = "📝 Selected Feedback";
            lblDetailTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // dgvFeedback
            // 
            dgvFeedback.AllowUserToAddRows = false;
            dgvFeedback.AllowUserToDeleteRows = false;
            dgvFeedback.AllowUserToResizeRows = false;
            dgvFeedback.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvFeedback.BackgroundColor = Color.White;
            dgvFeedback.BorderStyle = BorderStyle.None;
            dgvFeedback.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle4.ForeColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle4.Padding = new Padding(15, 12, 15, 12);
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle4.SelectionForeColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvFeedback.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvFeedback.ColumnHeadersHeight = 50;
            dgvFeedback.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = Color.White;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle5.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle5.Padding = new Padding(15, 10, 15, 10);
            dataGridViewCellStyle5.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle5.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvFeedback.DefaultCellStyle = dataGridViewCellStyle5;
            dgvFeedback.EnableHeadersVisualStyles = false;
            dgvFeedback.GridColor = Color.FromArgb(233, 236, 239);
            dgvFeedback.Location = new Point(12, 33);
            dgvFeedback.MultiSelect = false;
            dgvFeedback.Name = "dgvFeedback";
            dgvFeedback.ReadOnly = true;
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = Color.White;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = Color.FromArgb(219, 234, 254);
            dataGridViewCellStyle6.SelectionForeColor = Color.FromArgb(30, 58, 138);
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvFeedback.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvFeedback.RowHeadersVisible = false;
            dgvFeedback.RowTemplate.Height = 50;
            dgvFeedback.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvFeedback.Size = new Size(818, 537);
            dgvFeedback.TabIndex = 0;
            dgvFeedback.CellContentClick += dgvFeedback_CellContentClick;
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
            panelPagination.TabIndex = 3;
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
            btn_NextPage.Location = new Point(1270, 10);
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
            // VIEWCUSTOMERFEEDBACK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1400, 810);
            Controls.Add(panelMain);
            Controls.Add(panelPagination);
            Controls.Add(panelSearch);
            Controls.Add(panelHeader);
            FormBorderStyle = FormBorderStyle.None;
            Name = "VIEWCUSTOMERFEEDBACK";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "View Customer Feedback";
            FormClosed += VIEWCUSTOMERFEEDBACK_FormClosed;
            Load += VIEWCUSTOMERFEEDBACK_Load;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelSearch.ResumeLayout(false);
            panelSearch.PerformLayout();
            panelMain.ResumeLayout(false);
            panelDetails.ResumeLayout(false);
            panelDetails.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvFeedback).EndInit();
            panelPagination.ResumeLayout(false);
            panelPagination.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblTitle;
        private Panel panelSearch;
        private Label lblSearch;
        private TextBox txt_Search;
        private Button btnSearch;
        private Button btnRefresh;
        private Label lblTotalRecords;
        private Panel panelMain;
        private DataGridView dgvFeedback;
        private Panel panelDetails;
        private Label lblDetailTitle;
        private Label lblDetailName;
        private Label lblDetailEmail;
        private Label lblDetailContact;
        private Label lblDetailRating;
        private Label lblDetailDate;
        private Label lblCommentLabel;
        private TextBox txtDetailComment;
        private Button btnExport;
        private Button btnDelete;
        private Button btnReply;
        private Panel panelPagination;
        private Button btn_PrevPage;
        private Label lbl_PageInfo;
        private Button btn_NextPage;
    }
}