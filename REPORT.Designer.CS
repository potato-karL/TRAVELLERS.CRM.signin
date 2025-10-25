namespace signin
{
    partial class REPORT
    {
        private System.ComponentModel.IContainer components = null;

        // Main UI Components
        private System.Windows.Forms.Panel panelMain;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label labelTitle;
        private System.Windows.Forms.Label labelDateTime;

        // Filter Section
        private System.Windows.Forms.Panel panelFilters;
        private System.Windows.Forms.Label labelFilters;
        private System.Windows.Forms.Button btnWeekly;
        private System.Windows.Forms.Button btnCustom;
        private System.Windows.Forms.DateTimePicker dtpStart;
        private System.Windows.Forms.DateTimePicker dtpEnd;
        private System.Windows.Forms.Label labelRange;

        // KPI Cards Section
        private System.Windows.Forms.Panel panelKPIContainer;
        private System.Windows.Forms.Panel cardRevenue;
        private System.Windows.Forms.Panel cardBookings;
        private System.Windows.Forms.Panel cardOccupancy;

        private System.Windows.Forms.Label lblRevenueTitle;
        private System.Windows.Forms.Label lblRevenueAmount;
        private System.Windows.Forms.Label lblRevenueChange;

        private System.Windows.Forms.Label lblBookingsTitle;
        private System.Windows.Forms.Label lblBookingsCount;
        private System.Windows.Forms.Label lblBookingsChange;

        private System.Windows.Forms.Label lblOccupancyTitle;
        private System.Windows.Forms.Label lblOccupancyPercent;
        private System.Windows.Forms.Label lblOccupancyChange;

        // Charts Section
        private System.Windows.Forms.Panel panelChartsContainer;
        private System.Windows.Forms.Panel panelRevenueChart;
        private System.Windows.Forms.Panel panelBookingsChart;
        private System.Windows.Forms.Panel panelPaymentChart;

        private System.Windows.Forms.Label lblRevenueChartTitle;
        private System.Windows.Forms.Label lblBookingsChartTitle;
        private System.Windows.Forms.Label lblPaymentChartTitle;

        // Data Grid Section
        private System.Windows.Forms.Panel panelReportData;
        private System.Windows.Forms.Label labelReportData;
        private System.Windows.Forms.DataGridView dataGridReport;

        // Action Buttons
        private System.Windows.Forms.Panel panelActions;
        private System.Windows.Forms.Button buttonExportExcel;
        private System.Windows.Forms.Button buttonPrintReport;
        private System.Windows.Forms.Button buttonRefresh;
        private System.Windows.Forms.Button buttonExportPDF;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            panelMain = new Panel();
            panelActions = new Panel();
            buttonExportPDF = new Button();
            buttonRefresh = new Button();
            buttonPrintReport = new Button();
            buttonExportExcel = new Button();
            panelReportData = new Panel();
            dataGridReport = new DataGridView();
            labelReportData = new Label();
            panelChartsContainer = new Panel();
            panelPaymentChart = new Panel();
            lblPaymentChartTitle = new Label();
            panelBookingsChart = new Panel();
            lblBookingsChartTitle = new Label();
            panelRevenueChart = new Panel();
            lblRevenueChartTitle = new Label();
            panelKPIContainer = new Panel();
            cardOccupancy = new Panel();
            lblOccupancyChange = new Label();
            lblOccupancyPercent = new Label();
            lblOccupancyTitle = new Label();
            cardBookings = new Panel();
            lblBookingsChange = new Label();
            lblBookingsCount = new Label();
            lblBookingsTitle = new Label();
            cardRevenue = new Panel();
            lblRevenueChange = new Label();
            lblRevenueAmount = new Label();
            lblRevenueTitle = new Label();
            panelFilters = new Panel();
            btnCustom = new Button();
            dtpEnd = new DateTimePicker();
            dtpStart = new DateTimePicker();
            labelRange = new Label();
            btnWeekly = new Button();
            labelFilters = new Label();
            panelHeader = new Panel();
            labelDateTime = new Label();
            labelTitle = new Label();
            panelMain.SuspendLayout();
            panelActions.SuspendLayout();
            panelReportData.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridReport).BeginInit();
            panelChartsContainer.SuspendLayout();
            panelPaymentChart.SuspendLayout();
            panelBookingsChart.SuspendLayout();
            panelRevenueChart.SuspendLayout();
            panelKPIContainer.SuspendLayout();
            cardOccupancy.SuspendLayout();
            cardBookings.SuspendLayout();
            cardRevenue.SuspendLayout();
            panelFilters.SuspendLayout();
            panelHeader.SuspendLayout();
            SuspendLayout();
            // 
            // panelMain
            // 
            panelMain.AutoScroll = true;
            panelMain.BackColor = Color.FromArgb(240, 242, 245);
            panelMain.Controls.Add(panelActions);
            panelMain.Controls.Add(panelReportData);
            panelMain.Controls.Add(panelChartsContainer);
            panelMain.Controls.Add(panelKPIContainer);
            panelMain.Controls.Add(panelFilters);
            panelMain.Controls.Add(panelHeader);
            panelMain.Dock = DockStyle.Fill;
            panelMain.Location = new Point(0, 0);
            panelMain.Name = "panelMain";
            panelMain.Padding = new Padding(20);
            panelMain.Size = new Size(1577, 908);
            panelMain.TabIndex = 0;
            panelMain.Paint += panelMain_Paint;
            // 
            // panelActions
            // 
            panelActions.BackColor = Color.White;
            panelActions.Controls.Add(buttonExportPDF);
            panelActions.Controls.Add(buttonRefresh);
            panelActions.Controls.Add(buttonPrintReport);
            panelActions.Controls.Add(buttonExportExcel);
            panelActions.Dock = DockStyle.Top;
            panelActions.Location = new Point(20, 1244);
            panelActions.Name = "panelActions";
            panelActions.Padding = new Padding(15);
            panelActions.Size = new Size(1520, 80);
            panelActions.TabIndex = 5;
            // 
            // buttonExportPDF
            // 
            buttonExportPDF.BackColor = Color.FromArgb(192, 57, 43);
            buttonExportPDF.Cursor = Cursors.Hand;
            buttonExportPDF.FlatAppearance.BorderSize = 0;
            buttonExportPDF.FlatStyle = FlatStyle.Flat;
            buttonExportPDF.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonExportPDF.ForeColor = Color.White;
            buttonExportPDF.Location = new Point(690, 20);
            buttonExportPDF.Name = "buttonExportPDF";
            buttonExportPDF.Size = new Size(160, 45);
            buttonExportPDF.TabIndex = 3;
            buttonExportPDF.Text = "📑 Export to PDF";
            buttonExportPDF.UseVisualStyleBackColor = false;
            buttonExportPDF.Click += buttonExportPDF_Click;
            // 
            // buttonRefresh
            // 
            buttonRefresh.BackColor = Color.FromArgb(52, 152, 219);
            buttonRefresh.Cursor = Cursors.Hand;
            buttonRefresh.FlatAppearance.BorderSize = 0;
            buttonRefresh.FlatStyle = FlatStyle.Flat;
            buttonRefresh.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonRefresh.ForeColor = Color.White;
            buttonRefresh.Location = new Point(1020, 20);
            buttonRefresh.Name = "buttonRefresh";
            buttonRefresh.Size = new Size(160, 45);
            buttonRefresh.TabIndex = 2;
            buttonRefresh.Text = "🔄 Refresh Data";
            buttonRefresh.UseVisualStyleBackColor = false;
            buttonRefresh.Click += buttonRefresh_Click;
            // 
            // buttonPrintReport
            // 
            buttonPrintReport.BackColor = Color.FromArgb(155, 89, 182);
            buttonPrintReport.Cursor = Cursors.Hand;
            buttonPrintReport.FlatAppearance.BorderSize = 0;
            buttonPrintReport.FlatStyle = FlatStyle.Flat;
            buttonPrintReport.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonPrintReport.ForeColor = Color.White;
            buttonPrintReport.Location = new Point(520, 20);
            buttonPrintReport.Name = "buttonPrintReport";
            buttonPrintReport.Size = new Size(160, 45);
            buttonPrintReport.TabIndex = 1;
            buttonPrintReport.Text = "🖨️ Print Report";
            buttonPrintReport.UseVisualStyleBackColor = false;
            buttonPrintReport.Click += buttonPrintReport_Click;
            // 
            // buttonExportExcel
            // 
            buttonExportExcel.BackColor = Color.FromArgb(39, 174, 96);
            buttonExportExcel.Cursor = Cursors.Hand;
            buttonExportExcel.FlatAppearance.BorderSize = 0;
            buttonExportExcel.FlatStyle = FlatStyle.Flat;
            buttonExportExcel.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            buttonExportExcel.ForeColor = Color.White;
            buttonExportExcel.Location = new Point(350, 20);
            buttonExportExcel.Name = "buttonExportExcel";
            buttonExportExcel.Size = new Size(160, 45);
            buttonExportExcel.TabIndex = 0;
            buttonExportExcel.Text = "📊 Export to Excel";
            buttonExportExcel.UseVisualStyleBackColor = false;
            buttonExportExcel.Click += buttonExportExcel_Click;
            // 
            // panelReportData
            // 
            panelReportData.BackColor = Color.White;
            panelReportData.Controls.Add(dataGridReport);
            panelReportData.Controls.Add(labelReportData);
            panelReportData.Dock = DockStyle.Top;
            panelReportData.Location = new Point(20, 794);
            panelReportData.Name = "panelReportData";
            panelReportData.Padding = new Padding(15);
            panelReportData.Size = new Size(1520, 450);
            panelReportData.TabIndex = 4;
            // 
            // dataGridReport
            // 
            dataGridReport.AllowUserToAddRows = false;
            dataGridReport.AllowUserToDeleteRows = false;
            dataGridReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridReport.BackgroundColor = Color.White;
            dataGridReport.BorderStyle = BorderStyle.None;
            dataGridReport.ColumnHeadersHeight = 40;
            dataGridReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridReport.Dock = DockStyle.Fill;
            dataGridReport.GridColor = Color.FromArgb(224, 224, 224);
            dataGridReport.Location = new Point(15, 57);
            dataGridReport.Name = "dataGridReport";
            dataGridReport.ReadOnly = true;
            dataGridReport.RowHeadersVisible = false;
            dataGridReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridReport.Size = new Size(1490, 378);
            dataGridReport.TabIndex = 1;
            dataGridReport.CellContentClick += dataGridReport_CellContentClick;
            // 
            // labelReportData
            // 
            labelReportData.BackColor = Color.FromArgb(44, 62, 80);
            labelReportData.Dock = DockStyle.Top;
            labelReportData.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            labelReportData.ForeColor = Color.White;
            labelReportData.Location = new Point(15, 15);
            labelReportData.Name = "labelReportData";
            labelReportData.Padding = new Padding(15, 0, 0, 0);
            labelReportData.Size = new Size(1490, 42);
            labelReportData.TabIndex = 0;
            labelReportData.Text = "📄 DETAILED TRANSACTION REPORT";
            labelReportData.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelChartsContainer
            // 
            panelChartsContainer.Controls.Add(panelPaymentChart);
            panelChartsContainer.Controls.Add(panelBookingsChart);
            panelChartsContainer.Controls.Add(panelRevenueChart);
            panelChartsContainer.Dock = DockStyle.Top;
            panelChartsContainer.Location = new Point(20, 354);
            panelChartsContainer.Name = "panelChartsContainer";
            panelChartsContainer.Padding = new Padding(0, 20, 0, 0);
            panelChartsContainer.Size = new Size(1520, 440);
            panelChartsContainer.TabIndex = 3;
            // 
            // panelPaymentChart
            // 
            panelPaymentChart.BackColor = Color.White;
            panelPaymentChart.Controls.Add(lblPaymentChartTitle);
            panelPaymentChart.Location = new Point(1020, 0);
            panelPaymentChart.Name = "panelPaymentChart";
            panelPaymentChart.Size = new Size(500, 440);
            panelPaymentChart.TabIndex = 2;
            panelPaymentChart.Paint += PanelPaymentChart_Paint;
            // 
            // lblPaymentChartTitle
            // 
            lblPaymentChartTitle.BackColor = Color.FromArgb(155, 89, 182);
            lblPaymentChartTitle.Dock = DockStyle.Top;
            lblPaymentChartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblPaymentChartTitle.ForeColor = Color.White;
            lblPaymentChartTitle.Location = new Point(0, 0);
            lblPaymentChartTitle.Name = "lblPaymentChartTitle";
            lblPaymentChartTitle.Padding = new Padding(15, 0, 0, 0);
            lblPaymentChartTitle.Size = new Size(500, 35);
            lblPaymentChartTitle.TabIndex = 0;
            lblPaymentChartTitle.Text = "💳 Payment Methods Distribution";
            lblPaymentChartTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelBookingsChart
            // 
            panelBookingsChart.BackColor = Color.White;
            panelBookingsChart.Controls.Add(lblBookingsChartTitle);
            panelBookingsChart.Location = new Point(510, 0);
            panelBookingsChart.Name = "panelBookingsChart";
            panelBookingsChart.Size = new Size(500, 440);
            panelBookingsChart.TabIndex = 1;
            panelBookingsChart.Paint += PanelBookingsChart_Paint;
            // 
            // lblBookingsChartTitle
            // 
            lblBookingsChartTitle.BackColor = Color.FromArgb(52, 152, 219);
            lblBookingsChartTitle.Dock = DockStyle.Top;
            lblBookingsChartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblBookingsChartTitle.ForeColor = Color.White;
            lblBookingsChartTitle.Location = new Point(0, 0);
            lblBookingsChartTitle.Name = "lblBookingsChartTitle";
            lblBookingsChartTitle.Padding = new Padding(15, 0, 0, 0);
            lblBookingsChartTitle.Size = new Size(500, 35);
            lblBookingsChartTitle.TabIndex = 0;
            lblBookingsChartTitle.Text = "📊 Weekly Bookings Trend";
            lblBookingsChartTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelRevenueChart
            // 
            panelRevenueChart.BackColor = Color.White;
            panelRevenueChart.Controls.Add(lblRevenueChartTitle);
            panelRevenueChart.Location = new Point(0, 0);
            panelRevenueChart.Name = "panelRevenueChart";
            panelRevenueChart.Size = new Size(500, 440);
            panelRevenueChart.TabIndex = 0;
            panelRevenueChart.Paint += PanelRevenueChart_Paint;
            // 
            // lblRevenueChartTitle
            // 
            lblRevenueChartTitle.BackColor = Color.FromArgb(39, 174, 96);
            lblRevenueChartTitle.Dock = DockStyle.Top;
            lblRevenueChartTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblRevenueChartTitle.ForeColor = Color.White;
            lblRevenueChartTitle.Location = new Point(0, 0);
            lblRevenueChartTitle.Name = "lblRevenueChartTitle";
            lblRevenueChartTitle.Padding = new Padding(15, 0, 0, 0);
            lblRevenueChartTitle.Size = new Size(500, 35);
            lblRevenueChartTitle.TabIndex = 0;
            lblRevenueChartTitle.Text = "💵 Revenue Trend Analysis";
            lblRevenueChartTitle.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // panelKPIContainer
            // 
            panelKPIContainer.Controls.Add(cardOccupancy);
            panelKPIContainer.Controls.Add(cardBookings);
            panelKPIContainer.Controls.Add(cardRevenue);
            panelKPIContainer.Dock = DockStyle.Top;
            panelKPIContainer.Location = new Point(20, 174);
            panelKPIContainer.Name = "panelKPIContainer";
            panelKPIContainer.Padding = new Padding(0, 20, 0, 0);
            panelKPIContainer.Size = new Size(1520, 180);
            panelKPIContainer.TabIndex = 2;
            panelKPIContainer.Paint += panelKPIContainer_Paint_1;
            // 
            // cardOccupancy
            // 
            cardOccupancy.BackColor = Color.White;
            cardOccupancy.Controls.Add(lblOccupancyChange);
            cardOccupancy.Controls.Add(lblOccupancyPercent);
            cardOccupancy.Controls.Add(lblOccupancyTitle);
            cardOccupancy.Location = new Point(680, 20);
            cardOccupancy.Name = "cardOccupancy";
            cardOccupancy.Size = new Size(320, 140);
            cardOccupancy.TabIndex = 2;
            cardOccupancy.Paint += cardOccupancy_Paint;
            // 
            // lblOccupancyChange
            // 
            lblOccupancyChange.AutoSize = true;
            lblOccupancyChange.Font = new Font("Segoe UI", 9F);
            lblOccupancyChange.ForeColor = Color.FromArgb(39, 174, 96);
            lblOccupancyChange.Location = new Point(20, 105);
            lblOccupancyChange.Name = "lblOccupancyChange";
            lblOccupancyChange.Size = new Size(119, 15);
            lblOccupancyChange.TabIndex = 2;
            lblOccupancyChange.Text = "↑ 5% from last period";
            // 
            // lblOccupancyPercent
            // 
            lblOccupancyPercent.AutoSize = true;
            lblOccupancyPercent.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblOccupancyPercent.ForeColor = Color.FromArgb(230, 126, 34);
            lblOccupancyPercent.Location = new Point(15, 45);
            lblOccupancyPercent.Name = "lblOccupancyPercent";
            lblOccupancyPercent.Size = new Size(77, 51);
            lblOccupancyPercent.TabIndex = 1;
            lblOccupancyPercent.Text = "0%";
            // 
            // lblOccupancyTitle
            // 
            lblOccupancyTitle.AutoSize = true;
            lblOccupancyTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblOccupancyTitle.ForeColor = Color.FromArgb(127, 140, 141);
            lblOccupancyTitle.Location = new Point(15, 15);
            lblOccupancyTitle.Name = "lblOccupancyTitle";
            lblOccupancyTitle.Size = new Size(146, 20);
            lblOccupancyTitle.TabIndex = 0;
            lblOccupancyTitle.Text = "🏠 Occupancy Rate";
            // 
            // cardBookings
            // 
            cardBookings.BackColor = Color.White;
            cardBookings.Controls.Add(lblBookingsChange);
            cardBookings.Controls.Add(lblBookingsCount);
            cardBookings.Controls.Add(lblBookingsTitle);
            cardBookings.Location = new Point(340, 20);
            cardBookings.Name = "cardBookings";
            cardBookings.Size = new Size(320, 140);
            cardBookings.TabIndex = 1;
            // 
            // lblBookingsChange
            // 
            lblBookingsChange.AutoSize = true;
            lblBookingsChange.Font = new Font("Segoe UI", 9F);
            lblBookingsChange.ForeColor = Color.FromArgb(39, 174, 96);
            lblBookingsChange.Location = new Point(20, 105);
            lblBookingsChange.Name = "lblBookingsChange";
            lblBookingsChange.Size = new Size(125, 15);
            lblBookingsChange.TabIndex = 2;
            lblBookingsChange.Text = "↑ 12% from last period";
            // 
            // lblBookingsCount
            // 
            lblBookingsCount.AutoSize = true;
            lblBookingsCount.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblBookingsCount.ForeColor = Color.FromArgb(44, 62, 80);
            lblBookingsCount.Location = new Point(15, 45);
            lblBookingsCount.Name = "lblBookingsCount";
            lblBookingsCount.Size = new Size(44, 51);
            lblBookingsCount.TabIndex = 1;
            lblBookingsCount.Text = "0";
            // 
            // lblBookingsTitle
            // 
            lblBookingsTitle.AutoSize = true;
            lblBookingsTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblBookingsTitle.ForeColor = Color.FromArgb(127, 140, 141);
            lblBookingsTitle.Location = new Point(15, 15);
            lblBookingsTitle.Name = "lblBookingsTitle";
            lblBookingsTitle.Size = new Size(139, 20);
            lblBookingsTitle.TabIndex = 0;
            lblBookingsTitle.Text = "📋 Total Bookings";
            // 
            // cardRevenue
            // 
            cardRevenue.BackColor = Color.White;
            cardRevenue.Controls.Add(lblRevenueChange);
            cardRevenue.Controls.Add(lblRevenueAmount);
            cardRevenue.Controls.Add(lblRevenueTitle);
            cardRevenue.Location = new Point(0, 20);
            cardRevenue.Name = "cardRevenue";
            cardRevenue.Size = new Size(320, 140);
            cardRevenue.TabIndex = 0;
            // 
            // lblRevenueChange
            // 
            lblRevenueChange.AutoSize = true;
            lblRevenueChange.Font = new Font("Segoe UI", 9F);
            lblRevenueChange.ForeColor = Color.FromArgb(39, 174, 96);
            lblRevenueChange.Location = new Point(20, 105);
            lblRevenueChange.Name = "lblRevenueChange";
            lblRevenueChange.Size = new Size(125, 15);
            lblRevenueChange.TabIndex = 2;
            lblRevenueChange.Text = "↑ 15% from last period";
            // 
            // lblRevenueAmount
            // 
            lblRevenueAmount.AutoSize = true;
            lblRevenueAmount.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblRevenueAmount.ForeColor = Color.FromArgb(39, 174, 96);
            lblRevenueAmount.Location = new Point(15, 45);
            lblRevenueAmount.Name = "lblRevenueAmount";
            lblRevenueAmount.Size = new Size(122, 51);
            lblRevenueAmount.TabIndex = 1;
            lblRevenueAmount.Text = "₱0.00";
            // 
            // lblRevenueTitle
            // 
            lblRevenueTitle.AutoSize = true;
            lblRevenueTitle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblRevenueTitle.ForeColor = Color.FromArgb(127, 140, 141);
            lblRevenueTitle.Location = new Point(15, 15);
            lblRevenueTitle.Name = "lblRevenueTitle";
            lblRevenueTitle.Size = new Size(134, 20);
            lblRevenueTitle.TabIndex = 0;
            lblRevenueTitle.Text = "💰 Total Revenue";
            // 
            // panelFilters
            // 
            panelFilters.BackColor = Color.White;
            panelFilters.Controls.Add(btnCustom);
            panelFilters.Controls.Add(dtpEnd);
            panelFilters.Controls.Add(dtpStart);
            panelFilters.Controls.Add(labelRange);
            panelFilters.Controls.Add(btnWeekly);
            panelFilters.Controls.Add(labelFilters);
            panelFilters.Dock = DockStyle.Top;
            panelFilters.Location = new Point(20, 100);
            panelFilters.Name = "panelFilters";
            panelFilters.Padding = new Padding(20);
            panelFilters.Size = new Size(1520, 74);
            panelFilters.TabIndex = 1;
            panelFilters.Paint += panelFilters_Paint;
            // 
            // btnCustom
            // 
            btnCustom.BackColor = Color.FromArgb(44, 62, 80);
            btnCustom.Cursor = Cursors.Hand;
            btnCustom.FlatAppearance.BorderSize = 0;
            btnCustom.FlatStyle = FlatStyle.Flat;
            btnCustom.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnCustom.ForeColor = Color.White;
            btnCustom.Location = new Point(770, 18);
            btnCustom.Name = "btnCustom";
            btnCustom.Size = new Size(140, 38);
            btnCustom.TabIndex = 5;
            btnCustom.Text = "🔍 Apply Filter";
            btnCustom.UseVisualStyleBackColor = false;
            btnCustom.Click += btnCustom_Click;
            // 
            // dtpEnd
            // 
            dtpEnd.Font = new Font("Segoe UI", 10F);
            dtpEnd.Location = new Point(580, 24);
            dtpEnd.Name = "dtpEnd";
            dtpEnd.Size = new Size(180, 25);
            dtpEnd.TabIndex = 4;
            // 
            // dtpStart
            // 
            dtpStart.Font = new Font("Segoe UI", 10F);
            dtpStart.Location = new Point(380, 24);
            dtpStart.Name = "dtpStart";
            dtpStart.Size = new Size(180, 25);
            dtpStart.TabIndex = 3;
            // 
            // labelRange
            // 
            labelRange.AutoSize = true;
            labelRange.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            labelRange.ForeColor = Color.FromArgb(52, 73, 94);
            labelRange.Location = new Point(270, 26);
            labelRange.Name = "labelRange";
            labelRange.Size = new Size(109, 19);
            labelRange.TabIndex = 2;
            labelRange.Text = "Custom Range:";
            // 
            // btnWeekly
            // 
            btnWeekly.BackColor = Color.FromArgb(39, 174, 96);
            btnWeekly.Cursor = Cursors.Hand;
            btnWeekly.FlatAppearance.BorderSize = 0;
            btnWeekly.FlatStyle = FlatStyle.Flat;
            btnWeekly.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnWeekly.ForeColor = Color.White;
            btnWeekly.Location = new Point(140, 18);
            btnWeekly.Name = "btnWeekly";
            btnWeekly.Size = new Size(120, 38);
            btnWeekly.TabIndex = 1;
            btnWeekly.Text = "📊 Weekly";
            btnWeekly.UseVisualStyleBackColor = false;
            btnWeekly.Click += btnWeekly_Click;
            // 
            // labelFilters
            // 
            labelFilters.AutoSize = true;
            labelFilters.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            labelFilters.ForeColor = Color.FromArgb(52, 73, 94);
            labelFilters.Location = new Point(20, 26);
            labelFilters.Name = "labelFilters";
            labelFilters.Size = new Size(112, 20);
            labelFilters.TabIndex = 0;
            labelFilters.Text = "🔧 Filter Data:";
            // 
            // panelHeader
            // 
            panelHeader.BackColor = Color.FromArgb(44, 62, 80);
            panelHeader.Controls.Add(labelDateTime);
            panelHeader.Controls.Add(labelTitle);
            panelHeader.Dock = DockStyle.Top;
            panelHeader.Location = new Point(20, 20);
            panelHeader.Name = "panelHeader";
            panelHeader.Size = new Size(1520, 80);
            panelHeader.TabIndex = 0;
            panelHeader.Paint += panelHeader_Paint;
            // 
            // labelDateTime
            // 
            labelDateTime.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            labelDateTime.Font = new Font("Segoe UI", 10F);
            labelDateTime.ForeColor = Color.FromArgb(189, 195, 199);
            labelDateTime.Location = new Point(1320, 45);
            labelDateTime.Name = "labelDateTime";
            labelDateTime.Size = new Size(180, 25);
            labelDateTime.TabIndex = 1;
            labelDateTime.Text = "October 01, 2025";
            labelDateTime.TextAlign = ContentAlignment.MiddleRight;
            // 
            // labelTitle
            // 
            labelTitle.AutoSize = true;
            labelTitle.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            labelTitle.ForeColor = Color.White;
            labelTitle.Location = new Point(20, 20);
            labelTitle.Name = "labelTitle";
            labelTitle.Size = new Size(344, 45);
            labelTitle.TabIndex = 0;
            labelTitle.Text = "📊 Reports & Analytics";
            // 
            // REPORT
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1577, 908);
            Controls.Add(panelMain);
            Name = "REPORT";
            Text = "Reports & Analytics Dashboard";
            Load += REPORT_Load;
            panelMain.ResumeLayout(false);
            panelActions.ResumeLayout(false);
            panelReportData.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridReport).EndInit();
            panelChartsContainer.ResumeLayout(false);
            panelPaymentChart.ResumeLayout(false);
            panelBookingsChart.ResumeLayout(false);
            panelRevenueChart.ResumeLayout(false);
            panelKPIContainer.ResumeLayout(false);
            cardOccupancy.ResumeLayout(false);
            cardOccupancy.PerformLayout();
            cardBookings.ResumeLayout(false);
            cardBookings.PerformLayout();
            cardRevenue.ResumeLayout(false);
            cardRevenue.PerformLayout();
            panelFilters.ResumeLayout(false);
            panelFilters.PerformLayout();
            panelHeader.ResumeLayout(false);
            panelHeader.PerformLayout();
            ResumeLayout(false);
        }

        // Paint events for custom chart rendering
        private void PanelRevenueChart_Paint(object sender, PaintEventArgs e)
        {
            DrawLineChart(e.Graphics, panelRevenueChart, "Revenue", Color.FromArgb(39, 174, 96));
        }

        private void PanelBookingsChart_Paint(object sender, PaintEventArgs e)
        {
            DrawBarChart(e.Graphics, panelBookingsChart, "Bookings", Color.FromArgb(52, 152, 219));
        }

        private void PanelPaymentChart_Paint(object sender, PaintEventArgs e)
        {
            DrawPieChart(e.Graphics, panelPaymentChart);
        }

        // Helper method to draw line chart
        private void DrawLineChart(Graphics g, Panel panel, string label, Color color)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int margin = 50;
            int chartWidth = panel.Width - (margin * 2);
            int chartHeight = panel.Height - 100;
            int startY = 60;

            // Sample data points
            float[] dataPoints = { 45000, 52000, 48000, 61000, 58000, 72000, 68000 };
            string[] labels = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            // Find max value for scaling
            float maxValue = 0;
            foreach (float value in dataPoints)
                if (value > maxValue) maxValue = value;

            // Draw grid lines
            Pen gridPen = new Pen(Color.FromArgb(230, 230, 230), 1);
            for (int i = 0; i <= 5; i++)
            {
                int y = startY + (chartHeight * i / 5);
                g.DrawLine(gridPen, margin, y, panel.Width - margin, y);

                // Draw Y-axis labels
                float labelValue = maxValue * (5 - i) / 5;
                g.DrawString($"₱{labelValue / 1000:F0}K", new Font("Segoe UI", 8), Brushes.Gray, 5, y - 8);
            }

            // Draw data line
            Pen linePen = new Pen(color, 3);
            Point[] points = new Point[dataPoints.Length];

            for (int i = 0; i < dataPoints.Length; i++)
            {
                int x = margin + (chartWidth * i / (dataPoints.Length - 1));
                int y = startY + chartHeight - (int)((dataPoints[i] / maxValue) * chartHeight);
                points[i] = new Point(x, y);

                // Draw data point
                g.FillEllipse(new SolidBrush(color), x - 4, y - 4, 8, 8);
                g.DrawEllipse(new Pen(Color.White, 2), x - 4, y - 4, 8, 8);

                // Draw X-axis labels
                g.DrawString(labels[i], new Font("Segoe UI", 8), Brushes.Gray, x - 15, startY + chartHeight + 10);
            }

            // Draw line connecting points
            if (points.Length > 1)
                g.DrawLines(linePen, points);

            // Draw gradient fill under line
            if (points.Length > 1)
            {
                Point[] fillPoints = new Point[points.Length + 2];
                Array.Copy(points, fillPoints, points.Length);
                fillPoints[points.Length] = new Point(points[points.Length - 1].X, startY + chartHeight);
                fillPoints[points.Length + 1] = new Point(points[0].X, startY + chartHeight);

                using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Point(0, startY),
                        new Point(0, startY + chartHeight),
                        Color.FromArgb(60, color),
                        Color.FromArgb(5, color)))
                {
                    g.FillPolygon(brush, fillPoints);
                }
            }
        }

        // Helper method to draw bar chart
        private void DrawBarChart(Graphics g, Panel panel, string label, Color color)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            int margin = 50;
            int chartHeight = panel.Height - 100;
            int startY = 60;

            // Sample data
            float[] dataPoints = { 12, 15, 11, 18, 14, 20, 17 };
            string[] labels = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };

            float maxValue = 0;
            foreach (float value in dataPoints)
                if (value > maxValue) maxValue = value;

            int barWidth = (panel.Width - (margin * 2)) / (dataPoints.Length * 2);

            // Draw bars
            for (int i = 0; i < dataPoints.Length; i++)
            {
                int x = margin + (i * barWidth * 2);
                int barHeight = (int)((dataPoints[i] / maxValue) * chartHeight);
                int y = startY + chartHeight - barHeight;

                // Create gradient brush for bar
                using (System.Drawing.Drawing2D.LinearGradientBrush brush =
                    new System.Drawing.Drawing2D.LinearGradientBrush(
                        new Rectangle(x, y, barWidth, barHeight),
                        color,
                        Color.FromArgb(color.R - 30, color.G - 30, color.B - 30),
                        90f))
                {
                    g.FillRectangle(brush, x, y, barWidth, barHeight);
                }

                // Draw value on top of bar
                g.DrawString(dataPoints[i].ToString(), new Font("Segoe UI", 9, FontStyle.Bold),
                    new SolidBrush(color), x + barWidth / 2 - 8, y - 20);

                // Draw label
                g.DrawString(labels[i], new Font("Segoe UI", 8), Brushes.Gray,
                    x + barWidth / 2 - 12, startY + chartHeight + 10);
            }
        }

        // Helper method to draw pie chart
        private void DrawPieChart(Graphics g, Panel panel)
        {
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Sample data for payment methods
            string[] methods = { "Cash", "GCash", "Credit Card", "Bank Transfer" };
            float[] values = { 35, 30, 25, 10 };
            Color[] colors = {
                Color.FromArgb(39, 174, 96),
                Color.FromArgb(52, 152, 219),
                Color.FromArgb(155, 89, 182),
                Color.FromArgb(230, 126, 34)
            };

            int centerX = panel.Width / 2;
            int centerY = (panel.Height + 45) / 2;
            int radius = Math.Min(panel.Width, panel.Height - 100) / 3;

            float startAngle = 0;
            float total = 0;
            foreach (float value in values) total += value;

            // Draw pie slices
            for (int i = 0; i < values.Length; i++)
            {
                float sweepAngle = (values[i] / total) * 360;

                using (SolidBrush brush = new SolidBrush(colors[i]))
                {
                    g.FillPie(brush, centerX - radius, centerY - radius,
                        radius * 2, radius * 2, startAngle, sweepAngle);
                }

                startAngle += sweepAngle;
            }

            // Draw legend
            int legendX = centerX + radius + 30;
            int legendY = centerY - radius;

            for (int i = 0; i < methods.Length; i++)
            {
                // Draw color box
                g.FillRectangle(new SolidBrush(colors[i]), legendX, legendY + (i * 30), 20, 20);

                // Draw label and percentage
                float percentage = (values[i] / total) * 100;
                string legendText = $"{methods[i]} ({percentage:F1}%)";
                g.DrawString(legendText, new Font("Segoe UI", 9), Brushes.Black,
                    legendX + 30, legendY + (i * 30) + 2);
            }
        }
    }
}