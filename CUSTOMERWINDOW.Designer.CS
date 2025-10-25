using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    partial class CUSTOMERWINDOW
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelHeader = new Panel();
            lblSubtitle = new Label();
            lblWelcome = new Label();
            panelContainer = new Panel();
            button1 = new Button();
            btnFeedback = new Button();
            btnAmenities = new Button();
            btnBooking = new Button();
            btnDescription = new Button();
            btnRooms = new Button();
            panelFooter = new Panel();
            lblFooter = new Label();
            panelHeader.SuspendLayout();
            panelContainer.SuspendLayout();
            panelFooter.SuspendLayout();
            SuspendLayout();
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(30, 41, 59);
            panelHeader.Controls.Add(lblSubtitle);
            panelHeader.Controls.Add(lblWelcome);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(0, 0);
            panelHeader.Name = "panelHeader";
            panelHeader.Padding = new Padding(30, 20, 30, 20);
            panelHeader.Size = new Size(1374, 140);
            panelHeader.TabIndex = 0;
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new Font("Segoe UI", 12F, FontStyle.Italic);
            lblSubtitle.ForeColor = Color.FromArgb(203, 213, 225);
            lblSubtitle.Location = new Point(45, 95);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new Size(391, 21);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Your comfort is our priority. Explore our services below.";
            // 
            // lblWelcome
            // 
            lblWelcome.AutoSize = true;
            lblWelcome.Cursor = Cursors.Hand;
            lblWelcome.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblWelcome.ForeColor = Color.White;
            lblWelcome.Location = new Point(35, 30);
            lblWelcome.Name = "lblWelcome";
            lblWelcome.Size = new Size(590, 51);
            lblWelcome.TabIndex = 0;
            lblWelcome.Text = " WELCOME TO TRAVELLERS INN";
            lblWelcome.Click += lblWelcome_Click;
            // 
            // panelContainer
            // 
            panelContainer.AutoScroll = true;
            panelContainer.BackColor = Color.FromArgb(248, 249, 250);
            panelContainer.Controls.Add(button1);
            panelContainer.Controls.Add(btnFeedback);
            panelContainer.Controls.Add(btnAmenities);
            panelContainer.Controls.Add(btnBooking);
            panelContainer.Controls.Add(btnDescription);
            panelContainer.Controls.Add(btnRooms);
            panelContainer.Dock = DockStyle.Fill;
            panelContainer.Location = new Point(0, 140);
            panelContainer.Name = "panelContainer";
            panelContainer.Padding = new Padding(50, 40, 50, 40);
            panelContainer.Size = new Size(1374, 578);
            panelContainer.TabIndex = 1;
            panelContainer.Paint += panelContainer_Paint;
            panelContainer.Resize += panelContainer_Resize;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(192, 0, 0);
            button1.Cursor = Cursors.Hand;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(387, 455);
            button1.Name = "button1";
            button1.Size = new Size(600, 80);
            button1.TabIndex = 5;
            button1.Text = "  LOGOUT";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // btnFeedback
            // 
            btnFeedback.BackColor = Color.FromArgb(30, 41, 59);
            btnFeedback.Cursor = Cursors.Hand;
            btnFeedback.FlatAppearance.BorderSize = 0;
            btnFeedback.FlatStyle = FlatStyle.Flat;
            btnFeedback.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnFeedback.ForeColor = Color.White;
            btnFeedback.Location = new Point(387, 363);
            btnFeedback.Name = "btnFeedback";
            btnFeedback.Size = new Size(600, 80);
            btnFeedback.TabIndex = 4;
            btnFeedback.Text = "💬  FEEDBACK";
            btnFeedback.UseVisualStyleBackColor = false;
            btnFeedback.Click += btnFeedback_Click;
            // 
            // btnAmenities
            // 
            btnAmenities.BackColor = Color.FromArgb(30, 41, 59);
            btnAmenities.Cursor = Cursors.Hand;
            btnAmenities.FlatAppearance.BorderSize = 0;
            btnAmenities.FlatStyle = FlatStyle.Flat;
            btnAmenities.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnAmenities.ForeColor = Color.White;
            btnAmenities.Location = new Point(387, 277);
            btnAmenities.Name = "btnAmenities";
            btnAmenities.Size = new Size(600, 80);
            btnAmenities.TabIndex = 3;
            btnAmenities.Text = "🎯  AMENITIES";
            btnAmenities.UseVisualStyleBackColor = false;
            btnAmenities.Click += btnAmenities_Click;
            // 
            // btnBooking
            // 
            btnBooking.BackColor = Color.FromArgb(30, 41, 59);
            btnBooking.Cursor = Cursors.Hand;
            btnBooking.FlatAppearance.BorderSize = 0;
            btnBooking.FlatStyle = FlatStyle.Flat;
            btnBooking.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnBooking.ForeColor = Color.White;
            btnBooking.Location = new Point(387, 191);
            btnBooking.Name = "btnBooking";
            btnBooking.Size = new Size(600, 80);
            btnBooking.TabIndex = 2;
            btnBooking.Text = "📅  BOOK NOW";
            btnBooking.UseVisualStyleBackColor = false;
            btnBooking.Click += btnBooking_Click;
            // 
            // btnDescription
            // 
            btnDescription.BackColor = Color.FromArgb(30, 41, 59);
            btnDescription.Cursor = Cursors.Hand;
            btnDescription.FlatAppearance.BorderSize = 0;
            btnDescription.FlatStyle = FlatStyle.Flat;
            btnDescription.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnDescription.ForeColor = Color.White;
            btnDescription.Location = new Point(387, 105);
            btnDescription.Name = "btnDescription";
            btnDescription.Size = new Size(600, 80);
            btnDescription.TabIndex = 1;
            btnDescription.Text = "📖  DESCRIPTION";
            btnDescription.UseVisualStyleBackColor = false;
            btnDescription.Click += btnDescription_Click;
            // 
            // btnRooms
            // 
            btnRooms.BackColor = Color.FromArgb(30, 41, 59);
            btnRooms.Cursor = Cursors.Hand;
            btnRooms.FlatAppearance.BorderSize = 0;
            btnRooms.FlatStyle = FlatStyle.Flat;
            btnRooms.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            btnRooms.ForeColor = Color.White;
            btnRooms.Location = new Point(387, 19);
            btnRooms.Name = "btnRooms";
            btnRooms.Size = new Size(600, 80);
            btnRooms.TabIndex = 0;
            btnRooms.Text = "🏨  ROOMS";
            btnRooms.UseVisualStyleBackColor = false;
            btnRooms.Click += btnRooms_Click;
            // 
            // panelFooter
            // 
            panelFooter.BackColor = Color.FromArgb(30, 41, 59);
            panelFooter.Controls.Add(lblFooter);
            panelFooter.Dock = DockStyle.Bottom;
            panelFooter.Location = new Point(0, 718);
            panelFooter.Name = "panelFooter";
            panelFooter.Size = new Size(1374, 50);
            panelFooter.TabIndex = 2;
            // 
            // lblFooter
            // 
            lblFooter.Dock = DockStyle.Fill;
            lblFooter.Font = new Font("Segoe UI", 10F);
            lblFooter.ForeColor = Color.FromArgb(203, 213, 225);
            lblFooter.Location = new Point(0, 0);
            lblFooter.Name = "lblFooter";
            lblFooter.Size = new Size(1374, 50);
            lblFooter.TabIndex = 0;
            lblFooter.Text = "© 2025 Travellers Inn. All rights reserved. | Your Home Away From Home";
            lblFooter.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // CUSTOMERWINDOW
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(248, 249, 250);
            ClientSize = new Size(1374, 768);
            Controls.Add(panelContainer);
            Controls.Add(panelFooter);
            Controls.Add(panelHeader);
            MinimumSize = new Size(900, 600);
            Name = "CUSTOMERWINDOW";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Travellers Inn - Customer Portal";
            Load += CUSTOMERWINDOW_Load;
            Resize += CUSTOMERWINDOW_Resize;
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            panelContainer.ResumeLayout(false);
            panelFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelHeader;
        private Label lblWelcome;
        private Label lblSubtitle;
        private Panel panelContainer;
        private Button btnRooms;
        private Button btnDescription;
        private Button btnBooking;
        private Button btnAmenities;
        private Button btnFeedback;
        private Panel panelFooter;
        private Label lblFooter;
        private Button button1;
    }
}