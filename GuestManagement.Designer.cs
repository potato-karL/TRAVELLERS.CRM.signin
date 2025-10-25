using System.ComponentModel.Design;

namespace signin
{
    partial class GuestManagement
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
            panelTop = new Panel();
            panelSearchContainer = new Panel();
            btnClearSearch = new Button();
            btnSearch = new Button();
            textBoxSearch = new TextBox();
            labelSubtitle = new Label();
            labelTitle = new Label();
            panelMain = new Panel();
            dataGridView1 = new DataGridView();
            panelFooter = new Panel();
            labelCheckInCount = new Label();
            labelRecordCount = new Label();
            btnExport = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            button1 = new Button();
            panelTop.SuspendLayout();
            panelSearchContainer.SuspendLayout();
            panelMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(panelSearchContainer);
            panelTop.Controls.Add(labelSubtitle);
            panelTop.Controls.Add(labelTitle);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Padding = new Padding(40, 30, 40, 20);
            panelTop.Size = new Size(1400, 200);
            panelTop.TabIndex = 0;
            // 
            // panelSearchContainer
            // 
            panelSearchContainer.BackColor = Color.FromArgb(248, 249, 250);
            panelSearchContainer.Controls.Add(btnClearSearch);
            panelSearchContainer.Controls.Add(btnSearch);
            panelSearchContainer.Controls.Add(textBoxSearch);
            panelSearchContainer.Location = new Point(40, 144);
            panelSearchContainer.Name = "panelSearchContainer";
            panelSearchContainer.Size = new Size(750, 50);
            panelSearchContainer.TabIndex = 2;
            // 
            // btnClearSearch
            // 
            btnClearSearch.BackColor = Color.FromArgb(44, 62, 80);
            btnClearSearch.Cursor = Cursors.Hand;
            btnClearSearch.FlatAppearance.BorderSize = 0;
            btnClearSearch.FlatStyle = FlatStyle.Flat;
            btnClearSearch.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnClearSearch.ForeColor = Color.White;
            btnClearSearch.Location = new Point(648, 10);
            btnClearSearch.Name = "btnClearSearch";
            btnClearSearch.Size = new Size(90, 30);
            btnClearSearch.TabIndex = 2;
            btnClearSearch.Text = "✕ Clear";
            btnClearSearch.UseVisualStyleBackColor = false;
            btnClearSearch.Click += btnClearSearch_Click;
            // 
            // btnSearch
            // 
            btnSearch.BackColor = Color.FromArgb(13, 110, 253);
            btnSearch.Cursor = Cursors.Hand;
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Location = new Point(540, 10);
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(100, 30);
            btnSearch.TabIndex = 1;
            btnSearch.Text = "🔍 Search";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += buttonSearch_Click;
            // 
            // textBoxSearch
            // 
            textBoxSearch.BackColor = Color.FromArgb(248, 249, 250);
            textBoxSearch.BorderStyle = BorderStyle.None;
            textBoxSearch.Font = new Font("Segoe UI", 11F);
            textBoxSearch.ForeColor = Color.FromArgb(73, 80, 87);
            textBoxSearch.Location = new Point(14, 15);
            textBoxSearch.Name = "textBoxSearch";
            textBoxSearch.PlaceholderText = "Search by name, email, contact, or status...";
            textBoxSearch.Size = new Size(510, 20);
            textBoxSearch.TabIndex = 0;
            textBoxSearch.TextChanged += textBoxSearch_TextChanged;
            // 
            // labelSubtitle
            // 
            labelSubtitle.AutoSize = true;
            labelSubtitle.Font = new Font("Segoe UI", 10F);
            labelSubtitle.ForeColor = Color.FromArgb(108, 117, 125);
            labelSubtitle.Location = new Point(40, 122);
            labelSubtitle.Name = "labelSubtitle";
            labelSubtitle.Size = new Size(274, 19);
            labelSubtitle.TabIndex = 1;
            labelSubtitle.Text = "Manage and monitor all guest registrations";
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            labelTitle.ForeColor = Color.FromArgb(30, 30, 30);
            labelTitle.Location = new Point(28, 71);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(373, 51);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "Guest Management";
            // 
            // panelMain
            // 
            panelMain.BackColor = Color.White;
            panelMain.Controls.Add(dataGridView1);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 200);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(40, 20, 40, 20);
            panelMain.Size = new Size(1400, 530);
            panelMain.TabIndex = 1;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridView1.BorderStyle = BorderStyle.None;
            dataGridView1.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle1.Padding = new Padding(15);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(248, 249, 250);
            dataGridViewCellStyle1.SelectionForeColor = Color.FromArgb(73, 80, 87);
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 55;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.5F);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(52, 58, 64);
            dataGridViewCellStyle2.Padding = new Padding(15, 12, 15, 12);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(232, 244, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.FromArgb(13, 110, 253);
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(233, 236, 239);
            dataGridView1.Location = new Point(40, 20);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.White;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = Color.FromArgb(232, 244, 255);
            dataGridViewCellStyle3.SelectionForeColor = Color.FromArgb(13, 110, 253);
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView1.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowTemplate.Height = 60;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1320, 490);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick;
            dataGridView1.CellFormatting += dataGridView1_CellFormatting;
            dataGridView1.CellPainting += dataGridView1_CellPainting;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.White;
            panelFooter.BorderStyle = BorderStyle.FixedSingle;
            panelFooter.Controls.Add(button1);
            panelFooter.Controls.Add(labelCheckInCount);
            panelFooter.Controls.Add(labelRecordCount);
            panelFooter.Controls.Add(btnExport);
            panelFooter.Controls.Add(btnEdit);
            panelFooter.Controls.Add(btnAdd);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 730);
            panelFooter.Name = "panelFooter";
            panelFooter.Padding = new Padding(40, 15, 40, 15);
            panelFooter.Size = new Size(1400, 80);
            panelFooter.TabIndex = 2;
            // 
            // labelCheckInCount
            // 
            labelCheckInCount.AutoSize = true;
            labelCheckInCount.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelCheckInCount.ForeColor = Color.FromArgb(25, 135, 84);
            labelCheckInCount.Location = new Point(270, 28);
            labelCheckInCount.Name = "labelCheckInCount";
            labelCheckInCount.Size = new Size(153, 19);
            labelCheckInCount.TabIndex = 5;
            labelCheckInCount.Text = "✓ 0 guests checked in";
            // 
            // labelRecordCount
            // 
            labelRecordCount.AutoSize = true;
            labelRecordCount.Font = new Font("Segoe UI", 10F);
            labelRecordCount.ForeColor = Color.FromArgb(108, 117, 125);
            labelRecordCount.Location = new Point(40, 28);
            labelRecordCount.Name = "labelRecordCount";
            labelRecordCount.Size = new Size(122, 19);
            labelRecordCount.TabIndex = 4;
            labelRecordCount.Text = "Showing 0 records";
            // 
            // btnExport
            // 
            btnExport.Anchor = AnchorStyles.Right;
            btnExport.BackColor = Color.FromArgb(108, 117, 125);
            btnExport.Cursor = Cursors.Hand;
            btnExport.FlatAppearance.BorderSize = 0;
            btnExport.FlatStyle = FlatStyle.Flat;
            btnExport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnExport.ForeColor = Color.White;
            btnExport.Location = new Point(818, 20);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(130, 40);
            btnExport.TabIndex = 3;
            btnExport.Text = "📥 Export";
            btnExport.UseVisualStyleBackColor = false;
            btnExport.Click += btnExport_Click;
            // 
            // btnEdit
            // 
            btnEdit.Anchor = AnchorStyles.Right;
            btnEdit.BackColor = Color.FromArgb(255, 193, 7);
            btnEdit.Cursor = Cursors.Hand;
            btnEdit.FlatAppearance.BorderSize = 0;
            btnEdit.FlatStyle = FlatStyle.Flat;
            btnEdit.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnEdit.ForeColor = Color.White;
            btnEdit.Location = new Point(1092, 20);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(130, 40);
            btnEdit.TabIndex = 1;
            btnEdit.Text = "✏ Edit";
            btnEdit.UseVisualStyleBackColor = false;
            btnEdit.Click += buttonEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Anchor = AnchorStyles.Right;
            btnAdd.BackColor = Color.FromArgb(0, 192, 0);
            btnAdd.Cursor = Cursors.Hand;
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.FlatStyle = FlatStyle.Flat;
            btnAdd.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAdd.ForeColor = Color.White;
            btnAdd.Location = new Point(954, 20);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(130, 40);
            btnAdd.TabIndex = 0;
            btnAdd.Text = "+ Add Guest";
            btnAdd.UseVisualStyleBackColor = false;
            btnAdd.Click += buttonAdd_Click;
            // 
            // button1
            // 
            button1.Anchor = AnchorStyles.Right;
            button1.BackColor = Color.FromArgb(44, 62, 80);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(1229, 20);
            button1.Name = "button1";
            button1.Size = new Size(130, 40);
            button1.TabIndex = 6;
            button1.Text = "Archive";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // GuestManagement
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1400, 810);
            Controls.Add(panelMain);
            Controls.Add(panelFooter);
            Controls.Add(panelTop);
            FormBorderStyle = FormBorderStyle.None;
            Name = "GuestManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Guest Management";
            Load += GuestManagement_Load;
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            panelSearchContainer.ResumeLayout(false);
            panelSearchContainer.PerformLayout();
            panelMain.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            panelFooter.ResumeLayout(false);
            panelFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelTop;
        private Label labelTitle;
        private Label labelSubtitle;
        private Panel panelSearchContainer;
        private TextBox textBoxSearch;
        private Button btnSearch;
        private Button btnClearSearch;
        private Panel panelMain;
        private DataGridView dataGridView1;
        private Panel panelFooter;
        private Button btnAdd;
        private Button btnEdit;
        private Button btnExport;
        private Label labelRecordCount;
        private Label labelCheckInCount;
        private Button button1;
    }
}