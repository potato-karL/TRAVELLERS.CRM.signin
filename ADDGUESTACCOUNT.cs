using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace signin
{
    public partial class ADDGUESTACCOUNT : Form
    {
        public ADDGUESTACCOUNT()
        {
            InitializeComponent();
        }

        private void btnAddGuest_Click(object sender, EventArgs e)
        {
            string guestName = txtFullName.Text.Trim();
            string contact = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string username = txtUsername.Text.Trim();
            string password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(guestName) ||
                string.IsNullOrWhiteSpace(contact) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("All fields are required.", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // ✅ Password minimum length check
            if (password.Length < 12)
            {
                MessageBox.Show("Password must be at least 12 characters long.", "Weak Password",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DbConnection db = new DbConnection();
                bool success = db.RegisterGuest(guestName, contact, email, username, password);

                if (success)
                {
                    MessageBox.Show("Guest account added successfully!", "Success",
                                    MessageBoxButtons.OK, MessageBoxIcon.Information);

                    txtFullName.Clear();
                    txtPhone.Clear();
                    txtEmail.Clear();
                    txtUsername.Clear();
                    txtPassword.Clear();
                }
                else
                {
                    MessageBox.Show("Failed to add guest.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message,
                                "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void panelCard_Paint(object sender, PaintEventArgs e)
        {

        }

        private void ADDGUESTACCOUNT_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Create a new instance of Form1
            Form1 form1 = new Form1();

            // Show Form1
            form1.Show();

            // Close or hide the current form (so it doesn’t stay open)
            this.Close();
        }

    }
}