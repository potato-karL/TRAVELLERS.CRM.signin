namespace signin
{
    partial class USERADD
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
            label6 = new Label();
            label7 = new Label();
            btn_adduser = new Button();
            txtbx_fullname_useradd = new TextBox();
            txtbx_email_useradd = new TextBox();
            txtbx_phone_useradd = new TextBox();
            txtbx_role_useradd = new TextBox();
            txtbx_user_useradd = new TextBox();
            txtbx_pass_useradd = new TextBox();
            panelCard = new Panel();
            SuspendLayout();
            // 
            // label1
            // 
            label1.BackColor = Color.DimGray;
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(420, 111);
            label1.TabIndex = 0;
            label1.Text = "➕ Add New User";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label2.ForeColor = Color.Black;
            label2.Location = new Point(30, 120);
            label2.Name = "label2";
            label2.Size = new Size(79, 20);
            label2.TabIndex = 1;
            label2.Text = "Full Name";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label3.ForeColor = Color.Black;
            label3.Location = new Point(30, 190);
            label3.Name = "label3";
            label3.Size = new Size(104, 20);
            label3.TabIndex = 3;
            label3.Text = "Email Address";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label4.ForeColor = Color.Black;
            label4.Location = new Point(30, 260);
            label4.Name = "label4";
            label4.Size = new Size(114, 20);
            label4.TabIndex = 5;
            label4.Text = "Phone Number";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label5.ForeColor = Color.Black;
            label5.Location = new Point(30, 330);
            label5.Name = "label5";
            label5.Size = new Size(39, 20);
            label5.TabIndex = 7;
            label5.Text = "Role";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label6.ForeColor = Color.Black;
            label6.Location = new Point(30, 400);
            label6.Name = "label6";
            label6.Size = new Size(78, 20);
            label6.TabIndex = 9;
            label6.Text = "Username";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold);
            label7.ForeColor = Color.Black;
            label7.Location = new Point(30, 470);
            label7.Name = "label7";
            label7.Size = new Size(73, 20);
            label7.TabIndex = 11;
            label7.Text = "Password";
            // 
            // btn_adduser
            // 
            btn_adduser.BackColor = Color.DimGray;
            btn_adduser.Cursor = Cursors.Hand;
            btn_adduser.FlatAppearance.BorderSize = 0;
            btn_adduser.FlatStyle = FlatStyle.Flat;
            btn_adduser.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_adduser.ForeColor = Color.White;
            btn_adduser.Location = new Point(20, 588);
            btn_adduser.Name = "btn_adduser";
            btn_adduser.Size = new Size(350, 40);
            btn_adduser.TabIndex = 13;
            btn_adduser.Text = "Add User";
            btn_adduser.UseVisualStyleBackColor = false;
            btn_adduser.Click += btn_adduser_Click;
            // 
            // txtbx_fullname_useradd
            // 
            txtbx_fullname_useradd.BorderStyle = BorderStyle.FixedSingle;
            txtbx_fullname_useradd.Font = new Font("Segoe UI", 11F);
            txtbx_fullname_useradd.Location = new Point(30, 145);
            txtbx_fullname_useradd.Name = "txtbx_fullname_useradd";
            txtbx_fullname_useradd.Size = new Size(350, 27);
            txtbx_fullname_useradd.TabIndex = 2;
            // 
            // txtbx_email_useradd
            // 
            txtbx_email_useradd.BorderStyle = BorderStyle.FixedSingle;
            txtbx_email_useradd.Font = new Font("Segoe UI", 11F);
            txtbx_email_useradd.Location = new Point(30, 215);
            txtbx_email_useradd.Name = "txtbx_email_useradd";
            txtbx_email_useradd.Size = new Size(350, 27);
            txtbx_email_useradd.TabIndex = 4;
            // 
            // txtbx_phone_useradd
            // 
            txtbx_phone_useradd.BorderStyle = BorderStyle.FixedSingle;
            txtbx_phone_useradd.Font = new Font("Segoe UI", 11F);
            txtbx_phone_useradd.Location = new Point(30, 285);
            txtbx_phone_useradd.Name = "txtbx_phone_useradd";
            txtbx_phone_useradd.Size = new Size(350, 27);
            txtbx_phone_useradd.TabIndex = 6;
            txtbx_phone_useradd.TextChanged += txtbx_phone_useradd_TextChanged;
            // 
            // txtbx_role_useradd
            // 
            txtbx_role_useradd.BorderStyle = BorderStyle.FixedSingle;
            txtbx_role_useradd.Font = new Font("Segoe UI", 11F);
            txtbx_role_useradd.Location = new Point(30, 355);
            txtbx_role_useradd.Name = "txtbx_role_useradd";
            txtbx_role_useradd.Size = new Size(350, 27);
            txtbx_role_useradd.TabIndex = 8;
            // 
            // txtbx_user_useradd
            // 
            txtbx_user_useradd.BorderStyle = BorderStyle.FixedSingle;
            txtbx_user_useradd.Font = new Font("Segoe UI", 11F);
            txtbx_user_useradd.Location = new Point(30, 425);
            txtbx_user_useradd.Name = "txtbx_user_useradd";
            txtbx_user_useradd.Size = new Size(350, 27);
            txtbx_user_useradd.TabIndex = 10;
            txtbx_user_useradd.TextChanged += txtbx_user_useradd_TextChanged;
            // 
            // txtbx_pass_useradd
            // 
            txtbx_pass_useradd.BorderStyle = BorderStyle.FixedSingle;
            txtbx_pass_useradd.Font = new Font("Segoe UI", 11F);
            txtbx_pass_useradd.Location = new Point(30, 495);
            txtbx_pass_useradd.Name = "txtbx_pass_useradd";
            txtbx_pass_useradd.Size = new Size(350, 27);
            txtbx_pass_useradd.TabIndex = 12;
            txtbx_pass_useradd.UseSystemPasswordChar = true;
            // 
            // panelCard
            // 
            panelCard.BackColor = Color.WhiteSmoke;
            panelCard.BorderStyle = BorderStyle.FixedSingle;
            panelCard.Location = new Point(20, 114);
            panelCard.Name = "panelCard";
            panelCard.Padding = new Padding(20);
            panelCard.Size = new Size(380, 456);
            panelCard.TabIndex = 14;
            panelCard.Paint += panelCard_Paint;
            // 
            // USERADD
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(420, 640);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(txtbx_fullname_useradd);
            Controls.Add(label3);
            Controls.Add(txtbx_email_useradd);
            Controls.Add(label4);
            Controls.Add(txtbx_phone_useradd);
            Controls.Add(label5);
            Controls.Add(txtbx_role_useradd);
            Controls.Add(label6);
            Controls.Add(txtbx_user_useradd);
            Controls.Add(label7);
            Controls.Add(txtbx_pass_useradd);
            Controls.Add(btn_adduser);
            Controls.Add(panelCard);
            Name = "USERADD";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Add User";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1, label2, label3, label4, label5, label6, label7;
        private Button btn_adduser;
        private TextBox txtbx_fullname_useradd, txtbx_email_useradd, txtbx_phone_useradd, txtbx_role_useradd, txtbx_user_useradd, txtbx_pass_useradd;
        private Panel panelCard;
    }
}
