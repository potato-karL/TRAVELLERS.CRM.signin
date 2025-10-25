using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace signin
{
    public partial class Inventory : Form
    {
        private string connectionString =
      @"Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;TrustServerCertificate=True";


        public Inventory()
        {
            InitializeComponent();
            this.Load += Inventory_Load;
        }

        private void Inventory_Load(object sender, EventArgs e)
        {
            LoadInventoryData();

            // Set row height to accommodate images better
            dgvInventory.RowTemplate.Height = 70;

            // Adjust image column width
            dgvInventory.Columns["colImage"].Width = 80;
        }

        private void LoadInventoryData(string searchTerm = "")
        {
            dgvInventory.Rows.Clear();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"SELECT ItemName, Stock, LastUpdated 
                                 FROM Inventory 
                                 WHERE ItemName LIKE @search
                                 ORDER BY ItemName";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@search", "%" + searchTerm + "%");

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    string itemName = reader["ItemName"].ToString();
                    int stock = Convert.ToInt32(reader["Stock"]);
                    DateTime lastUpdated = Convert.ToDateTime(reader["LastUpdated"]);

                    string status = GetStatus(stock);
                    Image itemImage = GetItemImage(itemName);

                    int rowIndex = dgvInventory.Rows.Add();
                    DataGridViewRow row = dgvInventory.Rows[rowIndex];

                    row.Cells["colImage"].Value = itemImage;
                    row.Cells["colItemName"].Value = itemName;
                    row.Cells["colQuantity"].Value = stock.ToString();
                    row.Cells["colLastUpdated"].Value = lastUpdated.ToString("MMM dd, yyyy, HH:mm");
                    row.Cells["colStatus"].Value = status;
                }
            }
        }

        private string GetStatus(int stock)
        {
            if (stock == 0) return "Out of Stock";
            if (stock < 10) return "Low Stock";
            return "Good";
        }

        // ==================== IMAGE LOADING METHODS ====================
        // OPTION 1: Load from file path (RECOMMENDED)
        // Place your images in a folder like C:\InventoryImages\ or in your project folder
        private Image GetItemImage(string itemName)
        {
            string imagePath = "";
            switch (itemName.ToLower())
            {
                case "pillow":
                    imagePath = @"D:\signin\Resources\unlan.jpg";
                    break;
                case "towel":
                    imagePath = @"D:\signin\Resources\towel.png";
                    break;
                case "soap":
                    imagePath = @"D:\signin\Resources\sabon.png";
                    break;
                case "shampoo":
                    imagePath = @"D:\signin\Resources\shampoo.png";
                    break;
                default:
                    imagePath = @"D:\signin\Resources\default.png";
                    break;
            }

            if (File.Exists(imagePath))
            {
                return Image.FromFile(imagePath);
            }
            else
            {
                MessageBox.Show($"Image not found:\n{imagePath}\n\nUsing placeholder instead.", "Debug", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return CreatePlaceholderImage(itemName);
            }
        }


        // This creates colored placeholder images - DELETE THIS METHOD after adding real images
        private Image CreatePlaceholderImage(string itemName)
        {
            Bitmap bmp = new Bitmap(40, 40);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                Color itemColor;
                switch (itemName.ToLower())
                {
                    case "pillow":
                        itemColor = Color.FromArgb(173, 216, 230); // Light blue
                        break;
                    case "towel":
                        itemColor = Color.FromArgb(255, 192, 203); // Pink
                        break;
                    case "soap":
                        itemColor = Color.FromArgb(255, 255, 153); // Light yellow
                        break;
                    case "shampoo":
                        itemColor = Color.FromArgb(221, 160, 221); // Plum
                        break;
                    default:
                        itemColor = Color.LightGray;
                        break;
                }

                using (SolidBrush brush = new SolidBrush(itemColor))
                {
                    g.FillRectangle(brush, 0, 0, 40, 40);
                }

                using (Pen pen = new Pen(Color.Gray, 1))
                {
                    g.DrawRectangle(pen, 0, 0, 39, 39);
                }
            }
            return bmp;
        }
        // ==================== END IMAGE LOADING ====================

        private void DgvInventory_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (dgvInventory.Columns[e.ColumnIndex].Name == "colStatus" && e.Value != null)
            {
                string status = e.Value.ToString();
                DataGridViewCell cell = dgvInventory.Rows[e.RowIndex].Cells[e.ColumnIndex];

                switch (status)
                {
                    case "Good":
                        cell.Style.BackColor = Color.FromArgb(200, 255, 200);
                        cell.Style.ForeColor = Color.FromArgb(0, 128, 0);
                        break;
                    case "Low Stock":
                        cell.Style.BackColor = Color.FromArgb(255, 250, 200);
                        cell.Style.ForeColor = Color.FromArgb(200, 140, 0);
                        break;
                    case "Out of Stock":
                        cell.Style.BackColor = Color.FromArgb(255, 220, 220);
                        cell.Style.ForeColor = Color.FromArgb(200, 0, 0);
                        break;
                }
            }
        }

        private void BtnAddItem_Click(object sender, EventArgs e)
        {
            // Show dialog to add stock
            using (Form addForm = new Form())
            {
                addForm.Text = "Add Stock";
                addForm.Size = new Size(350, 250);
                addForm.StartPosition = FormStartPosition.CenterParent;
                addForm.FormBorderStyle = FormBorderStyle.FixedDialog;
                addForm.MaximizeBox = false;
                addForm.MinimizeBox = false;

                Label lblItem = new Label { Text = "Item:", Location = new Point(20, 20), AutoSize = true };
                ComboBox cmbItem = new ComboBox
                {
                    Location = new Point(20, 45),
                    Size = new Size(290, 25),
                    DropDownStyle = ComboBoxStyle.DropDownList
                };
                cmbItem.Items.AddRange(new string[] { "Pillow", "Towel", "Soap", "Shampoo" });
                cmbItem.SelectedIndex = 0;

                Label lblQuantity = new Label { Text = "Quantity to Add:", Location = new Point(20, 80), AutoSize = true };
                TextBox txtQuantity = new TextBox { Location = new Point(20, 105), Size = new Size(290, 25) };

                Button btnAdd = new Button
                {
                    Text = "Add",
                    Location = new Point(130, 150),
                    Size = new Size(80, 30),
                    BackColor = Color.FromArgb(0, 150, 136),
                    ForeColor = Color.White,
                    FlatStyle = FlatStyle.Flat
                };
                btnAdd.FlatAppearance.BorderSize = 0;

                Button btnCancel = new Button
                {
                    Text = "Cancel",
                    Location = new Point(220, 150),
                    Size = new Size(80, 30),
                    DialogResult = DialogResult.Cancel
                };

                btnAdd.Click += (s, ev) =>
                {
                    if (!int.TryParse(txtQuantity.Text, out int quantity) || quantity <= 0)
                    {
                        MessageBox.Show("Please enter a valid quantity greater than 0.", "Invalid Input",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    string itemName = cmbItem.SelectedItem.ToString();
                    AddStock(itemName, quantity);
                    addForm.DialogResult = DialogResult.OK;
                };

                addForm.Controls.AddRange(new Control[] { lblItem, cmbItem, lblQuantity, txtQuantity, btnAdd, btnCancel });
                addForm.AcceptButton = btnAdd;
                addForm.CancelButton = btnCancel;

                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    LoadInventoryData();
                }
            }
        }

        private void AddStock(string itemName, int quantity)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = @"
                    IF EXISTS (SELECT 1 FROM Inventory WHERE ItemName = @itemName)
                        UPDATE Inventory SET Stock = Stock + @quantity, LastUpdated = GETDATE() 
                        WHERE ItemName = @itemName
                    ELSE
                        INSERT INTO Inventory (ItemName, Stock, LastUpdated) 
                        VALUES (@itemName, @quantity, GETDATE())";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@itemName", itemName);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show($"{quantity} {itemName}(s) added successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void DgvInventory_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string itemName = dgvInventory.Rows[e.RowIndex].Cells["colItemName"].Value.ToString();

            // Edit button (pencil icon)
            if (dgvInventory.Columns[e.ColumnIndex].Name == "colEdit")
            {
                EditItem(itemName, e.RowIndex);
            }
            // Delete/Options button (three dots)
            else if (dgvInventory.Columns[e.ColumnIndex].Name == "colDelete")
            {
                ShowOptionsMenu(itemName, e.RowIndex);
            }
        }

        private void EditItem(string itemName, int rowIndex)
        {
            int currentStock = Convert.ToInt32(dgvInventory.Rows[rowIndex].Cells["colQuantity"].Value);

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                $"Current stock: {currentStock}\nEnter new quantity:",
                "Edit Stock",
                currentStock.ToString());

            if (!string.IsNullOrEmpty(input) && int.TryParse(input, out int newStock) && newStock >= 0)
            {
                UpdateStock(itemName, newStock);
                LoadInventoryData();
            }
        }

        private void UpdateStock(string itemName, int newStock)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE Inventory SET Stock = @stock, LastUpdated = GETDATE() WHERE ItemName = @itemName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@itemName", itemName);
                cmd.Parameters.AddWithValue("@stock", newStock);
                cmd.ExecuteNonQuery();
            }
        }

        private void ShowOptionsMenu(string itemName, int rowIndex)
        {
            ContextMenuStrip menu = new ContextMenuStrip();

            ToolStripMenuItem viewDetails = new ToolStripMenuItem("View Details");
            ToolStripMenuItem delete = new ToolStripMenuItem("Delete");

            viewDetails.Click += (s, e) =>
            {
                MessageBox.Show($"Item: {itemName}\nStock: {dgvInventory.Rows[rowIndex].Cells["colQuantity"].Value}",
                    "Item Details", MessageBoxButtons.OK, MessageBoxIcon.Information);
            };

            delete.Click += (s, e) =>
            {
                var result = MessageBox.Show($"Are you sure you want to delete {itemName}?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (result == DialogResult.Yes)
                {
                    DeleteItem(itemName);
                    LoadInventoryData();
                }
            };

            menu.Items.Add(viewDetails);
            menu.Items.Add(delete);
            menu.Show(Cursor.Position);
        }

        private void DeleteItem(string itemName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "DELETE FROM Inventory WHERE ItemName = @itemName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@itemName", itemName);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show($"{itemName} deleted successfully!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void TxtSearch_Enter(object sender, EventArgs e)
        {
            if (txtSearch.Text == "Search items")
            {
                txtSearch.Text = "";
                txtSearch.ForeColor = Color.Black;
            }
        }

        private void TxtSearch_Leave(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearch.Text))
            {
                txtSearch.Text = "Search items";
                txtSearch.ForeColor = Color.Gray;
            }
        }

        private void TxtSearch_TextChanged(object sender, EventArgs e)
        {
            if (txtSearch.Text != "Search items")
            {
                LoadInventoryData(txtSearch.Text);
            }
        }
    }
}