using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class RoomMaintenance : Form
    {
        private DbConnection db;

        public RoomMaintenance()
        {
            InitializeComponent();
            db = new DbConnection();
            this.Load += RoomMaintenance_Load;
            btnSetMaintenance.Click += BtnSetMaintenance_Click;
            btnClearMaintenance.Click += BtnClearMaintenance_Click;
        }

        private void RoomMaintenance_Load(object sender, EventArgs e)
        {
            LoadRoomList();
        }

        private void LoadRoomList()
        {
            cmbRooms.Items.Clear();

            for (int i = 1; i <= 12; i++)
            {
                string roomNumber = $"Room {i}";
                string status = db.GetRoomStatus(roomNumber);
                cmbRooms.Items.Add($"{roomNumber} - {status}");
            }

        }

        private void BtnSetMaintenance_Click(object sender, EventArgs e)
        {
            if (cmbRooms.SelectedItem == null)
            {
                MessageBox.Show("Please select a room.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedRoom = cmbRooms.SelectedItem.ToString().Split('-')[0].Trim();
            bool success = db.UpdateRoomStatus(selectedRoom, "Under Maintenance");

            if (success)
            {
                MessageBox.Show($"{selectedRoom} is now marked as 'Under Maintenance'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomList();
            }
            else
            {
                MessageBox.Show("Failed to update room status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnClearMaintenance_Click(object sender, EventArgs e)
        {
            if (cmbRooms.SelectedItem == null)
            {
                MessageBox.Show("Please select a room.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string selectedRoom = cmbRooms.SelectedItem.ToString().Split('-')[0].Trim();
            bool success = db.UpdateRoomStatus(selectedRoom, "Available");

            if (success)
            {
                MessageBox.Show($"{selectedRoom} is now marked as 'Available'.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadRoomList();
            }
            else
            {
                MessageBox.Show("Failed to update room status.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
