namespace signin
{
    partial class DESCRIPTION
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(DESCRIPTION));
            mainPanel = new Panel();
            scrollPanel = new Panel();
            contentCard = new Panel();
            label2 = new Label();
            headerPanel = new Panel();
            quotePanel = new Panel();
            quoteLabel = new Label();
            decorativeLine = new Panel();
            subtitleLabel = new Label();
            label1 = new Label();
            mainPanel.SuspendLayout();
            scrollPanel.SuspendLayout();
            contentCard.SuspendLayout();
            headerPanel.SuspendLayout();
            quotePanel.SuspendLayout();
            SuspendLayout();
            // 
            // mainPanel
            // 
            mainPanel.Controls.Add(scrollPanel);
            mainPanel.Controls.Add(headerPanel);
            mainPanel.Dock = DockStyle.Fill;
            mainPanel.Location = new Point(0, 0);
            mainPanel.Name = "mainPanel";
            mainPanel.Size = new Size(1278, 743);
            mainPanel.TabIndex = 0;
            mainPanel.Paint += MainPanel_Paint;
            // 
            // scrollPanel
            // 
            scrollPanel.AutoScroll = true;
            scrollPanel.BackColor = Color.DimGray;
            scrollPanel.Controls.Add(contentCard);
            scrollPanel.Dock = DockStyle.Fill;
            scrollPanel.Location = new Point(0, 200);
            scrollPanel.Name = "scrollPanel";
            scrollPanel.Padding = new Padding(50, 20, 50, 40);
            scrollPanel.Size = new Size(1278, 543);
            scrollPanel.TabIndex = 0;
            scrollPanel.Resize += ScrollPanel_Resize;
            // 
            // contentCard
            // 
            contentCard.Anchor = AnchorStyles.Top;
            contentCard.AutoSize = true;
            contentCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            contentCard.BackColor = Color.Silver;
            contentCard.Controls.Add(label2);
            contentCard.Location = new Point(365, 0);
            contentCard.Name = "contentCard";
            contentCard.Padding = new Padding(50, 40, 50, 40);
            contentCard.Size = new Size(536, 455);
            contentCard.TabIndex = 1;
            contentCard.Paint += ContentCard_Paint;
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 13F);
            label2.ForeColor = Color.FromArgb(60, 60, 60);
            label2.Location = new Point(50, 40);
            label2.Name = "label2";
            label2.Size = new Size(483, 375);
            label2.TabIndex = 0;
            label2.Text = resources.GetString("label2.Text");
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // headerPanel
            // 
            headerPanel.BackColor = Color.DimGray;
            headerPanel.Controls.Add(quotePanel);
            headerPanel.Controls.Add(decorativeLine);
            headerPanel.Controls.Add(subtitleLabel);
            headerPanel.Controls.Add(label1);
            headerPanel.Dock = DockStyle.Top;
            headerPanel.Location = new Point(0, 0);
            headerPanel.Name = "headerPanel";
            headerPanel.Padding = new Padding(60, 30, 60, 20);
            headerPanel.Size = new Size(1278, 200);
            headerPanel.TabIndex = 1;
            // 
            // quotePanel
            // 
            quotePanel.Anchor = AnchorStyles.Top;
            quotePanel.BackColor = Color.DimGray;
            quotePanel.Controls.Add(quoteLabel);
            quotePanel.Location = new Point(244, 137);
            quotePanel.Name = "quotePanel";
            quotePanel.Padding = new Padding(30, 20, 30, 20);
            quotePanel.Size = new Size(850, 100);
            quotePanel.TabIndex = 0;
            quotePanel.Paint += QuotePanel_Paint;
            // 
            // quoteLabel
            // 
            quoteLabel.BackColor = Color.DimGray;
            quoteLabel.Dock = DockStyle.Fill;
            quoteLabel.Font = new Font("Segoe UI", 14F, FontStyle.Italic);
            quoteLabel.ForeColor = Color.FromArgb(72, 61, 139);
            quoteLabel.Location = new Point(30, 20);
            quoteLabel.Name = "quoteLabel";
            quoteLabel.Size = new Size(790, 60);
            quoteLabel.TabIndex = 0;
            quoteLabel.Text = "\" Experience luxury, comfort, and unforgettable memories \"";
            quoteLabel.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // decorativeLine
            // 
            decorativeLine.Anchor = AnchorStyles.Top;
            decorativeLine.BackColor = Color.FromArgb(255, 215, 0);
            decorativeLine.Location = new Point(539, 0);
            decorativeLine.Name = "decorativeLine";
            decorativeLine.Size = new Size(150, 4);
            decorativeLine.TabIndex = 0;
            // 
            // subtitleLabel
            // 
            subtitleLabel.Dock = DockStyle.Top;
            subtitleLabel.Font = new Font("Segoe UI", 16F, FontStyle.Italic);
            subtitleLabel.ForeColor = Color.White;
            subtitleLabel.Location = new Point(60, 110);
            subtitleLabel.Name = "subtitleLabel";
            subtitleLabel.Size = new Size(1158, 40);
            subtitleLabel.TabIndex = 1;
            subtitleLabel.Text = "Your Home Away From Home";
            subtitleLabel.TextAlign = ContentAlignment.TopCenter;
            // 
            // label1
            // 
            label1.Dock = DockStyle.Top;
            label1.Font = new Font("Segoe UI", 42F, FontStyle.Bold);
            label1.ForeColor = Color.White;
            label1.Location = new Point(60, 30);
            label1.Name = "label1";
            label1.Size = new Size(1158, 80);
            label1.TabIndex = 2;
            label1.Text = "TRAVELLERS INN";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DESCRIPTION
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1278, 743);
            Controls.Add(mainPanel);
            Name = "DESCRIPTION";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Travellers Inn - About Us";
            Load += DESCRIPTION_Load;
            Resize += DESCRIPTION_Resize;
            mainPanel.ResumeLayout(false);
            scrollPanel.ResumeLayout(false);
            scrollPanel.PerformLayout();
            contentCard.ResumeLayout(false);
            contentCard.PerformLayout();
            headerPanel.ResumeLayout(false);
            quotePanel.ResumeLayout(false);
            ResumeLayout(false);
        }

        // 🎨 Initial positioning on load
        private void DESCRIPTION_Load(object sender, EventArgs e)
        {
            RepositionElements();
        }

        // 🎨 Responsive repositioning on resize
        private void DESCRIPTION_Resize(object sender, EventArgs e)
        {
            RepositionElements();
        }

        private void ScrollPanel_Resize(object sender, EventArgs e)
        {
            RepositionElements();
        }

        // 📐 Centralize and resize elements responsively
        private void RepositionElements()
        {
            // Center decorative line
            decorativeLine.Location = new Point((headerPanel.Width - decorativeLine.Width) / 2, 140);

            // Calculate responsive widths (80% of available width, max 950px)
            int availableWidth = scrollPanel.ClientSize.Width - 100; // minus padding
            int cardWidth = Math.Min(950, (int)(availableWidth * 0.8));

            // Update content card
            contentCard.MaximumSize = new Size(cardWidth, 0);
            label2.MaximumSize = new Size(cardWidth - 100, 0); // minus card padding
            contentCard.Location = new Point((scrollPanel.ClientSize.Width - cardWidth) / 2, 30);

            // Update quote panel
            int quoteWidth = Math.Min(850, (int)(availableWidth * 0.7));
            quotePanel.Width = quoteWidth;

            // Position quote panel below content card with spacing
            int quoteTop = contentCard.Location.Y + contentCard.Height + 40;
            quotePanel.Location = new Point((scrollPanel.ClientSize.Width - quoteWidth) / 2, quoteTop);
        }

        // 🎨 Gradient Background
        private void MainPanel_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            var rect = panel.ClientRectangle;
            using (var brush = new System.Drawing.Drawing2D.LinearGradientBrush(
                rect,
                Color.FromArgb(245, 240, 255),
                Color.White,
                90F))
            {
                e.Graphics.FillRectangle(brush, rect);
            }
        }

        // 🎨 Rounded Card with Shadow
        private void ContentCard_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var shadowRect = new Rectangle(8, 8, panel.Width - 8, panel.Height - 8);
            using (var shadowBrush = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
            {
                e.Graphics.FillRectangle(shadowBrush, shadowRect);
            }

            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 25;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            panel.Region = new Region(path);

            using (var pen = new Pen(Color.FromArgb(230, 230, 230), 2))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        // 🎨 Rounded Quote Panel
        private void QuotePanel_Paint(object sender, PaintEventArgs e)
        {
            var panel = sender as Panel;
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            var path = new System.Drawing.Drawing2D.GraphicsPath();
            int radius = 20;
            var rect = new Rectangle(0, 0, panel.Width - 1, panel.Height - 1);

            path.AddArc(rect.X, rect.Y, radius, radius, 180, 90);
            path.AddArc(rect.Right - radius, rect.Y, radius, radius, 270, 90);
            path.AddArc(rect.Right - radius, rect.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(rect.X, rect.Bottom - radius, radius, radius, 90, 90);
            path.CloseAllFigures();

            panel.Region = new Region(path);

            using (var pen = new Pen(Color.FromArgb(72, 61, 139), 2))
            {
                e.Graphics.DrawPath(pen, path);
            }
        }

        #endregion

        private Panel mainPanel;
        private Panel headerPanel;
        private Panel scrollPanel;
        private Panel contentCard;
        private Panel quotePanel;
        private Panel decorativeLine;
        private Label label1;
        private Label subtitleLabel;
        private Label label2;
        private Label quoteLabel;
    }
}