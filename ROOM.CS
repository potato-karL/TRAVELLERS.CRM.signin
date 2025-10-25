using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace signin
{
    public partial class ROOM : Form
    {
        // In-memory occupied rooms (still works if DB is not used)
        private static readonly HashSet<string> OccupiedRooms = new HashSet<string>();

        // 🔑 Database connection string (change to yours!)
        private static readonly string connectionString =
            "Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;Trust Server Certificate=True";

        public string SelectedRoom { get; private set; } = string.Empty;

        public ROOM()
        {
            InitializeComponent();
        }

        // ====================== MEMORY METHODS ======================
        public static bool IsRoomAvailable(string room)
        {
            return !OccupiedRooms.Contains(room);
        }

        public static void MarkRoomAsOccupied(string room)
        {
            if (!OccupiedRooms.Contains(room))
            {
                OccupiedRooms.Add(room);
            }
        }

        public static void MarkRoomAsAvailable(string room)
        {
            if (OccupiedRooms.Contains(room))
            {
                OccupiedRooms.Remove(room);
            }
        }

        // ====================== DATABASE METHODS ======================
        // ✅ Check if room is available (from DB)
        public static bool IsRoomAvailableInDB(string roomName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT RoomStatus FROM ROOMS WHERE RoomName = @RoomName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomName", roomName);

                object result = cmd.ExecuteScalar();
                if (result != null && result.ToString() == "Unavailable")
                    return false; // occupied
                else
                    return true; // available
            }
        }

        // ✅ Mark room as occupied in DB
        public static void MarkRoomAsOccupiedInDB(string roomName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE ROOMS SET RoomStatus = 'Unavailable' WHERE RoomName = @RoomName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomName", roomName);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ Mark room as available in DB (for checkout)
        public static void MarkRoomAsAvailableInDB(string roomName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                string query = "UPDATE ROOMS SET RoomStatus = 'Available' WHERE RoomName = @RoomName";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomName", roomName);
                cmd.ExecuteNonQuery();
            }
        }

        // ====================== BUTTON CLICKS ======================
        private void HandleRoomClick(string roomName)
        {
            if (IsRoomAvailableInDB(roomName)) // ✅ uses DB
            {
                SelectedRoom = roomName;
                MarkRoomAsOccupiedInDB(SelectedRoom); // ✅ saves to DB
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                MessageBox.Show($"{roomName} is already occupied.", "Room Unavailable",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ROOM1_Click(object sender, EventArgs e) => HandleRoomClick("Room 1");
        private void ROOM2_Click(object sender, EventArgs e) => HandleRoomClick("Room 2");
        private void ROOM3_Click(object sender, EventArgs e) => HandleRoomClick("Room 3");
        private void ROOM4_Click(object sender, EventArgs e) => HandleRoomClick("Room 4");
        private void ROOM5_Click(object sender, EventArgs e) => HandleRoomClick("Room 5");
        private void ROOM6_Click(object sender, EventArgs e) => HandleRoomClick("Room 6");
        private void ROOM7_Click(object sender, EventArgs e) => HandleRoomClick("Room 7");
        private void ROOM8_Click(object sender, EventArgs e) => HandleRoomClick("Room 8");
        private void ROOM9_Click(object sender, EventArgs e) => HandleRoomClick("Room 9");
        private void ROOM10_Click(object sender, EventArgs e) => HandleRoomClick("Room 10");
        private void ROOM11_Click(object sender, EventArgs e) => HandleRoomClick("Room 11");
        private void ROOM12_Click(object sender, EventArgs e) => HandleRoomClick("Room 12");

        private void ROOM_Load(object sender, EventArgs e) { }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
    }
}
