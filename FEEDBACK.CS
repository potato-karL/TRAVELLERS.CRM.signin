using System;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class FEEDBACK : Form
    {
        private DbConnection dbConnection;
        private int selectedRating = 0;

        public FEEDBACK()
        {
            InitializeComponent();
            dbConnection = new DbConnection();
        }

        private void FEEDBACK_Load(object sender, EventArgs e)
        {
            textBox1.Focus();

            // Hover effects for submit button
            button1.MouseEnter += (s, ev) => { button1.BackColor = Color.FromArgb(50, 50, 100); };
            button1.MouseLeave += (s, ev) => { button1.BackColor = Color.FromArgb(72, 61, 139); };

            // Initialize star buttons
            InitializeStarRating();
        }

        private void InitializeStarRating()
        {
            // Add click handlers for star buttons
            btnStar1.Click += (s, e) => SetRating(1);
            btnStar2.Click += (s, e) => SetRating(2);
            btnStar3.Click += (s, e) => SetRating(3);
            btnStar4.Click += (s, e) => SetRating(4);
            btnStar5.Click += (s, e) => SetRating(5);

            // Add hover effects
            btnStar1.MouseEnter += (s, e) => HoverStars(1);
            btnStar2.MouseEnter += (s, e) => HoverStars(2);
            btnStar3.MouseEnter += (s, e) => HoverStars(3);
            btnStar4.MouseEnter += (s, e) => HoverStars(4);
            btnStar5.MouseEnter += (s, e) => HoverStars(5);

            panelStars.MouseLeave += (s, e) => UpdateStarDisplay();
        }

        private void SetRating(int rating)
        {
            selectedRating = rating;
            UpdateStarDisplay();
        }

        private void HoverStars(int hoverRating)
        {
            UpdateStarDisplay(hoverRating);
        }

        private void UpdateStarDisplay(int? hoverRating = null)
        {
            int displayRating = hoverRating ?? selectedRating;

            btnStar1.Text = displayRating >= 1 ? "★" : "☆";
            btnStar2.Text = displayRating >= 2 ? "★" : "☆";
            btnStar3.Text = displayRating >= 3 ? "★" : "☆";
            btnStar4.Text = displayRating >= 4 ? "★" : "☆";
            btnStar5.Text = displayRating >= 5 ? "★" : "☆";

            // Update colors
            Color filledColor = Color.FromArgb(255, 215, 0); // Gold
            Color emptyColor = Color.FromArgb(180, 180, 180); // Gray

            btnStar1.ForeColor = displayRating >= 1 ? filledColor : emptyColor;
            btnStar2.ForeColor = displayRating >= 2 ? filledColor : emptyColor;
            btnStar3.ForeColor = displayRating >= 3 ? filledColor : emptyColor;
            btnStar4.ForeColor = displayRating >= 4 ? filledColor : emptyColor;
            btnStar5.ForeColor = displayRating >= 5 ? filledColor : emptyColor;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                string guestName = textBox1.Text.Trim();
                string email = textBox2.Text.Trim();
                string contactNumber = textBox3.Text.Trim();
                string comment = richTextBox1.Text.Trim();

                // Validation
                if (string.IsNullOrEmpty(guestName))
                {
                    MessageBox.Show("Please enter your name.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox1.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(email))
                {
                    MessageBox.Show("Please enter your email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox2.Focus();
                    return;
                }

                if (!IsValidEmail(email))
                {
                    MessageBox.Show("Please enter a valid email address.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox2.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(contactNumber))
                {
                    MessageBox.Show("Please enter your contact number.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    textBox3.Focus();
                    return;
                }

                if (selectedRating == 0)
                {
                    MessageBox.Show("Please rate your experience by clicking on the stars.", "Validation Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Map to your existing database structure:
                // Subject = Contact Number
                // Message = Rating (stars) + Comment
                string subject = contactNumber;
                string message = $"Rating: {selectedRating} Star{(selectedRating > 1 ? "s" : "")}";

                if (!string.IsNullOrEmpty(comment))
                {
                    message += $"\nComment: {comment}";
                }

                // Save using existing method
                bool success = dbConnection.SaveCustomerFeedback(guestName, email, subject, message);

                if (success)
                {
                    MessageBox.Show("Thank you for your feedback! We appreciate your input and will review it soon.",
                        "Feedback Submitted Successfully",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("Sorry, there was an error submitting your feedback. Please try again.",
                        "Submission Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An unexpected error occurred: {ex.Message}",
                    "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            textBox1.Clear();
            textBox2.Clear();
            textBox3.Clear();
            richTextBox1.Clear();
            selectedRating = 0;
            UpdateStarDisplay();
            textBox1.Focus();
        }

        private bool IsValidEmail(string email)
        {
            try
            {
                var addr = new System.Net.Mail.MailAddress(email);
                return addr.Address == email;
            }
            catch
            {
                return false;
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Hide();
            CUSTOMERWINDOW customerWindow = new CUSTOMERWINDOW();
            customerWindow.Show();
        }

        private void FEEDBACK_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Optional: Application.Exit();
        }

        private void panel1_Paint(object sender, PaintEventArgs e) { }
        private void textBox1_TextChanged(object sender, EventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }
        private void textBox3_TextChanged(object sender, EventArgs e) { }
    }
}