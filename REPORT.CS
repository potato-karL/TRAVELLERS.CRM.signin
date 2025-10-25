using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace signin
{
    public partial class REPORT : Form
    {
        // 🔹 Database connection string
        private string connectionString =
     @"Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;TrustServerCertificate=True";

        // 🔹 Track current filter period for charts
        private string currentPeriod = "weekly";  // ✅ Changed from "all" to "weekly"

        public REPORT()
        {
            InitializeComponent();
            CustomizeDataGridView();
            this.Size = new Size(1600, 1400);
            this.AutoScroll = false;
            panelMain.AutoScroll = true;

            // Wire up chart Paint events
            panelRevenueChart.Paint += panelRevenueChart_Paint;
            panelBookingsChart.Paint += panelBookingsChart_Paint;
            panelPaymentChart.Paint += panelPaymentChart_Paint;
        }

        private void REPORT_Load(object sender, EventArgs e)
        {
            // ✅ Load weekly data by default (matching the UI default)
            LoadData("SELECT GuestName, PaymentMode, PaymentDate, TotalPrice, ReferenceNo " +
                     "FROM dbo.Payments WHERE PaymentDate >= DATEADD(DAY, -7, GETDATE()) ORDER BY PaymentDate DESC");
            UpdateAnalytics("weekly");  // ✅ Changed from "all" to "weekly"
            UpdateDateTime();
            HighlightActiveButton(btnWeekly);  // ✅ Highlight weekly button on load
        }

        private void UpdateDateTime()
        {
            labelDateTime.Text = DateTime.Now.ToString("MMMM dd, yyyy  hh:mm tt");
        }

        private void CustomizeDataGridView()
        {
            dataGridReport.EnableHeadersVisualStyles = false;
            dataGridReport.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(52, 73, 94);
            dataGridReport.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dataGridReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10, FontStyle.Bold);
            dataGridReport.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dataGridReport.ColumnHeadersDefaultCellStyle.Padding = new Padding(5);

            dataGridReport.DefaultCellStyle.Font = new Font("Segoe UI", 9);
            dataGridReport.DefaultCellStyle.SelectionBackColor = Color.FromArgb(52, 152, 219);
            dataGridReport.DefaultCellStyle.SelectionForeColor = Color.White;
            dataGridReport.RowTemplate.Height = 35;
            dataGridReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(245, 245, 245);
        }

        private void LoadAllData()
        {
            LoadData("SELECT GuestName, PaymentMode, PaymentDate, TotalPrice, ReferenceNo FROM dbo.Payments ORDER BY PaymentDate DESC");
        }

        private void LoadData(string query)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dataGridReport.DataSource = dt;
                    FormatDataGridColumns();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void FormatDataGridColumns()
        {
            if (dataGridReport.Columns.Count > 0)
            {
                if (dataGridReport.Columns.Contains("GuestName"))
                    dataGridReport.Columns["GuestName"].HeaderText = "Guest Name";

                if (dataGridReport.Columns.Contains("PaymentMode"))
                    dataGridReport.Columns["PaymentMode"].HeaderText = "Payment Method";

                if (dataGridReport.Columns.Contains("PaymentDate"))
                {
                    dataGridReport.Columns["PaymentDate"].HeaderText = "Payment Date";
                    dataGridReport.Columns["PaymentDate"].DefaultCellStyle.Format = "MMM dd, yyyy";
                }

                if (dataGridReport.Columns.Contains("TotalPrice"))
                {
                    dataGridReport.Columns["TotalPrice"].HeaderText = "Total Amount";
                    dataGridReport.Columns["TotalPrice"].DefaultCellStyle.Format = "₱#,##0.00";
                    dataGridReport.Columns["TotalPrice"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                }

                if (dataGridReport.Columns.Contains("ReferenceNo"))
                    dataGridReport.Columns["ReferenceNo"].HeaderText = "Reference #";
            }
        }

        private void btnWeekly_Click(object sender, EventArgs e)
        {
            LoadData("SELECT GuestName, PaymentMode, PaymentDate, TotalPrice, ReferenceNo " +
                     "FROM dbo.Payments WHERE PaymentDate >= DATEADD(DAY, -7, GETDATE()) ORDER BY PaymentDate DESC");
            UpdateAnalytics("weekly");
            HighlightActiveButton(btnWeekly);
        }

        private void btnCustom_Click(object sender, EventArgs e)
        {
            DateTime start = dtpStart.Value.Date;
            DateTime end = dtpEnd.Value.Date;

            if (start > end)
            {
                MessageBox.Show("Start date cannot be later than end date!", "Invalid Date Range",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = $"SELECT GuestName, PaymentMode, PaymentDate, TotalPrice, ReferenceNo " +
                           $"FROM dbo.Payments WHERE PaymentDate BETWEEN '{start:yyyy-MM-dd}' AND '{end:yyyy-MM-dd}' ORDER BY PaymentDate DESC";

            LoadData(query);
            UpdateAnalytics("custom");
            HighlightActiveButton(btnCustom);
        }

        private void HighlightActiveButton(Button activeButton)
        {
            btnWeekly.BackColor = Color.FromArgb(39, 174, 96);
            btnCustom.BackColor = Color.FromArgb(230, 126, 34);

            if (activeButton == btnWeekly)
                activeButton.BackColor = Color.FromArgb(29, 154, 76);
            else if (activeButton == btnCustom)
                activeButton.BackColor = Color.FromArgb(210, 106, 14);
        }

        private void UpdateAnalytics(string period)
        {
            currentPeriod = period;

            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string dateFilter = GetDateFilterForPayments(period);

                    // Total Revenue
                    string revenueQuery = $"SELECT ISNULL(SUM(TotalPrice), 0) FROM dbo.Payments WHERE {dateFilter}";
                    SqlCommand cmdRevenue = new SqlCommand(revenueQuery, con);
                    decimal totalRevenue = (decimal)cmdRevenue.ExecuteScalar();
                    lblRevenueAmount.Text = $"₱{totalRevenue:N2}";

                    // Total Bookings
                    string bookingsQuery = $"SELECT COUNT(*) FROM dbo.Payments WHERE {dateFilter}";
                    SqlCommand cmdBookings = new SqlCommand(bookingsQuery, con);
                    int totalBookings = (int)cmdBookings.ExecuteScalar();
                    lblBookingsCount.Text = totalBookings.ToString();

                    // Occupancy Rate Calculation
                    DbConnection db = new DbConnection();
                    decimal occupancyRate = db.GetOccupancyRate();
                    lblOccupancyPercent.Text = $"{occupancyRate:F1}%";

                    // Refresh charts
                    panelRevenueChart.Invalidate();
                    panelBookingsChart.Invalidate();
                    panelPaymentChart.Invalidate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating analytics: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private string GetDateFilterForPayments(string period)
        {
            switch (period.ToLower())
            {
                case "weekly":
                    return "PaymentDate >= DATEADD(DAY, -7, GETDATE())";
                case "custom":
                    return $"PaymentDate BETWEEN '{dtpStart.Value:yyyy-MM-dd}' AND '{dtpEnd.Value:yyyy-MM-dd}'";
                default:
                    return "1=1";
            }
        }

        private int GetDaysInPeriod(string period)
        {
            switch (period.ToLower())
            {
                case "weekly":
                    return 7;
                case "custom":
                    return (dtpEnd.Value - dtpStart.Value).Days + 1;
                default:
                    return 30;
            }
        }

        private void buttonExportExcel_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Export to Excel functionality will be implemented.\n\nSuggested libraries:\n- EPPlus\n- ClosedXML\n- Microsoft.Office.Interop.Excel",
                "Export to Excel", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonExportPDF_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Export to PDF functionality will be implemented.\n\nSuggested libraries:\n- iTextSharp\n- PdfSharp\n- Syncfusion PDF",
                "Export to PDF", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonPrintReport_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Print report functionality will be implemented.\n\nUse PrintDocument and PrintPreviewDialog classes.",
                "Print Report", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void buttonRefresh_Click(object sender, EventArgs e)
        {
            // ✅ Changed to refresh with weekly data (matching default)
            LoadData("SELECT GuestName, PaymentMode, PaymentDate, TotalPrice, ReferenceNo " +
                     "FROM dbo.Payments WHERE PaymentDate >= DATEADD(DAY, -7, GETDATE()) ORDER BY PaymentDate DESC");
            UpdateAnalytics("weekly");
            UpdateDateTime();

            // Reset button colors
            btnWeekly.BackColor = Color.FromArgb(29, 154, 76);  // Active state
            btnCustom.BackColor = Color.FromArgb(230, 126, 34);

            MessageBox.Show("Data refreshed successfully!", "Refresh",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void dataGridReport_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
        private void labelTitle_Click(object sender, EventArgs e) { }
        private void panelAnalytics_Paint(object sender, PaintEventArgs e) { }
        private void panelFilters_Paint(object sender, PaintEventArgs e) { }

        // ==================== CHART RENDERING METHODS ====================

        private void panelRevenueChart_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Panel panel = (Panel)sender;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                DataTable revenueData = GetRevenueChartData();
                if (revenueData.Rows.Count == 0) return;

                int margin = 40;
                int chartWidth = panel.Width - (2 * margin);
                int chartHeight = panel.Height - (2 * margin);
                Rectangle chartArea = new Rectangle(margin, margin, chartWidth, chartHeight);

                g.FillRectangle(new SolidBrush(Color.White), panel.ClientRectangle);

                // Find max value
                decimal maxValue = 0;
                foreach (DataRow row in revenueData.Rows)
                {
                    decimal value = Convert.ToDecimal(row["Revenue"]);
                    if (value > maxValue) maxValue = value;
                }
                if (maxValue == 0) maxValue = 1;

                // Draw Y-axis labels and grid
                Font labelFont = new Font("Segoe UI", 8);
                Brush labelBrush = Brushes.Gray;
                int ySteps = 5;
                for (int i = 0; i <= ySteps; i++)
                {
                    decimal value = maxValue * i / ySteps;
                    int y = chartArea.Bottom - (chartHeight * i / ySteps);
                    g.DrawString($"₱{value / 1000:F0}K", labelFont, labelBrush, 5, y - 8);
                    g.DrawLine(Pens.LightGray, chartArea.Left, y, chartArea.Right, y);
                }

                // Draw line chart
                int pointCount = revenueData.Rows.Count;
                if (pointCount > 1)
                {
                    PointF[] points = new PointF[pointCount];
                    float xStep = (float)chartWidth / (pointCount - 1);

                    for (int i = 0; i < pointCount; i++)
                    {
                        decimal revenue = Convert.ToDecimal(revenueData.Rows[i]["Revenue"]);
                        float x = chartArea.Left + (i * xStep);
                        float y = chartArea.Bottom - (float)(revenue / maxValue * chartHeight);
                        points[i] = new PointF(x, y);
                    }

                    // Draw line
                    Pen linePen = new Pen(Color.FromArgb(46, 204, 113), 3);
                    g.DrawLines(linePen, points);

                    // Fill area under line
                    PointF[] areaPoints = new PointF[pointCount + 2];
                    Array.Copy(points, areaPoints, pointCount);
                    areaPoints[pointCount] = new PointF(chartArea.Right, chartArea.Bottom);
                    areaPoints[pointCount + 1] = new PointF(chartArea.Left, chartArea.Bottom);

                    using (LinearGradientBrush gradBrush = new LinearGradientBrush(
                        chartArea,
                        Color.FromArgb(100, 46, 204, 113),
                        Color.FromArgb(20, 46, 204, 113),
                        90f))
                    {
                        g.FillPolygon(gradBrush, areaPoints);
                    }

                    // Draw points
                    foreach (PointF point in points)
                    {
                        g.FillEllipse(Brushes.White, point.X - 5, point.Y - 5, 10, 10);
                        g.DrawEllipse(new Pen(Color.FromArgb(46, 204, 113), 2), point.X - 5, point.Y - 5, 10, 10);
                    }

                    // Draw X-axis labels (dates)
                    int labelInterval = Math.Max(1, pointCount / 7); // Show max 7 labels
                    for (int i = 0; i < pointCount; i += labelInterval)
                    {
                        DateTime date = Convert.ToDateTime(revenueData.Rows[i]["PaymentDate"]);
                        float x = chartArea.Left + (i * xStep);
                        string dateLabel = date.ToString("MMM dd");
                        SizeF textSize = g.MeasureString(dateLabel, labelFont);
                        g.DrawString(dateLabel, labelFont, labelBrush, x - (textSize.Width / 2), chartArea.Bottom + 5);
                    }
                }
            }
            catch { }
        }

        private void panelBookingsChart_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Panel panel = (Panel)sender;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                DataTable bookingsData = GetBookingsChartData();
                if (bookingsData.Rows.Count == 0) return;

                int margin = 40;
                int chartWidth = panel.Width - (2 * margin);
                int chartHeight = panel.Height - (2 * margin);
                Rectangle chartArea = new Rectangle(margin, margin, chartWidth, chartHeight);

                g.FillRectangle(new SolidBrush(Color.White), panel.ClientRectangle);

                // Find max value
                int maxValue = 0;
                foreach (DataRow row in bookingsData.Rows)
                {
                    int value = Convert.ToInt32(row["Bookings"]);
                    if (value > maxValue) maxValue = value;
                }
                if (maxValue == 0) maxValue = 1;

                // Draw Y-axis labels and grid
                Font labelFont = new Font("Segoe UI", 8);
                Brush labelBrush = Brushes.Gray;
                int ySteps = 5;
                for (int i = 0; i <= ySteps; i++)
                {
                    int value = maxValue * i / ySteps;
                    int y = chartArea.Bottom - (chartHeight * i / ySteps);
                    g.DrawString(value.ToString(), labelFont, labelBrush, 10, y - 8);
                    g.DrawLine(Pens.LightGray, chartArea.Left, y, chartArea.Right, y);
                }

                // Draw bars
                int barCount = bookingsData.Rows.Count;
                int barWidth = Math.Max(15, chartWidth / (barCount * 2));
                int spacing = Math.Max(5, barWidth / 3);
                int totalWidth = (barWidth + spacing) * barCount;
                int startX = chartArea.Left + (chartWidth - totalWidth) / 2;

                for (int i = 0; i < barCount; i++)
                {
                    int bookings = Convert.ToInt32(bookingsData.Rows[i]["Bookings"]);
                    int barHeight = (int)((float)bookings / maxValue * chartHeight);
                    int x = startX + (i * (barWidth + spacing));
                    int y = chartArea.Bottom - barHeight;

                    Rectangle barRect = new Rectangle(x, y, barWidth, barHeight);
                    using (LinearGradientBrush barBrush = new LinearGradientBrush(
                        barRect,
                        Color.FromArgb(52, 152, 219),
                        Color.FromArgb(41, 128, 185),
                        90f))
                    {
                        g.FillRectangle(barBrush, barRect);
                    }

                    g.DrawRectangle(new Pen(Color.FromArgb(41, 128, 185), 1), barRect);

                    // Draw value on top of bar
                    string valueStr = bookings.ToString();
                    SizeF textSize = g.MeasureString(valueStr, labelFont);
                    g.DrawString(valueStr, labelFont, Brushes.Black,
                        x + (barWidth - textSize.Width) / 2, y - 20);

                    // Draw date label below bar
                    DateTime date = Convert.ToDateTime(bookingsData.Rows[i]["PaymentDate"]);
                    string dateLabel = date.ToString("MMM dd");
                    SizeF daySize = g.MeasureString(dateLabel, labelFont);

                    // Only show labels if there's enough space
                    if (barCount <= 10)
                    {
                        g.DrawString(dateLabel, labelFont, labelBrush,
                            x + (barWidth - daySize.Width) / 2, chartArea.Bottom + 5);
                    }
                }
            }
            catch { }
        }

        private void panelPaymentChart_Paint(object sender, PaintEventArgs e)
        {
            try
            {
                Panel panel = (Panel)sender;
                Graphics g = e.Graphics;
                g.SmoothingMode = SmoothingMode.AntiAlias;

                DataTable paymentData = GetPaymentMethodsData();
                if (paymentData.Rows.Count == 0) return;

                g.FillRectangle(new SolidBrush(Color.White), panel.ClientRectangle);

                decimal total = 0;
                foreach (DataRow row in paymentData.Rows)
                {
                    total += Convert.ToDecimal(row["Amount"]);
                }
                if (total == 0) return;

                int size = Math.Min(panel.Width, panel.Height) - 100;
                int x = (panel.Width - size) / 2;
                int y = 20;
                Rectangle pieRect = new Rectangle(x, y, size, size);

                Color[] colors = {
                    Color.FromArgb(46, 204, 113),
                    Color.FromArgb(52, 152, 219),
                    Color.FromArgb(155, 89, 182),
                    Color.FromArgb(230, 126, 34)
                };

                float startAngle = 0;
                int colorIndex = 0;

                foreach (DataRow row in paymentData.Rows)
                {
                    decimal amount = Convert.ToDecimal(row["Amount"]);
                    float sweepAngle = (float)(amount / total * 360);

                    using (SolidBrush brush = new SolidBrush(colors[colorIndex % colors.Length]))
                    {
                        g.FillPie(brush, pieRect, startAngle, sweepAngle);
                    }

                    g.DrawPie(new Pen(Color.White, 2), pieRect, startAngle, sweepAngle);

                    startAngle += sweepAngle;
                    colorIndex++;
                }

                int legendX = x + size + 20;
                int legendY = y + 50;
                Font legendFont = new Font("Segoe UI", 9);
                colorIndex = 0;

                foreach (DataRow row in paymentData.Rows)
                {
                    string method = row["PaymentMethod"].ToString();
                    decimal amount = Convert.ToDecimal(row["Amount"]);
                    decimal percentage = (amount / total) * 100;

                    g.FillRectangle(new SolidBrush(colors[colorIndex % colors.Length]),
                        legendX, legendY, 15, 15);
                    g.DrawRectangle(Pens.Gray, legendX, legendY, 15, 15);

                    string text = $"{method} ({percentage:F1}%)";
                    g.DrawString(text, legendFont, Brushes.Black, legendX + 20, legendY);

                    legendY += 25;
                    colorIndex++;
                }
            }
            catch { }
        }

        // ==================== DATA RETRIEVAL FOR CHARTS ====================

        private DataTable GetRevenueChartData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "";

                    if (currentPeriod == "weekly")
                    {
                        // Get last 7 days of revenue
                        query = @"
                    SELECT 
                        CAST(PaymentDate AS DATE) as PaymentDate,
                        ISNULL(SUM(TotalPrice), 0) as Revenue
                    FROM dbo.Payments
                    WHERE PaymentDate >= DATEADD(DAY, -7, GETDATE())
                    GROUP BY CAST(PaymentDate AS DATE)
                    ORDER BY PaymentDate";
                    }
                    else if (currentPeriod == "custom")
                    {
                        // Get revenue for custom date range
                        query = $@"
                    SELECT 
                        CAST(PaymentDate AS DATE) as PaymentDate,
                        ISNULL(SUM(TotalPrice), 0) as Revenue
                    FROM dbo.Payments
                    WHERE PaymentDate BETWEEN '{dtpStart.Value:yyyy-MM-dd}' AND '{dtpEnd.Value:yyyy-MM-dd}'
                    GROUP BY CAST(PaymentDate AS DATE)
                    ORDER BY PaymentDate";
                    }
                    else
                    {
                        // Get last 30 days for "all" view
                        query = @"
                    SELECT 
                        CAST(PaymentDate AS DATE) as PaymentDate,
                        ISNULL(SUM(TotalPrice), 0) as Revenue
                    FROM dbo.Payments
                    WHERE PaymentDate >= DATEADD(DAY, -30, GETDATE())
                    GROUP BY CAST(PaymentDate AS DATE)
                    ORDER BY PaymentDate";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);

                    // ✅ REMOVED DEBUG MessageBox - This was causing the error popup!
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error in GetRevenueChartData: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return dt;
        }

        private DataTable GetBookingsChartData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string query = "";

                    if (currentPeriod == "weekly")
                    {
                        // Get last 7 days of bookings
                        query = @"
                    SELECT 
                        CAST(PaymentDate AS DATE) as PaymentDate,
                        COUNT(*) as Bookings
                    FROM dbo.Payments
                    WHERE PaymentDate >= DATEADD(DAY, -7, GETDATE())
                    GROUP BY CAST(PaymentDate AS DATE)
                    ORDER BY PaymentDate";
                    }
                    else if (currentPeriod == "custom")
                    {
                        // Get bookings for custom date range
                        query = $@"
                    SELECT 
                        CAST(PaymentDate AS DATE) as PaymentDate,
                        COUNT(*) as Bookings
                    FROM dbo.Payments
                    WHERE PaymentDate BETWEEN '{dtpStart.Value:yyyy-MM-dd}' AND '{dtpEnd.Value:yyyy-MM-dd}'
                    GROUP BY CAST(PaymentDate AS DATE)
                    ORDER BY PaymentDate";
                    }
                    else
                    {
                        // Get last 30 days for "all" view
                        query = @"
                    SELECT 
                        CAST(PaymentDate AS DATE) as PaymentDate,
                        COUNT(*) as Bookings
                    FROM dbo.Payments
                    WHERE PaymentDate >= DATEADD(DAY, -30, GETDATE())
                    GROUP BY CAST(PaymentDate AS DATE)
                    ORDER BY PaymentDate";
                    }

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch { }
            return dt;
        }

        private DataTable GetPaymentMethodsData()
        {
            DataTable dt = new DataTable();
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                {
                    con.Open();
                    string dateFilter = GetDateFilterForPayments(currentPeriod);

                    string query = $@"
                        SELECT 
                            PaymentMode as PaymentMethod,
                            SUM(TotalPrice) as Amount
                        FROM dbo.Payments
                        WHERE {dateFilter}
                        GROUP BY PaymentMode
                        ORDER BY Amount DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.Fill(dt);
                }
            }
            catch { }
            return dt;
        }

        private void panelMain_Paint(object sender, PaintEventArgs e) { }
        private void cardOccupancy_Paint(object sender, PaintEventArgs e) { }
        private void panelHeader_Paint(object sender, PaintEventArgs e) { }
        private void panelKPIContainer_Paint(object sender, PaintEventArgs e) { }
        private void panelKPIContainer_Paint_1(object sender, PaintEventArgs e) { }
    }
}