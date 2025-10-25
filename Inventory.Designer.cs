namespace signin
{
    partial class Inventory
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.DataGridView dgvInventory;
        private System.Windows.Forms.DataGridViewImageColumn colImage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colItemName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colQuantity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLastUpdated;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewButtonColumn colEdit;
        private System.Windows.Forms.DataGridViewButtonColumn colDelete;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            lblHeader = new Label();
            panelTop = new Panel();
            txtSearch = new TextBox();
            btnAddItem = new Button();
            dgvInventory = new DataGridView();
            colImage = new DataGridViewImageColumn();
            colItemName = new DataGridViewTextBoxColumn();
            colQuantity = new DataGridViewTextBoxColumn();
            colLastUpdated = new DataGridViewTextBoxColumn();
            colStatus = new DataGridViewTextBoxColumn();
            colEdit = new DataGridViewButtonColumn();
            colDelete = new DataGridViewButtonColumn();
            panelTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).BeginInit();
            SuspendLayout();
            // 
            // lblHeader
            // 
            lblHeader.AutoSize = true;
            lblHeader.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblHeader.ForeColor = Color.FromArgb(33, 33, 33);
            lblHeader.Location = new Point(12, 41);
            lblHeader.Name = "lblHeader";
            lblHeader.Size = new Size(219, 30);
            lblHeader.TabIndex = 0;
            lblHeader.Text = "Inventory Overview";
            // 
            // panelTop
            // 
            panelTop.BackColor = Color.White;
            panelTop.Controls.Add(lblHeader);
            panelTop.Controls.Add(txtSearch);
            panelTop.Controls.Add(btnAddItem);
            panelTop.Dock = DockStyle.Top;
            panelTop.Location = new Point(0, 0);
            panelTop.Name = "panelTop";
            panelTop.Size = new Size(1483, 80);
            panelTop.TabIndex = 1;
            // 
            // txtSearch
            // 
            txtSearch.Font = new Font("Segoe UI", 10F);
            txtSearch.ForeColor = Color.Gray;
            txtSearch.Location = new Point(828, 49);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 25);
            txtSearch.TabIndex = 1;
            txtSearch.Text = "Search items";
            txtSearch.TextChanged += TxtSearch_TextChanged;
            txtSearch.Enter += TxtSearch_Enter;
            txtSearch.Leave += TxtSearch_Leave;
            // 
            // btnAddItem
            // 
            btnAddItem.BackColor = Color.FromArgb(44, 62, 80);
            btnAddItem.Cursor = Cursors.Hand;
            btnAddItem.FlatAppearance.BorderSize = 0;
            btnAddItem.FlatStyle = FlatStyle.Flat;
            btnAddItem.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAddItem.ForeColor = Color.White;
            btnAddItem.Location = new Point(1046, 41);
            btnAddItem.Name = "btnAddItem";
            btnAddItem.Size = new Size(117, 36);
            btnAddItem.TabIndex = 2;
            btnAddItem.Text = "+ Add Item";
            btnAddItem.UseVisualStyleBackColor = false;
            btnAddItem.Click += BtnAddItem_Click;
            // 
            // dgvInventory
            // 
            dgvInventory.AllowUserToAddRows = false;
            dgvInventory.AllowUserToDeleteRows = false;
            dgvInventory.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            dgvInventory.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvInventory.BackgroundColor = Color.White;
            dgvInventory.BorderStyle = BorderStyle.None;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(245, 245, 245);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            dataGridViewCellStyle1.ForeColor = Color.FromArgb(100, 100, 100);
            dataGridViewCellStyle1.SelectionBackColor = Color.FromArgb(245, 245, 245);
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvInventory.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvInventory.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvInventory.Columns.AddRange(new DataGridViewColumn[] { colImage, colItemName, colQuantity, colLastUpdated, colStatus, colEdit, colDelete });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(230, 240, 255);
            dataGridViewCellStyle2.SelectionForeColor = Color.Black;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvInventory.DefaultCellStyle = dataGridViewCellStyle2;
            dgvInventory.EnableHeadersVisualStyles = false;
            dgvInventory.Location = new Point(0, 80);
            dgvInventory.MultiSelect = false;
            dgvInventory.Name = "dgvInventory";
            dgvInventory.RowTemplate.Height = 60;
            dgvInventory.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInventory.Size = new Size(1480, 616);
            dgvInventory.TabIndex = 0;
            dgvInventory.CellContentClick += DgvInventory_CellContentClick;
            dgvInventory.CellFormatting += DgvInventory_CellFormatting;
            // 
            // colImage
            // 
            colImage.FillWeight = 60F;
            colImage.HeaderText = "Image";
            colImage.ImageLayout = DataGridViewImageCellLayout.Zoom;
            colImage.MinimumWidth = 80;
            colImage.Name = "colImage";
            // 
            // colItemName
            // 
            colItemName.FillWeight = 80F;
            colItemName.HeaderText = "Item Name";
            colItemName.Name = "colItemName";
            // 
            // colQuantity
            // 
            colQuantity.FillWeight = 50F;
            colQuantity.HeaderText = "Quantity";
            colQuantity.Name = "colQuantity";
            // 
            // colLastUpdated
            // 
            colLastUpdated.FillWeight = 80F;
            colLastUpdated.HeaderText = "Last Updated";
            colLastUpdated.Name = "colLastUpdated";
            // 
            // colStatus
            // 
            colStatus.FillWeight = 60F;
            colStatus.HeaderText = "Status";
            colStatus.Name = "colStatus";
            // 
            // colEdit
            // 
            colEdit.FillWeight = 30F;
            colEdit.FlatStyle = FlatStyle.Flat;
            colEdit.HeaderText = "Action";
            colEdit.Name = "colEdit";
            colEdit.Text = "✏";
            colEdit.UseColumnTextForButtonValue = true;
            // 
            // colDelete
            // 
            colDelete.FillWeight = 30F;
            colDelete.FlatStyle = FlatStyle.Flat;
            colDelete.HeaderText = "";
            colDelete.Name = "colDelete";
            colDelete.Text = "⋮";
            colDelete.UseColumnTextForButtonValue = true;
            // 
            // Inventory
            // 
            BackColor = Color.White;
            ClientSize = new Size(1483, 843);
            Controls.Add(dgvInventory);
            Controls.Add(panelTop);
            Name = "Inventory";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Inventory Management";
            panelTop.ResumeLayout(false);
            panelTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvInventory).EndInit();
            ResumeLayout(false);
        }
    }
}