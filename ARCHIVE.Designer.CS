namespace signin
{
    partial class ARCHIVE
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
            dgvArchive = new DataGridView();
            txtSearch = new TextBox();
            btnSearch = new Button();
            btnClear = new Button();
            btnRestore = new Button();
            btnPrev = new Button();
            btnNext = new Button();
            lblPageInfo = new Label();
            lblTitle = new Label();
            panelHeader = new Panel();
            panelFooter = new Panel();
            panelSearchBar = new Panel();
            lblSubtitle = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvArchive).BeginInit();
            panelHeader.SuspendLayout();
            panelFooter.SuspendLayout();
            panelSearchBar.SuspendLayout();
            SuspendLayout();
            // 
            // dgvArchive
            // 
            dgvArchive.AllowUserToAddRows = false;
            dgvArchive.AllowUserToDeleteRows = false;
            dgvArchive.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvArchive.BackgroundColor = Color.White;
            dgvArchive.BorderStyle = BorderStyle.None;
            dgvArchive.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle1.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.Padding = new Padding(10, 8, 10, 8);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle1.SelectionForeColor = Color.White;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvArchive.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvArchive.ColumnHeadersHeight = 45;
            dgvArchive.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 10F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(44, 62, 80);
            dataGridViewCellStyle2.Padding = new Padding(10, 5, 10, 5);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 240, 250);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(52, 73, 94);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvArchive.DefaultCellStyle = dataGridViewCellStyle2;
            dgvArchive.EnableHeadersVisualStyles = false;
            dgvArchive.GridColor = Color.FromArgb(224, 224, 224);
            dgvArchive.Location = new Point(50, 220);
            dgvArchive.MultiSelect = false;
            dgvArchive.Name = "dgvArchive";
            dgvArchive.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvArchive.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvArchive.RowHeadersVisible = false;
            dgvArchive.RowTemplate.Height = 40;
            dgvArchive.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvArchive.Size = new Size(1100, 450);
            dgvArchive.TabIndex = 0;
            // 
            // txtSearch
            // 
            txtSearch.BackColor = Color.White;
            txtSearch.BorderStyle = BorderStyle.None;
            txtSearch.Font = new Font("Segoe UI", 11F);
            txtSearch.ForeColor = Color.FromArgb(64, 64, 64);
            txtSearch.Location = new Point(25, 18);
            txtSearch.Name = "txtSearch";
            txtSearch.PlaceholderText = "🔍 Search by guest name, contact, email or username...";
            txtSearch.Size = new Size(400, 25);
            txtSearch.TabIndex = 1;
            txtSearch.TextChanged += txtSearch_TextChanged;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(52, 152, 219);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI Semibold", 10F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(440, 12);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 38);
            btnSearch.TabIndex = 2;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;
            // 
            // btnClear
            // 
            btnClear.BackColor = Color.FromArgb(149, 165, 166);
            btnClear.Cursor = Cursors.Hand;
            btnClear.FlatAppearance.BorderSize = 0;
            btnClear.FlatStyle = FlatStyle.Flat;
            btnClear.Font = new Font("Segoe UI", 10F);
            btnClear.ForeColor = Color.White;
            btnClear.Location = new Point(550, 12);
            btnClear.Name = "btnClear";
            btnClear.Size = new Size(100, 38);
            btnClear.TabIndex = 3;
            btnClear.Text = "✖ Clear";
            btnClear.UseVisualStyleBackColor = false;
            btnClear.Click += btnClear_Click;
            // 
            // btnRestore
            // 
            btnRestore.BackColor = Color.FromArgb(46, 204, 113);
            btnRestore.Cursor = Cursors.Hand;
            btnRestore.FlatAppearance.BorderSize = 0;
            btnRestore.FlatStyle = FlatStyle.Flat;
            btnRestore.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            btnRestore.ForeColor = Color.White;
            btnRestore.Location = new Point(1010, 12);
            btnRestore.Name = "btnRestore";
            btnRestore.Size = new Size(140, 38);
            btnRestore.TabIndex = 4;
            btnRestore.Text = "✓ Restore Guest";
            btnRestore.UseVisualStyleBackColor = false;
            btnRestore.Click += btnRestore_Click;
            // 
            // btnPrev
            // 
            btnPrev.BackColor = Color.FromArgb(52, 73, 94);
            btnPrev.Cursor = Cursors.Hand;
            btnPrev.FlatAppearance.BorderSize = 0;
            btnPrev.FlatStyle = FlatStyle.Flat;
            btnPrev.Font = new Font("Segoe UI", 10F);
            btnPrev.ForeColor = Color.White;
            btnPrev.Location = new Point(30, 18);
            btnPrev.Name = "btnPrev";
            btnPrev.Size = new Size(110, 35);
            btnPrev.TabIndex = 5;
            btnPrev.Text = "⏮ Previous";
            btnPrev.UseVisualStyleBackColor = false;
            // 
            // btnNext
            // 
            btnNext.BackColor = Color.FromArgb(52, 73, 94);
            btnNext.Cursor = Cursors.Hand;
            btnNext.FlatAppearance.BorderSize = 0;
            btnNext.FlatStyle = FlatStyle.Flat;
            btnNext.Font = new Font("Segoe UI", 10F);
            btnNext.ForeColor = Color.White;
            btnNext.Location = new Point(150, 18);
            btnNext.Name = "btnNext";
            btnNext.Size = new Size(110, 35);
            btnNext.TabIndex = 6;
            btnNext.Text = "Next ⏭";
            btnNext.UseVisualStyleBackColor = false;
            // 
            // lblPageInfo
            // 
            lblPageInfo.AutoSize = true;
            lblPageInfo.Font = new Font("Segoe UI", 10F);
            lblPageInfo.ForeColor = Color.FromArgb(100, 100, 100);
            lblPageInfo.Location = new Point(280, 26);
            lblPageInfo.Name = "lblPageInfo";
            lblPageInfo.Size = new Size(150, 19);
            lblPageInfo.TabIndex = 7;
            lblPageInfo.Text = "Total: 0 archived guests";
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTitle.ForeColor = Color.White;
            lblTitle.Location = new Point(45, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(313, 32);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "📁 Archived Guest Records";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 10F);
            lblSubtitle.ForeColor = Color.FromArgb(189, 195, 199);
            lblSubtitle.Location = new Point(48, 60);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(350, 19);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "View and restore previously archived guest records";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(44, 62, 80);
            panelHeader.Controls.Add(lblTitle);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1200, 100);
            panelHeader.TabIndex = 0;
            // 
            // panelSearchBar
            // 
            panelSearchBar.BackColor = Color.White;
            panelSearchBar.Controls.Add(txtSearch);
            panelSearchBar.Controls.Add(btnSearch);
            panelSearchBar.Controls.Add(btnClear);
            panelSearchBar.Controls.Add(btnRestore);
            panelSearchBar.Location = new Point(50, 140);
            panelSearchBar.Name = "panelSearchBar";
            panelSearchBar.Size = new Size(1100, 60);
            panelSearchBar.TabIndex = 8;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(245, 245, 245);
            panelFooter.Controls.Add(btnPrev);
            panelFooter.Controls.Add(btnNext);
            panelFooter.Controls.Add(lblPageInfo);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 690);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1200, 70);
            panelFooter.TabIndex = 5;
            // 
            // ARCHIVE
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(236, 240, 241);
            ClientSize = new Size(1200, 760);
            Controls.Add(panelHeader);
            Controls.Add(panelSearchBar);
            Controls.Add(dgvArchive);
            Controls.Add(panelFooter);
            FormBorderStyle = FormBorderStyle.None;
            Name = "ARCHIVE";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Archived Guests";
            Load += ARCHIVE_Load;
            ((System.ComponentModel.ISupportInitialize)dgvArchive).EndInit();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            panelSearchBar.ResumeLayout(false);
            panelSearchBar.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.DataGridView dgvArchive;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnSearch;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnPrev;
        private System.Windows.Forms.Button btnNext;
        private System.Windows.Forms.Label lblPageInfo;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Panel panelFooter;
        private System.Windows.Forms.Panel panelSearchBar;
    }
}