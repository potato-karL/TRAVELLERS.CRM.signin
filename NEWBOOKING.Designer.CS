namespace signin
{
    partial class NEWBOOKING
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
            panel1 = new Panel();
            label1 = new Label();
            panel2 = new Panel();
            label10 = new Label();
            txtbx_totalprice_booking = new TextBox();
            label6 = new Label();
            cmbx_roomrate_booking = new ComboBox();
            dateTimePicker1 = new DateTimePicker();
            button1 = new Button();
            comboBox1 = new ComboBox();
            textBox6 = new TextBox();
            textBox4 = new TextBox();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            textBox1 = new TextBox();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(44, 62, 80);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(301, 46);
            panel1.Name = "panel1";
            panel1.Size = new Size(551, 71);
            panel1.TabIndex = 0;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 24F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(158, 15);
            label1.Name = "label1";
            label1.Size = new Size(252, 45);
            label1.TabIndex = 0;
            label1.Text = "NEW BOOKING";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(44, 62, 80);
            panel2.Controls.Add(label10);
            panel2.Controls.Add(txtbx_totalprice_booking);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(cmbx_roomrate_booking);
            panel2.Controls.Add(dateTimePicker1);
            panel2.Controls.Add(button1);
            panel2.Controls.Add(comboBox1);
            panel2.Controls.Add(textBox6);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(textBox3);
            panel2.Controls.Add(textBox2);
            panel2.Controls.Add(textBox1);
            panel2.Controls.Add(label9);
            panel2.Controls.Add(label8);
            panel2.Controls.Add(label7);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Controls.Add(label2);
            panel2.Location = new Point(301, 123);
            panel2.Name = "panel2";
            panel2.Size = new Size(551, 530);
            panel2.TabIndex = 1;
            panel2.Paint += panel2_Paint;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = SystemColors.ButtonHighlight;
            label10.Location = new Point(276, 189);
            label10.Name = "label10";
            label10.Size = new Size(111, 34);
            label10.TabIndex = 27;
            label10.Text = "Total Price";
            label10.UseCompatibleTextRendering = true;
            label10.Click += label10_Click;
            // 
            // txtbx_totalprice_booking
            // 
            txtbx_totalprice_booking.BackColor = Color.White;
            txtbx_totalprice_booking.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtbx_totalprice_booking.ForeColor = Color.DarkBlue;
            txtbx_totalprice_booking.Location = new Point(273, 226);
            txtbx_totalprice_booking.Name = "txtbx_totalprice_booking";
            txtbx_totalprice_booking.Size = new Size(232, 33);
            txtbx_totalprice_booking.TabIndex = 26;
            txtbx_totalprice_booking.TextChanged += textBox5_TextChanged_1;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ButtonHighlight;
            label6.Location = new Point(273, 36);
            label6.Name = "label6";
            label6.Size = new Size(105, 30);
            label6.TabIndex = 25;
            label6.Text = "Hour rate";
            // 
            // cmbx_roomrate_booking
            // 
            cmbx_roomrate_booking.BackColor = Color.White;
            cmbx_roomrate_booking.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cmbx_roomrate_booking.ForeColor = Color.DarkBlue;
            cmbx_roomrate_booking.FormattingEnabled = true;
            cmbx_roomrate_booking.Location = new Point(273, 69);
            cmbx_roomrate_booking.Name = "cmbx_roomrate_booking";
            cmbx_roomrate_booking.Size = new Size(250, 40);
            cmbx_roomrate_booking.TabIndex = 24;
            cmbx_roomrate_booking.SelectedIndexChanged += cmbx_roomrate_booking_SelectedIndexChanged;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.CalendarForeColor = Color.DarkBlue;
            dateTimePicker1.CalendarMonthBackground = Color.White;
            dateTimePicker1.Location = new Point(291, 323);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 16;
            // 
            // button1
            // 
            button1.BackColor = Color.MediumSeaGreen;
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(21, 464);
            button1.Name = "button1";
            button1.Size = new Size(189, 43);
            button1.TabIndex = 15;
            button1.Text = "CONFIRM";
            button1.UseVisualStyleBackColor = false;
            // 
            // comboBox1
            // 
            comboBox1.BackColor = Color.White;
            comboBox1.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBox1.ForeColor = Color.DarkBlue;
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(21, 149);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(226, 38);
            comboBox1.TabIndex = 14;
            // 
            // textBox6
            // 
            textBox6.BackColor = Color.White;
            textBox6.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox6.ForeColor = Color.DarkBlue;
            textBox6.Location = new Point(291, 404);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(232, 33);
            textBox6.TabIndex = 13;
            // 
            // textBox4
            // 
            textBox4.BackColor = Color.White;
            textBox4.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox4.ForeColor = Color.DarkBlue;
            textBox4.Location = new Point(21, 404);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(232, 33);
            textBox4.TabIndex = 11;
            // 
            // textBox3
            // 
            textBox3.BackColor = Color.White;
            textBox3.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox3.ForeColor = Color.DarkBlue;
            textBox3.Location = new Point(21, 318);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(232, 33);
            textBox3.TabIndex = 10;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox2.ForeColor = Color.DarkBlue;
            textBox2.Location = new Point(21, 226);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(232, 33);
            textBox2.TabIndex = 9;
            // 
            // textBox1
            // 
            textBox1.BackColor = Color.White;
            textBox1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            textBox1.ForeColor = Color.DarkBlue;
            textBox1.Location = new Point(21, 69);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(232, 33);
            textBox1.TabIndex = 8;
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.ForeColor = SystemColors.ButtonHighlight;
            label9.Location = new Point(291, 371);
            label9.Name = "label9";
            label9.Size = new Size(147, 30);
            label9.TabIndex = 17;
            label9.Text = "Check In Time";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = SystemColors.ButtonHighlight;
            label8.Location = new Point(291, 290);
            label8.Name = "label8";
            label8.Size = new Size(145, 30);
            label8.TabIndex = 18;
            label8.Text = "Check In Date";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = SystemColors.ButtonHighlight;
            label7.Location = new Point(21, 371);
            label7.Name = "label7";
            label7.Size = new Size(173, 30);
            label7.TabIndex = 19;
            label7.Text = "Contact Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ButtonHighlight;
            label5.Location = new Point(21, 285);
            label5.Name = "label5";
            label5.Size = new Size(131, 30);
            label5.TabIndex = 20;
            label5.Text = "Guest Name";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonHighlight;
            label4.Location = new Point(21, 193);
            label4.Name = "label4";
            label4.Size = new Size(71, 30);
            label4.TabIndex = 21;
            label4.Text = "Status";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ButtonHighlight;
            label3.Location = new Point(21, 116);
            label3.Name = "label3";
            label3.Size = new Size(155, 30);
            label3.TabIndex = 22;
            label3.Text = "Room Number";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ButtonHighlight;
            label2.Location = new Point(21, 36);
            label2.Name = "label2";
            label2.Size = new Size(178, 30);
            label2.TabIndex = 23;
            label2.Text = "Booking Number";
            // 
            // NEWBOOKING
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(20, 20, 40);
            ClientSize = new Size(1427, 766);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "NEWBOOKING";
            Text = "NEW BOOKING";
            Load += NEWBOOKING_Load_2;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Panel panel2;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private ComboBox comboBox1;
        private TextBox textBox6;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private TextBox textBox1;
        private Button button1;
        private DateTimePicker dateTimePicker1;
        private ComboBox cmbx_roomrate_booking;
        private Label label6;
        private Label label10;
        private TextBox txtbx_totalprice_booking;
    }
}
