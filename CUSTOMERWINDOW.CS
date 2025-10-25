using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace signin
{
    public partial class CUSTOMERWINDOW : Form
    {
        private int? currentGuestId;

        // Constructor for logged-in guest
        public CUSTOMERWINDOW(int guestId)
        {
            InitializeComponent();
            currentGuestId = guestId;
        }

        // Default constructor (for design/testing only)
        public CUSTOMERWINDOW()
        {
            InitializeComponent();
        }

        private void CUSTOMERWINDOW_Load(object sender, EventArgs e)
        {
            ApplyModernStyling();
            CenterButtons();
        }

        private void ApplyModernStyling()
        {
            // Define modern gradient colors for each button
            Color[] startColors = {
                Color.FromArgb(44, 62, 80),   // Rooms
                Color.FromArgb(44, 62, 80),   // Description
                Color.FromArgb(44, 62, 80),   // Booking
                Color.FromArgb(44, 62, 80),   // Amenities
                Color.FromArgb(44, 62, 80)    // Feedback
            };

            Color[] endColors = {
                Color.FromArgb(44, 62, 80),   // Rooms dark
                Color.FromArgb(44, 62, 80),   // Description dark
                Color.FromArgb(44, 62, 80),   // Booking dark
                Color.FromArgb(44, 62, 80),   // Amenities dark
                Color.FromArgb(44, 62, 80)    // Feedback dark
            };

            string[] icons = { "🏨", "📖", "📅", "🎯", "💬" };
            string[] texts = { "ROOMS", "DESCRIPTION", "BOOK NOW", "AMENITIES", "FEEDBACK" };
            Button[] buttons = { btnRooms, btnDescription, btnBooking, btnAmenities, btnFeedback };

            for (int i = 0; i < buttons.Length; i++)
            {
                Button btn = buttons[i];
                int index = i;

                btn.Text = $"{icons[i]}  {texts[i]}";
                btn.FlatStyle = FlatStyle.Flat;
                btn.FlatAppearance.BorderSize = 0;
                btn.ForeColor = Color.White;
                btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                btn.Cursor = Cursors.Hand;
                btn.Width = 600;
                btn.Height = 80;
                btn.BackColor = startColors[i];

                // Add shadow effect
                btn.FlatAppearance.MouseOverBackColor = endColors[i];

                // Rounded corners
                RoundButton(btn, 12);

                // Hover animations
                btn.MouseEnter += (s, ev) =>
                {
                    btn.BackColor = endColors[index];
                    btn.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
                };

                btn.MouseLeave += (s, ev) =>
                {
                    btn.BackColor = startColors[index];
                    btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
                };
            }

            // Style the LOGOUT button separately
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.ForeColor = Color.White;
            button1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button1.Cursor = Cursors.Hand;
            button1.Width = 600;
            button1.Height = 80;
            button1.BackColor = Color.FromArgb(192, 0, 0);

            RoundButton(button1, 12);

            // Logout button hover effect
            button1.MouseEnter += (s, ev) =>
            {
                button1.BackColor = Color.FromArgb(150, 0, 0);
                button1.Font = new Font("Segoe UI", 17F, FontStyle.Bold);
            };

            button1.MouseLeave += (s, ev) =>
            {
                button1.BackColor = Color.FromArgb(192, 0, 0);
                button1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            };
        }

        private void RoundButton(Button btn, int radius)
        {
            btn.Paint += (s, e) =>
            {
                e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using (GraphicsPath path = GetRoundedRectangle(btn.ClientRectangle, radius))
                {
                    btn.Region = new Region(path);
                }
            };
        }

        private GraphicsPath GetRoundedRectangle(Rectangle bounds, int radius)
        {
            int diameter = radius * 2;
            Size size = new Size(diameter, diameter);
            Rectangle arc = new Rectangle(bounds.Location, size);
            GraphicsPath path = new GraphicsPath();

            if (radius == 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(arc, 180, 90);
            arc.X = bounds.Right - diameter;
            path.AddArc(arc, 270, 90);
            arc.Y = bounds.Bottom - diameter;
            path.AddArc(arc, 0, 90);
            arc.X = bounds.Left;
            path.AddArc(arc, 90, 90);
            path.CloseFigure();
            return path;
        }

        private void CenterButtons()
        {
            int totalButtons = 6;  // CHANGED: Now includes LOGOUT button
            int buttonHeight = 80;
            int spacing = 20;

            int totalHeight = (totalButtons * buttonHeight) + ((totalButtons - 1) * spacing);
            int startY = (panelContainer.Height - totalHeight) / 2;

            // CHANGED: Added button1 (LOGOUT) to the array
            Button[] buttons = { btnRooms, btnDescription, btnBooking, btnAmenities, btnFeedback, button1 };

            for (int i = 0; i < buttons.Length; i++)
            {
                var btn = buttons[i];
                btn.Top = startY + i * (buttonHeight + spacing);
                btn.Left = (panelContainer.Width - btn.Width) / 2;
            }
        }

        private void CUSTOMERWINDOW_Resize(object sender, EventArgs e)
        {
            CenterButtons();
        }

        private void panelContainer_Resize(object sender, EventArgs e)
        {
            CenterButtons();
        }

        private void btnRooms_Click(object sender, EventArgs e)
        {
            try
            {
                ROOM roomForm = new ROOM();
                roomForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Rooms: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDescription_Click(object sender, EventArgs e)
        {
            try
            {
                DESCRIPTION descriptionForm = new DESCRIPTION();
                descriptionForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Description: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBooking_Click(object sender, EventArgs e)
        {
            try
            {
                NEWBOOKING bookingForm = new NEWBOOKING(currentGuestId);
                bookingForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Booking: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAmenities_Click(object sender, EventArgs e)
        {
            try
            {
                AMENTIES amenitiesForm = new AMENTIES();
                amenitiesForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Amenities: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnFeedback_Click(object sender, EventArgs e)
        {
            try
            {
                FEEDBACK feedbackForm = new FEEDBACK();
                feedbackForm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error opening Feedback: {ex.Message}", "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblWelcome_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Welcome to Travellers Inn!\n\nYour comfort is our priority.",
                          "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void panelContainer_Paint(object sender, PaintEventArgs e)
        {
            // Optional: Add custom painting if needed
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form1 = new Form1();

            // Show Form1
            form1.Show();

            // Close or hide the current form (so it doesn't stay open)
            this.Close();
        }
    }
}