using System.Drawing;
using System.Windows.Forms;

namespace signin
{
    partial class CHECKED_INN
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
            titleLabel = new Label();
            textBox2 = new TextBox();
            panelBookings = new Panel();
            cardContainer = new Panel();
            bottomPanel = new Panel();
            refreshButton = new Button();
            totalGuestsLabel = new Label();
            panelBookings.SuspendLayout();
            bottomPanel.SuspendLayout();
            SuspendLayout();
            // 
            // titleLabel
            // 
            titleLabel.Font = new Font("Segoe UI Black", 20F, FontStyle.Bold);
            titleLabel.ForeColor = Color.FromArgb(44, 62, 80);
            titleLabel.Location = new Point(36, 78);
            titleLabel.Name = "titleLabel";
            titleLabel.Size = new Size(600, 40);
            titleLabel.TabIndex = 0;
            titleLabel.Text = "🏨 CHECKED-IN / IN-HOUSE GUESTS";
            titleLabel.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // textBox2
            // 
            textBox2.BackColor = Color.White;
            textBox2.BorderStyle = BorderStyle.FixedSingle;
            textBox2.Font = new Font("Segoe UI", 11F);
            textBox2.ForeColor = Color.Gray;
            textBox2.Location = new Point(36, 133);
            textBox2.Margin = new Padding(0, 0, 0, 15);
            textBox2.Name = "textBox2";
            textBox2.PlaceholderText = "🔍 Search Guest...";
            textBox2.Size = new Size(300, 27);
            textBox2.TabIndex = 1;
            // 
            // panelBookings
            // 
            panelBookings.BackColor = Color.FromArgb(245, 248, 255);
            panelBookings.Controls.Add(cardContainer);
            panelBookings.Controls.Add(bottomPanel);
            panelBookings.Location = new Point(36, 178);
            panelBookings.Name = "panelBookings";
            panelBookings.Padding = new Padding(10);
            panelBookings.Size = new Size(1196, 550);
            panelBookings.TabIndex = 2;
            panelBookings.Paint += panelBookings_Paint;
            // 
            // cardContainer
            // 
            cardContainer.AutoScroll = true;
            cardContainer.BackColor = Color.White;
            cardContainer.BorderStyle = BorderStyle.FixedSingle;
            cardContainer.Dock = DockStyle.Fill;
            cardContainer.Location = new Point(10, 10);
            cardContainer.Name = "cardContainer";
            cardContainer.Padding = new Padding(15);
            cardContainer.Size = new Size(1176, 480);
            cardContainer.TabIndex = 0;
            cardContainer.Paint += cardContainer_Paint;
            // 
            // bottomPanel
            // 
            bottomPanel.BackColor = Color.FromArgb(240, 243, 255);
            bottomPanel.BorderStyle = BorderStyle.FixedSingle;
            bottomPanel.Controls.Add(refreshButton);
            bottomPanel.Controls.Add(totalGuestsLabel);
            bottomPanel.Dock = DockStyle.Bottom;
            bottomPanel.Location = new Point(10, 490);
            bottomPanel.Name = "bottomPanel";
            bottomPanel.Size = new Size(1176, 50);
            bottomPanel.TabIndex = 1;
            // 
            // refreshButton
            // 
            refreshButton.BackColor = Color.FromArgb(0, 192, 0);
            refreshButton.Cursor = Cursors.Hand;
            refreshButton.FlatAppearance.BorderSize = 0;
            refreshButton.FlatStyle = FlatStyle.Flat;
            refreshButton.Font = new Font("Segoe UI Semibold", 10F);
            refreshButton.ForeColor = Color.White;
            refreshButton.Location = new Point(20, 8);
            refreshButton.Name = "refreshButton";
            refreshButton.Size = new Size(130, 35);
            refreshButton.TabIndex = 0;
            refreshButton.Text = "🔄 Refresh List";
            refreshButton.UseVisualStyleBackColor = false;
            // 
            // totalGuestsLabel
            // 
            totalGuestsLabel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            totalGuestsLabel.Font = new Font("Segoe UI Semibold", 10.5F, FontStyle.Bold);
            totalGuestsLabel.ForeColor = Color.FromArgb(50, 50, 50);
            totalGuestsLabel.Location = new Point(1000, 10);
            totalGuestsLabel.Name = "totalGuestsLabel";
            totalGuestsLabel.Size = new Size(160, 30);
            totalGuestsLabel.TabIndex = 1;
            totalGuestsLabel.Text = "Total Guests: 0";
            totalGuestsLabel.TextAlign = ContentAlignment.MiddleRight;
            // 
            // CHECKED_INN
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(230, 236, 250);
            ClientSize = new Size(1266, 754);
            Controls.Add(panelBookings);
            Controls.Add(textBox2);
            Controls.Add(titleLabel);
            Name = "CHECKED_INN";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Checked In Guests";
            Load += CHECKED_INN_Load_1;
            panelBookings.ResumeLayout(false);
            bottomPanel.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label titleLabel;
        private TextBox textBox2;
        private Panel panelBookings;
        private Panel cardContainer;
        private Panel bottomPanel;
        private Button refreshButton;
        private Label totalGuestsLabel;
    }
}
