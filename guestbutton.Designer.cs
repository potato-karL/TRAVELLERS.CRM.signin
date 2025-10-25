namespace signin
{
    partial class guestbutton
    {
        private System.ComponentModel.IContainer components = null;
        private Panel panel1;
        private Panel panel2;
        private FlowLayoutPanel sidebarFlow;
        private Label label1;
        private Button button1, button2, button3, button4, button5, button6, button7;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panel1 = new Panel();
            sidebarFlow = new FlowLayoutPanel();
            button1 = new Button();
            button3 = new Button();
            button6 = new Button();
            button2 = new Button();
            button4 = new Button();
            button5 = new Button();
            button7 = new Button();
            label1 = new Label();
            panel2 = new Panel();
            panel1.SuspendLayout();
            sidebarFlow.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(44, 62, 80);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(sidebarFlow);
            panel1.Controls.Add(label1);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(280, 804);
            panel1.TabIndex = 1;
            // 
            // sidebarFlow
            // 
            sidebarFlow.AutoScroll = true;
            sidebarFlow.Controls.Add(button1);
            sidebarFlow.Controls.Add(button3);
            sidebarFlow.Controls.Add(button6);
            sidebarFlow.Controls.Add(button2);
            sidebarFlow.Controls.Add(button4);
            sidebarFlow.Controls.Add(button5);
            sidebarFlow.Controls.Add(button7);
            sidebarFlow.Dock = DockStyle.Fill;
            sidebarFlow.FlowDirection = FlowDirection.TopDown;
            sidebarFlow.Location = new Point(0, 80);
            sidebarFlow.Name = "sidebarFlow";
            sidebarFlow.Padding = new Padding(10);
            sidebarFlow.Size = new Size(278, 722);
            sidebarFlow.TabIndex = 0;
            sidebarFlow.WrapContents = false;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(44, 62, 80);
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(15, 25);
            button1.Margin = new Padding(5, 15, 5, 15);
            button1.Name = "button1";
            button1.Size = new Size(240, 90);
            button1.TabIndex = 0;
            button1.Text = "Amenities";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(44, 62, 80);
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(15, 145);
            button3.Margin = new Padding(5, 15, 5, 15);
            button3.Name = "button3";
            button3.Size = new Size(240, 90);
            button3.TabIndex = 1;
            button3.Text = "Check-In";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(44, 62, 80);
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(15, 265);
            button6.Margin = new Padding(5, 15, 5, 15);
            button6.Name = "button6";
            button6.Size = new Size(240, 90);
            button6.TabIndex = 2;
            button6.Text = "In House";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(44, 62, 80);
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(15, 385);
            button2.Margin = new Padding(5, 15, 5, 15);
            button2.Name = "button2";
            button2.Size = new Size(240, 90);
            button2.TabIndex = 3;
            button2.Text = "Guest Management";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(44, 62, 80);
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(15, 505);
            button4.Margin = new Padding(5, 15, 5, 15);
            button4.Name = "button4";
            button4.Size = new Size(240, 90);
            button4.TabIndex = 4;
            button4.Text = "User Add";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(44, 62, 80);
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(15, 625);
            button5.Margin = new Padding(5, 15, 5, 15);
            button5.Name = "button5";
            button5.Size = new Size(240, 90);
            button5.TabIndex = 5;
            button5.Text = "Room";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(44, 62, 80);
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button7.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            button7.ForeColor = Color.White;
            button7.Location = new Point(15, 745);
            button7.Margin = new Padding(5, 15, 5, 15);
            button7.Name = "button7";
            button7.Size = new Size(240, 90);
            button7.TabIndex = 6;
            button7.Text = "Booking";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click_1;
            // 
            // label1
            // 
            label1.BackColor = Color.FromArgb(52, 73, 94);
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(278, 80);
            label1.TabIndex = 1;
            label1.Text = "Transactions";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            panel2.AutoScroll = true;
            panel2.BackColor = Color.WhiteSmoke;
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(280, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(1230, 804);
            panel2.TabIndex = 0;
            // 
            // guestbutton
            // 
            ClientSize = new Size(1510, 804);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "guestbutton";
            Text = "Guest Dashboard";
            Load += guestbutton_Load;
            panel1.ResumeLayout(false);
            sidebarFlow.ResumeLayout(false);
            ResumeLayout(false);
        }
    }
}
