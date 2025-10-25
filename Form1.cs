using System;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace signin
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Enter your credentials to log in.");
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            txtbx_email_login.ForeColor = System.Drawing.Color.Black;
        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {
            txtbx_pass_login.ForeColor = System.Drawing.Color.Black;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string email = txtbx_email_login.Text.Trim();
            string password = txtbx_pass_login.Text.Trim();

            // 🔒 Password length check
            if (password.Length < 12)
            {
                MessageBox.Show("Password must be at least 12 characters long.", "Weak Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            // 🔒 Special character check
            if (!Regex.IsMatch(password, @"[!@#$%^&*(),.?""{}|<>]"))
            {
                MessageBox.Show("Password must contain at least one special character (!@#$%^&* etc.).", "Weak Password",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DbConnection db = new DbConnection();
                var result = db.AuthenticateUser(email, password);

                if (result.success)
                {
                    string roleNorm = result.role?.Trim().ToLower();

                    if (roleNorm == "admin" || roleNorm.Contains("admin"))
                    {
                        MessageBox.Show("Welcome Admin!", "Login Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Dashboard dashboard = new Dashboard("Admin"); // ✅ pass role
                        dashboard.Show();
                        this.Hide();
                        return;
                    }
                    else if (roleNorm == "employee" || roleNorm.Contains("employee"))
                    {
                        MessageBox.Show("Welcome Employee!", "Login Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        Dashboard dashboard = new Dashboard("Employee"); // ✅ pass role
                        dashboard.Show();
                        this.Hide();
                        return;
                    }
                    else if (result.role == "Guest" && result.guestId.HasValue)
                    {
                        MessageBox.Show("Welcome Guest!", "Login Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);

                        // 🟢 Show your latest CUSTOMERWINDOW design
                        CUSTOMERWINDOW guest = new CUSTOMERWINDOW(result.guestId.Value);
                        guest.WindowState = FormWindowState.Maximized; // fullscreen for better display
                        guest.Show();

                        this.Hide();
                        return;
                    }

                    {
                        MessageBox.Show("Invalid role or missing GuestID.", "Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    MessageBox.Show("Login failed. Please check your email or password.", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            // Toggle password visibility
            if (checkBox1.Checked)
            {
                txtbx_pass_login.UseSystemPasswordChar = false;
            }
            else
            {
                txtbx_pass_login.UseSystemPasswordChar = true;
            }
        }


        private void Form1_Load(object sender, EventArgs e)
        {
            // 🧹 Removed logo-loading code
            // No pictureBoxLogo anymore, so nothing to load.
        }

        // ? Open Add Guest Account form
        private void linkCreateAccount_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            ADDGUESTACCOUNT addGuestForm = new ADDGUESTACCOUNT();
            addGuestForm.Show();
            this.Hide();
        }
    }
}
