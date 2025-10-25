namespace signin
{
    partial class Form1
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
            txtbx_email_login = new TextBox();
            txtbx_pass_login = new TextBox();
            btn_signin = new Button();
            checkBox1 = new CheckBox();
            linkCreateAccount = new LinkLabel();
            panelContainer = new Panel();
            panelContainer.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom;
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.White;
            label1.Location = new Point(144, 22);
            label1.Name = "label1";
            label1.Size = new Size(104, 37);
            label1.TabIndex = 0;
            label1.Text = "LOGIN";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.ForeColor = Color.WhiteSmoke;
            label2.Location = new Point(50, 80);
            label2.Name = "label2";
            label2.Size = new Size(36, 15);
            label2.TabIndex = 1;
            label2.Text = "Email";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.ForeColor = Color.WhiteSmoke;
            label3.Location = new Point(50, 160);
            label3.Name = "label3";
            label3.Size = new Size(57, 15);
            label3.TabIndex = 2;
            label3.Text = "Password";
            // 
            // txtbx_email_login
            // 
            txtbx_email_login.BackColor = Color.White;
            txtbx_email_login.BorderStyle = BorderStyle.FixedSingle;
            txtbx_email_login.Font = new Font("Segoe UI", 12F);
            txtbx_email_login.ForeColor = Color.Black;
            txtbx_email_login.Location = new Point(50, 100);
            txtbx_email_login.Name = "txtbx_email_login";
            txtbx_email_login.Size = new Size(300, 29);
            txtbx_email_login.TabIndex = 3;
            txtbx_email_login.TextChanged += textBox1_TextChanged;
            // 
            // txtbx_pass_login
            // 
            txtbx_pass_login.BackColor = Color.White;
            txtbx_pass_login.BorderStyle = BorderStyle.FixedSingle;
            txtbx_pass_login.Font = new Font("Segoe UI", 12F);
            txtbx_pass_login.ForeColor = Color.Black;
            txtbx_pass_login.Location = new Point(50, 180);
            txtbx_pass_login.Name = "txtbx_pass_login";
            txtbx_pass_login.Size = new Size(300, 29);
            txtbx_pass_login.TabIndex = 4;
            txtbx_pass_login.UseSystemPasswordChar = true;
            txtbx_pass_login.TextChanged += textBox2_TextChanged;
            // 
            // btn_signin
            // 
            btn_signin.BackColor = Color.FromArgb(0, 120, 215);
            btn_signin.FlatAppearance.BorderSize = 0;
            btn_signin.FlatStyle = FlatStyle.Flat;
            btn_signin.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btn_signin.ForeColor = Color.White;
            btn_signin.Location = new Point(50, 260);
            btn_signin.Name = "btn_signin";
            btn_signin.Size = new Size(300, 40);
            btn_signin.TabIndex = 5;
            btn_signin.Text = "Sign In";
            btn_signin.UseVisualStyleBackColor = false;
            btn_signin.Click += button1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.BackColor = Color.Transparent;
            checkBox1.ForeColor = Color.LightGray;
            checkBox1.Location = new Point(50, 220);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(108, 19);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "Show Password";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // linkCreateAccount
            // 
            linkCreateAccount.AutoSize = true;
            linkCreateAccount.BackColor = Color.Transparent;
            linkCreateAccount.LinkColor = Color.LightBlue;
            linkCreateAccount.Location = new Point(90, 320);
            linkCreateAccount.Name = "linkCreateAccount";
            linkCreateAccount.Size = new Size(215, 15);
            linkCreateAccount.TabIndex = 7;
            linkCreateAccount.TabStop = true;
            linkCreateAccount.Text = "Don’t have an account? Create as Guest";
            linkCreateAccount.LinkClicked += linkCreateAccount_LinkClicked;
            // 
            // panelContainer
            // 
            panelContainer.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            panelContainer.BackColor = Color.FromArgb(100, 20, 20, 20);
            panelContainer.BorderStyle = BorderStyle.FixedSingle;
            panelContainer.Controls.Add(label1);
            panelContainer.Controls.Add(label2);
            panelContainer.Controls.Add(label3);
            panelContainer.Controls.Add(txtbx_email_login);
            panelContainer.Controls.Add(txtbx_pass_login);
            panelContainer.Controls.Add(btn_signin);
            panelContainer.Controls.Add(checkBox1);
            panelContainer.Controls.Add(linkCreateAccount);
            panelContainer.Location = new Point(611, 435);
            panelContainer.Name = "panelContainer";
            panelContainer.Size = new Size(400, 372);
            panelContainer.TabIndex = 0;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            BackgroundImage = Properties.Resources.Travellers_png1;
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(1667, 888);
            Controls.Add(panelContainer);
            ForeColor = SystemColors.ControlLightLight;
            Name = "Form1";
            Text = "Login Form";
            Load += Form1_Load;
            Resize += Form1_Resize;
            panelContainer.ResumeLayout(false);
            panelContainer.PerformLayout();
            ResumeLayout(false);
        }

        private void Form1_Resize(object sender, EventArgs e)
        {
            // Optional: Keep panel centered on resize
            panelContainer.Location = new Point(
                (this.ClientSize.Width - panelContainer.Width) / 2,
                (this.ClientSize.Height - panelContainer.Height) / 2
            );
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox txtbx_email_login;
        private TextBox txtbx_pass_login;
        private Button btn_signin;
        private CheckBox checkBox1;
        private LinkLabel linkCreateAccount;
        private Panel panelContainer;
    }
}
