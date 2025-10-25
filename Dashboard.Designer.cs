using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    partial class Dashboard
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
            splitContainer1 = new SplitContainer();
            button7 = new Button();
            button6 = new Button();
            buttonLogout = new Button();
            buttonInventory = new Button();
            button20 = new Button();
            button4 = new Button();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            button5 = new Button();
            label1 = new Label();
            pictureBoxLogo = new PictureBox();
            panel2 = new Panel();
            textBox2 = new TextBox();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.BackColor = Color.FromArgb(44, 62, 80);
            splitContainer1.Panel1.Controls.Add(button7);
            splitContainer1.Panel1.Controls.Add(button6);
            splitContainer1.Panel1.Controls.Add(buttonLogout);
            splitContainer1.Panel1.Controls.Add(buttonInventory);
            splitContainer1.Panel1.Controls.Add(button20);
            splitContainer1.Panel1.Controls.Add(button4);
            splitContainer1.Panel1.Controls.Add(button3);
            splitContainer1.Panel1.Controls.Add(button2);
            splitContainer1.Panel1.Controls.Add(button1);
            splitContainer1.Panel1.Controls.Add(button5);
            splitContainer1.Panel1.Controls.Add(label1);
            splitContainer1.Panel1.Controls.Add(pictureBoxLogo);
            splitContainer1.Panel1.ForeColor = Color.White;
            splitContainer1.Panel1.Padding = new Padding(5);
            splitContainer1.Panel1.Paint += splitContainer1_Panel1_Paint;
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.BackColor = Color.WhiteSmoke;
            splitContainer1.Panel2.Controls.Add(panel2);
            splitContainer1.Size = new Size(1217, 799);
            splitContainer1.SplitterDistance = 219;
            splitContainer1.TabIndex = 0;
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(44, 62, 80);
            button7.Dock = DockStyle.Top;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button7.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button7.ForeColor = Color.White;
            button7.Location = new Point(5, 617);
            button7.Margin = new Padding(0, 8, 0, 8);
            button7.Name = "button7";
            button7.Padding = new Padding(20, 0, 0, 0);
            button7.Size = new Size(209, 43);
            button7.TabIndex = 10;
            button7.Text = "Maintenance";
            button7.TextAlign = ContentAlignment.MiddleLeft;
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(44, 62, 80);
            button6.Dock = DockStyle.Top;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button6.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button6.ForeColor = Color.White;
            button6.Location = new Point(5, 569);
            button6.Margin = new Padding(0, 8, 0, 8);
            button6.Name = "button6";
            button6.Padding = new Padding(20, 0, 0, 0);
            button6.Size = new Size(209, 48);
            button6.TabIndex = 9;
            button6.Text = "View Archive";
            button6.TextAlign = ContentAlignment.MiddleLeft;
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // buttonLogout
            // 
            buttonLogout.BackColor = Color.FromArgb(44, 62, 80);
            buttonLogout.Dock = DockStyle.Bottom;
            buttonLogout.FlatAppearance.BorderSize = 0;
            buttonLogout.FlatAppearance.MouseDownBackColor = Color.FromArgb(169, 50, 38);
            buttonLogout.FlatAppearance.MouseOverBackColor = Color.FromArgb(231, 76, 60);
            buttonLogout.FlatStyle = FlatStyle.Flat;
            buttonLogout.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            buttonLogout.ForeColor = Color.White;
            buttonLogout.Location = new Point(5, 733);
            buttonLogout.Margin = new Padding(0, 8, 0, 8);
            buttonLogout.Name = "buttonLogout";
            buttonLogout.Padding = new Padding(20, 0, 0, 0);
            buttonLogout.Size = new Size(209, 61);
            buttonLogout.TabIndex = 8;
            buttonLogout.Text = "Logout";
            buttonLogout.TextAlign = ContentAlignment.MiddleLeft;
            buttonLogout.UseVisualStyleBackColor = false;
            buttonLogout.Click += buttonLogout_Click;
            // 
            // buttonInventory
            // 
            buttonInventory.BackColor = Color.FromArgb(44, 62, 80);
            buttonInventory.Dock = DockStyle.Top;
            buttonInventory.FlatAppearance.BorderSize = 0;
            buttonInventory.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            buttonInventory.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            buttonInventory.FlatStyle = FlatStyle.Flat;
            buttonInventory.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            buttonInventory.ForeColor = Color.White;
            buttonInventory.Location = new Point(5, 524);
            buttonInventory.Margin = new Padding(0, 8, 0, 8);
            buttonInventory.Name = "buttonInventory";
            buttonInventory.Padding = new Padding(20, 0, 0, 0);
            buttonInventory.Size = new Size(209, 45);
            buttonInventory.TabIndex = 7;
            buttonInventory.Text = "Inventory";
            buttonInventory.TextAlign = ContentAlignment.MiddleLeft;
            buttonInventory.UseVisualStyleBackColor = false;
            buttonInventory.Click += buttonInventory_Click;
            // 
            // button20
            // 
            button20.BackColor = Color.FromArgb(44, 62, 80);
            button20.Dock = DockStyle.Top;
            button20.FlatAppearance.BorderSize = 0;
            button20.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button20.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button20.FlatStyle = FlatStyle.Flat;
            button20.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button20.ForeColor = Color.White;
            button20.Location = new Point(5, 479);
            button20.Margin = new Padding(0, 8, 0, 8);
            button20.Name = "button20";
            button20.Padding = new Padding(20, 0, 0, 0);
            button20.Size = new Size(209, 45);
            button20.TabIndex = 0;
            button20.Text = "View Feedback";
            button20.TextAlign = ContentAlignment.MiddleLeft;
            button20.UseVisualStyleBackColor = false;
            button20.Click += button20_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(44, 62, 80);
            button4.Dock = DockStyle.Top;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button4.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button4.ForeColor = Color.White;
            button4.Location = new Point(5, 430);
            button4.Margin = new Padding(0, 8, 0, 8);
            button4.Name = "button4";
            button4.Padding = new Padding(20, 0, 0, 0);
            button4.Size = new Size(209, 49);
            button4.TabIndex = 2;
            button4.Text = "Reports";
            button4.TextAlign = ContentAlignment.MiddleLeft;
            button4.UseVisualStyleBackColor = false;
            button4.Click += buttonReport_Click;
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(44, 62, 80);
            button3.Dock = DockStyle.Top;
            button3.FlatAppearance.BorderSize = 0;
            button3.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button3.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button3.ForeColor = Color.White;
            button3.Location = new Point(5, 381);
            button3.Margin = new Padding(0, 8, 0, 8);
            button3.Name = "button3";
            button3.Padding = new Padding(20, 0, 0, 0);
            button3.Size = new Size(209, 49);
            button3.TabIndex = 3;
            button3.Text = "Billing";
            button3.TextAlign = ContentAlignment.MiddleLeft;
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(44, 62, 80);
            button2.Dock = DockStyle.Top;
            button2.FlatAppearance.BorderSize = 0;
            button2.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button2.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button2.ForeColor = Color.White;
            button2.Location = new Point(5, 322);
            button2.Margin = new Padding(0, 8, 0, 8);
            button2.Name = "button2";
            button2.Padding = new Padding(20, 0, 0, 0);
            button2.Size = new Size(209, 59);
            button2.TabIndex = 4;
            button2.Text = "Guest Management";
            button2.TextAlign = ContentAlignment.MiddleLeft;
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(44, 62, 80);
            button1.Dock = DockStyle.Top;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button1.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(5, 257);
            button1.Margin = new Padding(0, 8, 0, 8);
            button1.Name = "button1";
            button1.Padding = new Padding(20, 0, 0, 0);
            button1.Size = new Size(209, 65);
            button1.TabIndex = 5;
            button1.Text = "Transactions";
            button1.TextAlign = ContentAlignment.MiddleLeft;
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(44, 62, 80);
            button5.Dock = DockStyle.Top;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatAppearance.MouseDownBackColor = Color.FromArgb(41, 128, 185);
            button5.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            button5.ForeColor = Color.White;
            button5.Location = new Point(5, 192);
            button5.Margin = new Padding(0, 8, 0, 8);
            button5.Name = "button5";
            button5.Padding = new Padding(20, 0, 0, 0);
            button5.Size = new Size(209, 65);
            button5.TabIndex = 6;
            button5.Text = "Dashboard";
            button5.TextAlign = ContentAlignment.MiddleLeft;
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click_1;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(5, 112);
            label1.Name = "label1";
            label1.Size = new Size(209, 80);
            label1.TabIndex = 6;
            label1.Text = "DASHBOARD";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            label1.Click += label1_Click;
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.FromArgb(44, 62, 80);
            pictureBoxLogo.Dock = DockStyle.Top;
            pictureBoxLogo.Image = Properties.Resources.TravellersLogo__2_;
            pictureBoxLogo.Location = new Point(5, 5);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(209, 107);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBoxLogo.TabIndex = 8;
            pictureBoxLogo.TabStop = false;
            // 
            // panel2
            // 
            panel2.Controls.Add(textBox2);
            panel2.Dock = DockStyle.Fill;
            panel2.ForeColor = Color.Black;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(994, 799);
            panel2.TabIndex = 0;
            panel2.Paint += panel2_Paint;
            // 
            // textBox2
            // 
            textBox2.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            textBox2.Location = new Point(781, 15);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(200, 23);
            textBox2.TabIndex = 3;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // Dashboard
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1217, 799);
            Controls.Add(splitContainer1);
            Name = "Dashboard";
            Text = "Dashboard";
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private SplitContainer splitContainer1;
        private Button button2;
        private Button button1;
        private Panel panel2;
        private TextBox textBox2;
        private Button button20;
        private Button button4;
        private Button button3;
        private Label label1;
        private Button button5;
        private Button buttonInventory;
        private Button buttonLogout;
        private PictureBox pictureBoxLogo;
        private Button button6;
        private Button button7;
    }
}