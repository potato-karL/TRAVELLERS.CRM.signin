namespace signin
{
    partial class RoomMaintenance
    {
        private System.ComponentModel.IContainer components = null;
        private ComboBox cmbRooms;
        private Button btnSetMaintenance;
        private Button btnClearMaintenance;
        private Label lblTitle;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            cmbRooms = new ComboBox();
            btnSetMaintenance = new Button();
            btnClearMaintenance = new Button();
            lblTitle = new Label();
            SuspendLayout();
            // 
            // cmbRooms
            // 
            cmbRooms.BackColor = Color.White;
            cmbRooms.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRooms.FlatStyle = FlatStyle.System;
            cmbRooms.Font = new Font("Segoe UI", 11F);
            cmbRooms.ForeColor = Color.Black;
            cmbRooms.Location = new Point(60, 80);
            cmbRooms.Name = "cmbRooms";
            cmbRooms.Size = new Size(240, 28);
            cmbRooms.TabIndex = 1;
            // 
            // btnSetMaintenance
            // 
            btnSetMaintenance.BackColor = Color.FromArgb(255, 204, 128);
            btnSetMaintenance.Cursor = Cursors.Hand;
            btnSetMaintenance.FlatAppearance.BorderColor = Color.FromArgb(255, 170, 60);
            btnSetMaintenance.FlatStyle = FlatStyle.Flat;
            btnSetMaintenance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnSetMaintenance.ForeColor = Color.FromArgb(60, 40, 20);
            btnSetMaintenance.Location = new Point(60, 130);
            btnSetMaintenance.Name = "btnSetMaintenance";
            btnSetMaintenance.Size = new Size(240, 40);
            btnSetMaintenance.TabIndex = 2;
            btnSetMaintenance.Text = "Set Under Maintenance"; // 👈 Added text
            btnSetMaintenance.UseVisualStyleBackColor = false;
            // 
            // btnClearMaintenance
            // 
            btnClearMaintenance.BackColor = Color.FromArgb(144, 238, 144);
            btnClearMaintenance.Cursor = Cursors.Hand;
            btnClearMaintenance.FlatAppearance.BorderColor = Color.FromArgb(60, 160, 60);
            btnClearMaintenance.FlatStyle = FlatStyle.Flat;
            btnClearMaintenance.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnClearMaintenance.ForeColor = Color.FromArgb(25, 65, 25);
            btnClearMaintenance.Location = new Point(60, 185);
            btnClearMaintenance.Name = "btnClearMaintenance";
            btnClearMaintenance.Size = new Size(240, 40);
            btnClearMaintenance.TabIndex = 3;
            btnClearMaintenance.Text = "Mark as Available"; // 👈 Added text
            btnClearMaintenance.UseVisualStyleBackColor = false;
            // 
            // lblTitle
            // 
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(40, 55, 75);
            lblTitle.Location = new Point(0, 25);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(360, 30);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Room Maintenance";
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // RoomMaintenance
            // 
            BackColor = Color.FromArgb(240, 244, 249);
            ClientSize = new Size(360, 260);
            Controls.Add(lblTitle);
            Controls.Add(cmbRooms);
            Controls.Add(btnSetMaintenance);
            Controls.Add(btnClearMaintenance);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "RoomMaintenance";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Room Maintenance";
            ResumeLayout(false);
        }

    }
}
