using System;
using System.Drawing;
using System.Text.RegularExpressions;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace signin
{
    public partial class USERADD : Form
    {
        public USERADD()
        {
            InitializeComponent();
        }

        // --- LABEL EVENTS (help messages) ---
        private void label2_Click(object sender, EventArgs e) =>
            MessageBox.Show("Enter your full name here.");

        private void label3_Click(object sender, EventArgs e) =>
            MessageBox.Show("Enter your email address here.");

        private void label4_Click(object sender, EventArgs e) =>
            MessageBox.Show("Enter your phone number here.");

        private void label5_Click(object sender, EventArgs e) =>
            MessageBox.Show("Enter your role (e.g., admin, user, employee) here.");

        private void label6_Click(object sender, EventArgs e) =>
            MessageBox.Show("Enter your username here.");

        private void label7_Click(object sender, EventArgs e) =>
            MessageBox.Show("Enter your password here.");

        // --- TEXTBOX EVENTS (live validation) ---
        private void txtbx_fullname_useradd_TextChanged(object sender, EventArgs e) =>
            txtbx_fullname_useradd.BackColor = txtbx_fullname_useradd.Text.Length < 2
                ? Color.LightCoral : SystemColors.Window;

        private void txtbx_email_useradd_TextChanged(object sender, EventArgs e)
        {
            bool isValid = Regex.IsMatch(txtbx_email_useradd.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            txtbx_email_useradd.BackColor = isValid ? SystemColors.Window : Color.LightCoral;
        }

        private void txtbx_phone_useradd_TextChanged(object sender, EventArgs e)
        {
            bool isValid = Regex.IsMatch(txtbx_phone_useradd.Text, @"^09\d{9}$");
            txtbx_phone_useradd.BackColor = isValid ? SystemColors.Window : Color.LightCoral;
        }

        private void txtbx_role_useradd_TextChanged(object sender, EventArgs e) =>
            txtbx_role_useradd.BackColor = txtbx_role_useradd.Text.Length < 2
                ? Color.LightCoral : SystemColors.Window;

        private void txtbx_user_useradd_TextChanged(object sender, EventArgs e) =>
            txtbx_user_useradd.BackColor = txtbx_user_useradd.Text.Length < 4
                ? Color.LightCoral : SystemColors.Window;

        private void txtbx_pass_useradd_TextChanged(object sender, EventArgs e) =>
            txtbx_pass_useradd.BackColor = txtbx_pass_useradd.Text.Length < 6
                ? Color.LightCoral : SystemColors.Window;

        // Old button event placeholder
        private void button1_Click(object sender, EventArgs e)
        {
            // All logic has been moved to btn_adduser_Click
        }

        // ##################################################################
        // ## ADD USER (and optionally Employee) ##
        // ##################################################################
        private void btn_adduser_Click(object sender, EventArgs e)
        {
            string fullName = txtbx_fullname_useradd.Text.Trim();
            string email = txtbx_email_useradd.Text.Trim();
            string phone = txtbx_phone_useradd.Text.Trim();
            string role = txtbx_role_useradd.Text.Trim();
            string username = txtbx_user_useradd.Text.Trim();
            string password = txtbx_pass_useradd.Text;

            // --- 1. Validation ---
            if (string.IsNullOrWhiteSpace(fullName) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(role) ||
                string.IsNullOrWhiteSpace(username) ||
                string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("All fields are required!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid email format!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (!Regex.IsMatch(phone, @"^09\d{9}$"))
            {
                MessageBox.Show("Phone number must be 11 digits and start with 09!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (password.Length < 12)
            {
                MessageBox.Show("Password must be at least 12 characters long!", "Validation Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // --- 2. Confirmation Dialog ---
            DialogResult confirmation = MessageBox.Show(
                $"Are you sure you want to add the following user?\n\n" +
                $"Name: {fullName}\n" +
                $"Username: {username}\n" +
                $"Role: {role}",
                "Confirm User Creation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation == DialogResult.No)
            {
                return;
            }

            // --- 3. Database Operation ---
            try
            {
                DbConnection db = new DbConnection();
                bool success = db.RegisterUser(fullName, email, phone, role, username, password);

                if (success)
                {
                    // If role is Employee, insert into Employees table
                    if (role.Equals("Employee", StringComparison.OrdinalIgnoreCase))
                    {
                        bool empSuccess = db.RegisterEmployee(fullName, email, phone, role, username, password);

                        if (!empSuccess)
                        {
                            MessageBox.Show("User created, but failed to add Employee record.", "Warning",
                                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                        else
                        {
                            MessageBox.Show("User and Employee record created successfully!", "Success",
                                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                    }
                    else
                    {
                        MessageBox.Show("User added successfully!", "Success",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }

                    // Clear fields after success
                    txtbx_fullname_useradd.Clear();
                    txtbx_email_useradd.Clear();
                    txtbx_phone_useradd.Clear();
                    txtbx_role_useradd.Clear();
                    txtbx_user_useradd.Clear();
                    txtbx_pass_useradd.Clear();
                }
                else
                {
                    MessageBox.Show("Failed to add user. The username or email might already exist.", "Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while connecting to the database: " + ex.Message,
                                "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void USERADD_Load(object sender, EventArgs e)
        {
            // Code to run when the form loads
        }

        private void panelCard_Paint(object sender, PaintEventArgs e)
        {
            // Custom painting logic for the panel if needed
        }
    }
}
