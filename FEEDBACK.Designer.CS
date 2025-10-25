namespace signin
{
    partial class FEEDBACK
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            label5 = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            richTextBox1 = new RichTextBox();
            button1 = new Button();
            panel1 = new Panel();
            panelStars = new Panel();
            btnStar1 = new Button();
            btnStar2 = new Button();
            btnStar3 = new Button();
            btnStar4 = new Button();
            btnStar5 = new Button();
            lblTitle = new Label();
            panel1.SuspendLayout();
            panelStars.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(245, 245, 250);
            panel1.BorderStyle = BorderStyle.None;
            panel1.Controls.Add(button1);
            panel1.Controls.Add(richTextBox1);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(panelStars);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBox2);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(lblTitle);
            panel1.Location = new Point(230, 30);
            panel1.Name = "panel1";
            panel1.Padding = new Padding(30);
            panel1.Size = new Size(800, 720);
            panel1.TabIndex = 0;
            panel1.Paint += panel1_Paint;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point);
            lblTitle.ForeColor = Color.FromArgb(60, 60, 80);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.Dock = DockStyle.Top;
            lblTitle.Height = 80;
            lblTitle.Text = "─────────────── CUSTOMER FEEDBACK ───────────────";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.ForeColor = Color.FromArgb(60, 60, 80);
            label1.Location = new Point(60, 100);
            label1.Text = "Name:";
            // 
            // textBox1
            // 
            textBox1.Font = new Font("Segoe UI", 11F);
            textBox1.Location = new Point(60, 125);
            textBox1.Size = new Size(680, 28);
            textBox1.BorderStyle = BorderStyle.FixedSingle;
            textBox1.BackColor = Color.White;
            textBox1.TextChanged += textBox1_TextChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.ForeColor = Color.FromArgb(60, 60, 80);
            label2.Location = new Point(60, 170);
            label2.Text = "Email:";
            // 
            // textBox2
            // 
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.Location = new Point(60, 195);
            textBox2.Size = new Size(680, 28);
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.BackColor = Color.White;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.ForeColor = Color.FromArgb(60, 60, 80);
            label3.Location = new Point(60, 240);
            label3.Text = "Contact Number:";
            // 
            // textBox3
            // 
            textBox3.Font = new Font("Segoe UI", 11F);
            textBox3.Location = new Point(60, 265);
            textBox3.Size = new Size(680, 28);
            textBox3.BorderStyle = BorderStyle.FixedSingle;
            textBox3.BackColor = Color.White;
            textBox3.TextChanged += textBox3_TextChanged;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.ForeColor = Color.FromArgb(60, 60, 80);
            label5.Location = new Point(60, 310);
            label5.Text = "How would you rate your experience?";
            // 
            // panelStars
            // 
            panelStars.BackColor = Color.Transparent;
            panelStars.Location = new Point(60, 340);
            panelStars.Size = new Size(400, 50);
            panelStars.Controls.Add(btnStar1);
            panelStars.Controls.Add(btnStar2);
            panelStars.Controls.Add(btnStar3);
            panelStars.Controls.Add(btnStar4);
            panelStars.Controls.Add(btnStar5);
            // 
            // btnStar1
            // 
            btnStar1.BackColor = Color.Transparent;
            btnStar1.FlatStyle = FlatStyle.Flat;
            btnStar1.FlatAppearance.BorderSize = 0;
            btnStar1.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnStar1.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnStar1.Font = new Font("Segoe UI", 32F);
            btnStar1.ForeColor = Color.FromArgb(180, 180, 180);
            btnStar1.Location = new Point(0, 0);
            btnStar1.Size = new Size(70, 50);
            btnStar1.Text = "☆";
            btnStar1.UseVisualStyleBackColor = false;
            btnStar1.Cursor = Cursors.Hand;
            btnStar1.TabStop = false;
            // 
            // btnStar2
            // 
            btnStar2.BackColor = Color.Transparent;
            btnStar2.FlatStyle = FlatStyle.Flat;
            btnStar2.FlatAppearance.BorderSize = 0;
            btnStar2.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnStar2.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnStar2.Font = new Font("Segoe UI", 32F);
            btnStar2.ForeColor = Color.FromArgb(180, 180, 180);
            btnStar2.Location = new Point(70, 0);
            btnStar2.Size = new Size(70, 50);
            btnStar2.Text = "☆";
            btnStar2.UseVisualStyleBackColor = false;
            btnStar2.Cursor = Cursors.Hand;
            btnStar2.TabStop = false;
            // 
            // btnStar3
            // 
            btnStar3.BackColor = Color.Transparent;
            btnStar3.FlatStyle = FlatStyle.Flat;
            btnStar3.FlatAppearance.BorderSize = 0;
            btnStar3.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnStar3.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnStar3.Font = new Font("Segoe UI", 32F);
            btnStar3.ForeColor = Color.FromArgb(180, 180, 180);
            btnStar3.Location = new Point(140, 0);
            btnStar3.Size = new Size(70, 50);
            btnStar3.Text = "☆";
            btnStar3.UseVisualStyleBackColor = false;
            btnStar3.Cursor = Cursors.Hand;
            btnStar3.TabStop = false;
            // 
            // btnStar4
            // 
            btnStar4.BackColor = Color.Transparent;
            btnStar4.FlatStyle = FlatStyle.Flat;
            btnStar4.FlatAppearance.BorderSize = 0;
            btnStar4.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnStar4.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnStar4.Font = new Font("Segoe UI", 32F);
            btnStar4.ForeColor = Color.FromArgb(180, 180, 180);
            btnStar4.Location = new Point(210, 0);
            btnStar4.Size = new Size(70, 50);
            btnStar4.Text = "☆";
            btnStar4.UseVisualStyleBackColor = false;
            btnStar4.Cursor = Cursors.Hand;
            btnStar4.TabStop = false;
            // 
            // btnStar5
            // 
            btnStar5.BackColor = Color.Transparent;
            btnStar5.FlatStyle = FlatStyle.Flat;
            btnStar5.FlatAppearance.BorderSize = 0;
            btnStar5.FlatAppearance.MouseDownBackColor = Color.Transparent;
            btnStar5.FlatAppearance.MouseOverBackColor = Color.Transparent;
            btnStar5.Font = new Font("Segoe UI", 32F);
            btnStar5.ForeColor = Color.FromArgb(180, 180, 180);
            btnStar5.Location = new Point(280, 0);
            btnStar5.Size = new Size(70, 50);
            btnStar5.Text = "☆";
            btnStar5.UseVisualStyleBackColor = false;
            btnStar5.Cursor = Cursors.Hand;
            btnStar5.TabStop = false;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.ForeColor = Color.FromArgb(60, 60, 80);
            label4.Location = new Point(60, 410);
            label4.Text = "Leave a comment (optional):";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(60, 435);
            richTextBox1.Size = new Size(680, 180);
            richTextBox1.Font = new Font("Segoe UI", 11F);
            richTextBox1.BorderStyle = BorderStyle.FixedSingle;
            richTextBox1.BackColor = Color.White;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(72, 61, 139);
            button1.FlatStyle = FlatStyle.Flat;
            button1.FlatAppearance.BorderSize = 0;
            button1.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            button1.ForeColor = Color.White;
            button1.Location = new Point(290, 635);
            button1.Size = new Size(220, 50);
            button1.Text = "Submit Feedback";
            button1.UseVisualStyleBackColor = false;
            button1.Cursor = Cursors.Hand;
            button1.Click += button1_Click;
            // 
            // FEEDBACK
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(40, 40, 60);
            ClientSize = new Size(1260, 780);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            StartPosition = FormStartPosition.CenterScreen;
            Name = "FEEDBACK";
            Text = "Customer Feedback";
            Load += FEEDBACK_Load;
            FormClosed += FEEDBACK_FormClosed;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panelStars.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private Label label4;
        private Label label5;
        private Label lblTitle;
        private TextBox textBox1;
        private TextBox textBox2;
        private TextBox textBox3;
        private RichTextBox richTextBox1;
        private Button button1;
        private Panel panel1;
        private Panel panelStars;
        private Button btnStar1;
        private Button btnStar2;
        private Button btnStar3;
        private Button btnStar4;
        private Button btnStar5;
    }
}