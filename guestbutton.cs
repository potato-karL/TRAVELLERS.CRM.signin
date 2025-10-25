using System;
using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    public partial class guestbutton : Form
    {
        public guestbutton()
        {
            InitializeComponent();
            panel2.AutoScroll = true; // Enable scrolling in main panel
        }

        private void guestbutton_Load(object sender, EventArgs e)
        {
            panel2.AutoScroll = true;

            // ✅ Apply new Dashboard-style sidebar theme
            SetupSidebarButton(button1, "Amenities", button1_Click);
            SetupSidebarButton(button2, "Guest Management", button2_Click);
            SetupSidebarButton(button3, "Check-In", button3_Click);
            SetupSidebarButton(button7, "Booking", button7_Click_1);
            SetupSidebarButton(button4, "User Add", button4_Click);
            SetupSidebarButton(button5, "Room", button5_Click);
            SetupSidebarButton(button6, "In House", button6_Click);
        }

        // Button click methods
        private void button1_Click(object sender, EventArgs e)
        {
            OpenChildForm(new AMENTIES(), panel2);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            OpenChildForm(new GuestManagement(), panel2);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHECK_IN(), panel2);
        }

        private void button4_Click(object sender, EventArgs e)
        {
            OpenChildForm(new USERADD(), panel2);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            OpenChildForm(new ROOM(), panel2);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            OpenChildForm(new CHECKED_INN(), panel2);
        }

        private void button7_Click_1(object sender, EventArgs e)
        {
            OpenChildForm(new BOOKINGTRANSACTION(), panel2);
        }

        // Helper: embed a child form in panel2
        private void OpenChildForm(Form childForm, Panel panelContainer)
        {
            panelContainer.Controls.Clear();       // Clear previous child form
            childForm.TopLevel = false;            // Not a top-level window
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;       // Fill panel
            panelContainer.Controls.Add(childForm);
            panelContainer.Tag = childForm;
            childForm.BringToFront();
            childForm.Show();
        }

        // ✅ Sidebar button styling helper (Dashboard theme)
        private void SetupSidebarButton(Button btn, string text, EventHandler clickHandler)
        {
            btn.Width = 240;
            btn.Height = 90; // Bigger buttons to use sidebar space
            btn.Margin = new Padding(5, 10, 5, 10);
            btn.BackColor = Color.FromArgb(44, 62, 80);       // Dark blue (same as Dashboard sidebar)
            btn.ForeColor = Color.White;
            btn.FlatStyle = FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btn.Text = text;
            btn.UseVisualStyleBackColor = false;
            btn.Click += clickHandler;

            // Hover effect (blue shades)
            btn.MouseEnter += (s, e) => { btn.BackColor = Color.FromArgb(52, 152, 219); };
            btn.MouseLeave += (s, e) => { btn.BackColor = Color.FromArgb(44, 62, 80); };
        }

        // Unused handlers (can be deleted if not needed)
        private void button1_Click_1(object sender, EventArgs e) { }
        private void button3_Click_1(object sender, EventArgs e) { }
        private void sidebarFlow_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
    }
}
