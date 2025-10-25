using System;
using System.Data;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace signin
{
    public partial class Dashboard : Form
    {
        private Label lblWeeklyIncome;
        private Label lblGrossToday;
        private Label lblOccupancy;
        private Button btnAmenities;
        private Button btnCheckIn;
        private Button btnInHouse;
        private Button btnGuestManagement;
        private Button btnUserAdd;
        private Button btnRoom;
        private Panel panelTransactionsSubmenu;
        private System.Windows.Forms.Timer submenuTimer;
        private System.Windows.Forms.Timer refreshTimer;
        private bool isExpanding = false;
        private const int SUBMENU_HEIGHT = 350;
        private const int ANIMATION_STEP = 35;

        private Panel mainPanel; // Store reference to main panel
        private FlowLayoutPanel kpiPanel; // Store reference to KPI panel

        private string userRole;

        public Dashboard(string v)
        {
            InitializeComponent();
            userRole = v;
            ApplyRoleRestrictions();
            ShowDashboardOverview();
            InitializeRefreshTimer();

            // Add resize event handler
            panel2.Resize += Panel2_Resize;
        }

        public Dashboard()
        {
        }

        private void Panel2_Resize(object sender, EventArgs e)
        {
            // Recenter and resize dashboard content when panel2 is resized
            if (mainPanel != null && mainPanel.Parent == panel2)
            {
                CenterAndResizeDashboardContent();
            }
        }

        private void CenterAndResizeDashboardContent()
        {
            if (mainPanel == null) return;

            int availableWidth = panel2.ClientSize.Width;
            int contentWidth = Math.Min(1200, availableWidth - 40); // Max 1200px, with 20px margins

            // Center the main panel content
            int leftMargin = Math.Max(20, (availableWidth - contentWidth) / 2);

            // Update KPI panel if it exists
            if (kpiPanel != null)
            {
                kpiPanel.Location = new Point(leftMargin, 70);
                kpiPanel.Width = contentWidth;

                // Adjust KPI card size based on available width
                int cardWidth = Math.Min(300, (contentWidth - 40) / 3);
                foreach (Control ctrl in kpiPanel.Controls)
                {
                    if (ctrl is Panel card)
                    {
                        card.Width = cardWidth;
                    }
                }
            }

            // Update all other controls in main panel
            foreach (Control ctrl in mainPanel.Controls)
            {
                if (ctrl is Label lbl && ctrl != kpiPanel)
                {
                    lbl.Location = new Point(leftMargin, lbl.Location.Y);
                }
                else if (ctrl is DataGridView dgv)
                {
                    dgv.Location = new Point(leftMargin, dgv.Location.Y);
                    dgv.Width = contentWidth;
                }
            }
        }

        private void ApplyRoleRestrictions()
        {
            if (userRole == "Employee")
            {
                button1.Visible = true;
                button20.Visible = true;
                button2.Visible = false;
                button3.Visible = false;
                button4.Visible = false;
                button5.Visible = false;
            }
            else if (userRole == "Admin")
            {
                button1.Visible = true;
                button2.Visible = true;
                button3.Visible = true;
                button4.Visible = true;
                button5.Visible = true;
                button20.Visible = true;
            }
        }

        private void InitializeRefreshTimer()
        {
            refreshTimer = new System.Windows.Forms.Timer();
            refreshTimer.Interval = 5000;
            refreshTimer.Tick += RefreshTimer_Tick;
            refreshTimer.Start();
        }

        private void RefreshTimer_Tick(object sender, EventArgs e)
        {
            if (panel2.Controls.Count > 0 && panel2.Controls[0] is Panel mp && mp.Controls.Count > 0)
            {
                if (mp.Controls[0] is Label lbl && lbl.Text == "Dashboard Overview")
                {
                    RefreshDashboardData();
                }
            }
        }

        private void RefreshDashboardData()
        {
            try
            {
                LoadKPIValues();

                if (panel2.Controls.Count > 0 && panel2.Controls[0] is Panel mp)
                {
                    int dgvIndex = 0;
                    foreach (Control ctrl in mp.Controls)
                    {
                        if (ctrl is DataGridView dgv)
                        {
                            switch (dgvIndex)
                            {
                                case 0:
                                    RefreshDataGridView(dgv, LoadLatestBookings);
                                    break;
                                case 1:
                                    RefreshDataGridView(dgv, LoadLatestCheckIns);
                                    break;
                            }
                            dgvIndex++;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Refresh error: " + ex.Message);
            }
        }

        private void RefreshDataGridView(DataGridView dgv, Action<DataGridView> loadAction)
        {
            int scrollPosition = dgv.FirstDisplayedScrollingRowIndex;
            dgv.Rows.Clear();
            loadAction(dgv);

            if (scrollPosition >= 0 && scrollPosition < dgv.Rows.Count)
            {
                dgv.FirstDisplayedScrollingRowIndex = scrollPosition;
            }
        }

        private void ShowDashboardOverview()
        {
            LoadDashboardHome();
            LoadKPIValues();

            if (refreshTimer != null)
            {
                refreshTimer.Start();
            }
        }

        private void LoadFormInPanel(Form form)
        {
            panel2.Controls.Clear();
            form.TopLevel = false;
            form.FormBorderStyle = FormBorderStyle.None;
            form.Dock = DockStyle.Fill;
            panel2.Controls.Add(form);
            form.BringToFront();
            form.Show();

            if (refreshTimer != null)
            {
                refreshTimer.Stop();
            }
        }

        private void LoadDashboardHome()
        {
            panel2.Controls.Clear();

            mainPanel = new Panel
            {
                Dock = DockStyle.Fill,
                AutoScroll = true,
                BackColor = Color.WhiteSmoke
            };
            panel2.Controls.Add(mainPanel);

            int availableWidth = panel2.ClientSize.Width;
            int contentWidth = Math.Min(1200, availableWidth - 40);
            int leftMargin = Math.Max(20, (availableWidth - contentWidth) / 2);

            Label lblWelcome = new Label
            {
                Text = "Dashboard Overview",
                Font = new Font("Segoe UI", 16F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(leftMargin, 20),
                AutoSize = true
            };
            mainPanel.Controls.Add(lblWelcome);

            // KPI Cards - Now responsive
            kpiPanel = new FlowLayoutPanel
            {
                Location = new Point(leftMargin, 70),
                Size = new Size(contentWidth, 160),
                BackColor = Color.Transparent,
                AutoSize = false,
                WrapContents = true,
                Anchor = AnchorStyles.Top | AnchorStyles.Left
            };
            mainPanel.Controls.Add(kpiPanel);

            int cardWidth = Math.Min(300, (contentWidth - 40) / 3);
            lblWeeklyIncome = CreateKPICardAndReturnValueLabel(kpiPanel, "Weekly Gross In", "₱0", Color.FromArgb(46, 204, 113), cardWidth);
            lblGrossToday = CreateKPICardAndReturnValueLabel(kpiPanel, "Gross Income Today", "₱0", Color.FromArgb(52, 152, 219), cardWidth);
            lblOccupancy = CreateKPICardAndReturnValueLabel(kpiPanel, "Occupancy %", "0", Color.FromArgb(230, 126, 34), cardWidth);

            int currentY = 250;

            // Latest Bookings Section
            currentY = CreateLatestSection(mainPanel, "Latest Bookings", currentY, LoadLatestBookings, leftMargin, contentWidth);

            // Latest Check-ins Section
            currentY = CreateLatestSection(mainPanel, "Latest Check-ins", currentY, LoadLatestCheckIns, leftMargin, contentWidth);
        }

        private int CreateLatestSection(Panel mp, string title, int startY, Action<DataGridView> loadDataAction, int leftMargin, int contentWidth)
        {
            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 14F, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(leftMargin, startY),
                AutoSize = true
            };
            mp.Controls.Add(lblTitle);

            DataGridView dgv = new DataGridView
            {
                Location = new Point(leftMargin, startY + 40),
                Size = new Size(contentWidth, 220),
                BackgroundColor = Color.White,
                BorderStyle = BorderStyle.None,
                AllowUserToAddRows = false,
                AllowUserToDeleteRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
                ColumnHeadersHeight = 40,
                RowTemplate = { Height = 35 }
            };

            dgv.ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 11F, FontStyle.Bold),
                BackColor = Color.FromArgb(44, 62, 80),
                ForeColor = Color.White,
                Padding = new Padding(5)
            };

            dgv.DefaultCellStyle = new DataGridViewCellStyle
            {
                Font = new Font("Segoe UI", 10F),
                Padding = new Padding(5),
                BackColor = Color.White,
                SelectionBackColor = Color.FromArgb(52, 152, 219),
                SelectionForeColor = Color.White
            };

            loadDataAction(dgv);
            mp.Controls.Add(dgv);

            return startY + 280;
        }

        private void LoadLatestCheckIns(DataGridView dgv)
        {
            dgv.Columns.Clear();

            dgv.Columns.Add("GuestName", "Guest Name");
            dgv.Columns.Add("RoomNumber", "Room Number");
            dgv.Columns.Add("CheckInDate", "Check-in Date");
            dgv.Columns.Add("CheckOutDate", "Check-out Date");
            dgv.Columns.Add("TotalAmount", "Total Amount");

            try
            {
                DbConnection db = new DbConnection();
                string query = @"SELECT TOP 5 p.GuestName, ci.RoomNumber, ci.CheckInDate, 
                               p.PaymentDate, p.TotalPrice
                               FROM Payments p
                               INNER JOIN Check_In ci ON p.CheckIn_ID = ci.CheckIn_ID
                               ORDER BY p.PaymentDate DESC";

                DataTable dt = db.ExecuteQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        DateTime checkInDate = r["CheckInDate"] != DBNull.Value
                            ? Convert.ToDateTime(r["CheckInDate"])
                            : DateTime.Now;

                        DateTime checkOutDate = r["PaymentDate"] != DBNull.Value
                            ? Convert.ToDateTime(r["PaymentDate"])
                            : DateTime.Now;

                        decimal totalPrice = r["TotalPrice"] != DBNull.Value
                            ? Convert.ToDecimal(r["TotalPrice"])
                            : 0;

                        dgv.Rows.Add(
                            r["GuestName"]?.ToString(),
                            r["RoomNumber"]?.ToString(),
                            checkInDate.ToString("MMM dd, yyyy"),
                            checkOutDate.ToString("MMM dd, yyyy hh:mm tt"),
                            totalPrice.ToString("₱#,##0.00")
                        );
                    }
                }
                else
                {
                    dgv.Rows.Add("No check-ins yet", "-", "-", "-", "-");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading check-ins: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadLatestBookings(DataGridView dgv)
        {
            dgv.Columns.Clear();

            dgv.Columns.Add("GuestName", "Guest Name");
            dgv.Columns.Add("RoomNumber", "Room Number");
            dgv.Columns.Add("CheckInDate", "Check-in Date");
            dgv.Columns.Add("CheckOutDate", "Check-out Date");

            DataGridViewTextBoxColumn statusColumn = new DataGridViewTextBoxColumn
            {
                Name = "Status",
                HeaderText = "Status",
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    Alignment = DataGridViewContentAlignment.MiddleCenter
                }
            };
            dgv.Columns.Add(statusColumn);

            dgv.CellFormatting -= DgvBookings_CellFormatting;
            dgv.CellFormatting += DgvBookings_CellFormatting;

            try
            {
                DbConnection db = new DbConnection();
                string query = @"SELECT TOP 5 b.Guest_Name, b.RoomNumber, b.CheckInDate, b.CheckOutDate, b.Status 
                               FROM Bookings b
                               WHERE b.Status = 'Booked' 
                               AND NOT EXISTS (
                                   SELECT 1 FROM Check_In ci 
                                   WHERE ci.BookingID = b.BookingID 
                                   AND ci.Status NOT IN ('Checked Out', 'CheckedOut', 'Completed', 'Cancelled')
                               )
                               ORDER BY b.BookingID DESC";

                DataTable dt = db.ExecuteQuery(query);

                if (dt != null && dt.Rows.Count > 0)
                {
                    foreach (DataRow r in dt.Rows)
                    {
                        DateTime checkInDate = r["CheckInDate"] != DBNull.Value
                            ? Convert.ToDateTime(r["CheckInDate"])
                            : DateTime.Now;

                        string checkOutDate = r["CheckOutDate"] != DBNull.Value
                            ? Convert.ToDateTime(r["CheckOutDate"]).ToString("MMM dd, yyyy")
                            : CalculateCheckoutDate(r, checkInDate);

                        dgv.Rows.Add(
                            r["Guest_Name"]?.ToString(),
                            r["RoomNumber"]?.ToString(),
                            checkInDate.ToString("MMM dd, yyyy"),
                            checkOutDate,
                            r["Status"]?.ToString()
                        );
                    }
                }
                else
                {
                    dgv.Rows.Add("No active bookings", "-", "-", "-", "-");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bookings: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void DgvBookings_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            DataGridView dgv = sender as DataGridView;
            if (dgv != null && e.ColumnIndex == dgv.Columns["Status"].Index && e.Value != null)
            {
                string status = e.Value.ToString();
                switch (status)
                {
                    case "Confirmed":
                        e.CellStyle.BackColor = Color.FromArgb(46, 204, 113);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    case "Pending":
                        e.CellStyle.BackColor = Color.FromArgb(241, 196, 15);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    case "Cancelled":
                        e.CellStyle.BackColor = Color.FromArgb(231, 76, 60);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    case "Booked":
                        e.CellStyle.BackColor = Color.FromArgb(52, 152, 219);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    case "CheckedIn":
                        e.CellStyle.BackColor = Color.FromArgb(155, 89, 182);
                        e.CellStyle.ForeColor = Color.White;
                        break;
                    default:
                        e.CellStyle.BackColor = Color.Gray;
                        e.CellStyle.ForeColor = Color.White;
                        break;
                }
            }
        }

        private string CalculateCheckoutDate(DataRow booking, DateTime checkInDate)
        {
            try
            {
                if (booking.Table.Columns.Contains("RoomRate") && booking["RoomRate"] != DBNull.Value)
                {
                    decimal roomRate = Convert.ToDecimal(booking["RoomRate"]);

                    if (roomRate == 200) return checkInDate.AddHours(1).ToString("MMM dd, hh:mm tt");
                    else if (roomRate == 400) return checkInDate.AddHours(2).ToString("MMM dd, hh:mm tt");
                    else if (roomRate == 600) return checkInDate.AddHours(3).ToString("MMM dd, hh:mm tt");
                    else if (roomRate == 1000) return checkInDate.AddHours(6).ToString("MMM dd, hh:mm tt");
                    else if (roomRate == 1500) return checkInDate.AddHours(12).ToString("MMM dd, hh:mm tt");
                    else if (roomRate == 1200) return checkInDate.AddDays(1).ToString("MMM dd, yyyy");
                    else if (roomRate == 2400) return checkInDate.AddDays(2).ToString("MMM dd, yyyy");
                    else if (roomRate == 3600) return checkInDate.AddDays(3).ToString("MMM dd, yyyy");
                }

                return checkInDate.AddDays(1).ToString("MMM dd, yyyy");
            }
            catch
            {
                return "TBD";
            }
        }

        private Label CreateKPICardAndReturnValueLabel(FlowLayoutPanel parent, string title, string value, Color accentColor, int cardWidth)
        {
            Panel card = new Panel
            {
                Size = new Size(cardWidth, 140),
                BackColor = Color.White,
                Margin = new Padding(8),
                BorderStyle = BorderStyle.FixedSingle
            };

            Panel accent = new Panel
            {
                Size = new Size(6, 140),
                Dock = DockStyle.Left,
                BackColor = accentColor
            };
            card.Controls.Add(accent);

            Label lblTitle = new Label
            {
                Text = title,
                Font = new Font("Segoe UI", 10F, FontStyle.Regular),
                ForeColor = Color.Gray,
                Location = new Point(18, 16),
                AutoSize = true
            };
            card.Controls.Add(lblTitle);

            Label lblValue = new Label
            {
                Text = value,
                Font = new Font("Segoe UI", 20F, FontStyle.Bold),
                ForeColor = accentColor,
                Location = new Point(18, 48),
                AutoSize = true
            };
            card.Controls.Add(lblValue);

            parent.Controls.Add(card);
            return lblValue;
        }

        private void LoadKPIValues()
        {
            try
            {
                DbConnection db = new DbConnection();
                var culture = new CultureInfo("en-PH");

                lblGrossToday.Text = db.GetGrossIncomeToday().ToString("C", culture);
                lblWeeklyIncome.Text = db.GetWeeklyGrossIncome().ToString("C", culture);
                lblOccupancy.Text = (db.GetOccupancyRate() / 100).ToString("P2");
            }
            catch { }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (panelTransactionsSubmenu == null)
            {
                CreateTransactionsSubmenu();
            }

            if (panelTransactionsSubmenu.Visible && panelTransactionsSubmenu.Height > 0)
            {
                isExpanding = false;
                submenuTimer.Start();
            }
            else
            {
                panelTransactionsSubmenu.Visible = true;
                isExpanding = true;
                submenuTimer.Start();
            }
        }

        private void button2_Click(object sender, EventArgs e) => LoadFormInPanel(new GuestManagement());
        private void button3_Click(object sender, EventArgs e) => LoadFormInPanel(new BILLING());
        private void button4_Click(object sender, EventArgs e) => MessageBox.Show("Button 4 clicked - Example: Open Settings");

        private void button5_Click_1(object sender, EventArgs e) => ShowDashboardOverview();
        private void button5_Click(object sender, EventArgs e) => LoadFormInPanel(new ROOM());

        private void button11_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void button20_Click(object sender, EventArgs e) => LoadFormInPanel(new VIEWCUSTOMERFEEDBACK());

        private void buttonReport_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            panel2.AutoScroll = true;

            REPORT reportForm = new REPORT();
            reportForm.TopLevel = false;
            reportForm.FormBorderStyle = FormBorderStyle.None;

            panel2.Controls.Add(reportForm);
            reportForm.Show();
        }

        private void CreateTransactionsSubmenu()
        {
            panelTransactionsSubmenu = new Panel
            {
                Dock = DockStyle.Top,
                BackColor = Color.FromArgb(35, 50, 65),
                Visible = false,
                Height = 0
            };

            btnAmenities = CreateSubmenuButton("Amenities", btnAmenities_Click);
            btnCheckIn = CreateSubmenuButton("Check-In", btnCheckIn_Click);
            btnInHouse = CreateSubmenuButton("In House", btnInHouse_Click);
            btnGuestManagement = CreateSubmenuButton("Guest Management", btnGuestManagement_Click);
            btnUserAdd = CreateSubmenuButton("User Add", btnUserAdd_Click);
            btnRoom = CreateSubmenuButton("Room", btnRoom_Click);

            panelTransactionsSubmenu.Controls.Add(btnRoom);
            panelTransactionsSubmenu.Controls.Add(btnUserAdd);
            panelTransactionsSubmenu.Controls.Add(btnGuestManagement);
            panelTransactionsSubmenu.Controls.Add(btnInHouse);
            panelTransactionsSubmenu.Controls.Add(btnCheckIn);
            panelTransactionsSubmenu.Controls.Add(btnAmenities);

            splitContainer1.Panel1.Controls.Add(panelTransactionsSubmenu);
            int button1Index = splitContainer1.Panel1.Controls.GetChildIndex(button1);
            splitContainer1.Panel1.Controls.SetChildIndex(panelTransactionsSubmenu, button1Index);

            submenuTimer = new System.Windows.Forms.Timer { Interval = 10 };
            submenuTimer.Tick += SubmenuTimer_Tick;

            if (userRole == "Employee" && btnUserAdd != null)
            {
                btnUserAdd.Visible = false;
            }
        }

        private void SubmenuTimer_Tick(object sender, EventArgs e)
        {
            if (isExpanding)
            {
                if (panelTransactionsSubmenu.Height < SUBMENU_HEIGHT)
                {
                    panelTransactionsSubmenu.Height += ANIMATION_STEP;
                    if (panelTransactionsSubmenu.Height >= SUBMENU_HEIGHT)
                    {
                        panelTransactionsSubmenu.Height = SUBMENU_HEIGHT;
                        submenuTimer.Stop();
                    }
                }
            }
            else
            {
                if (panelTransactionsSubmenu.Height > 0)
                {
                    panelTransactionsSubmenu.Height -= ANIMATION_STEP;
                    if (panelTransactionsSubmenu.Height <= 0)
                    {
                        panelTransactionsSubmenu.Height = 0;
                        panelTransactionsSubmenu.Visible = false;
                        submenuTimer.Stop();
                    }
                }
            }
        }

        private void Button_MouseDown(object sender, MouseEventArgs e)
        {
            Button clickedButton = sender as Button;

            if (clickedButton == buttonLogout)
                return;

            button5.BackColor = Color.FromArgb(44, 62, 80);
            button1.BackColor = Color.FromArgb(44, 62, 80);
            button2.BackColor = Color.FromArgb(44, 62, 80);
            button3.BackColor = Color.FromArgb(44, 62, 80);
            button4.BackColor = Color.FromArgb(44, 62, 80);
            button20.BackColor = Color.FromArgb(44, 62, 80);
            buttonInventory.BackColor = Color.FromArgb(44, 62, 80);

            clickedButton.BackColor = Color.FromArgb(52, 152, 219);
        }

        private void Dashboard_Load(object sender, EventArgs e)
        {
            button5.BackColor = Color.FromArgb(52, 152, 219);
        }

        private Button CreateSubmenuButton(string text, EventHandler clickHandler)
        {
            Button btn = new Button
            {
                Dock = DockStyle.Top,
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.FromArgb(35, 50, 65),
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(50, 0, 0, 0),
                Height = 50,
                Text = text
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(41, 128, 185);
            btn.Click += clickHandler;
            return btn;
        }

        private void buttonInventory_Click(object sender, EventArgs e)
        {
            panel2.Controls.Clear();
            Inventory inventoryForm = new Inventory();
            inventoryForm.TopLevel = false;
            inventoryForm.FormBorderStyle = FormBorderStyle.None;
            inventoryForm.Dock = DockStyle.Fill;
            panel2.Controls.Add(inventoryForm);
            inventoryForm.Show();
        }

        private void buttonLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Are you sure you want to log out?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                if (refreshTimer != null)
                {
                    refreshTimer.Stop();
                    refreshTimer.Dispose();
                }

                Form1 loginForm = new Form1();
                loginForm.Show();
                this.Close();
            }
        }

        private void btnAmenities_Click(object sender, EventArgs e) => LoadFormInPanel(new AMENTIES());
        private void btnCheckIn_Click(object sender, EventArgs e) => LoadFormInPanel(new CHECK_IN());
        private void btnInHouse_Click(object sender, EventArgs e) => LoadFormInPanel(new CHECKED_INN());
        private void btnGuestManagement_Click(object sender, EventArgs e) => LoadFormInPanel(new GuestManagement());
        private void btnUserAdd_Click(object sender, EventArgs e) => LoadFormInPanel(new USERADD());
        private void btnRoom_Click(object sender, EventArgs e) => LoadFormInPanel(new ROOM());
        private void btnBooking_Click(object sender, EventArgs e) => LoadFormInPanel(new BOOKINGTRANSACTION());

        private void splitContainer1_Panel1_Paint(object sender, PaintEventArgs e) { }
        private void label1_Click(object sender, EventArgs e) { }
        private void label10_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void textBox2_TextChanged(object sender, EventArgs e) { }

        private void button19_Click(object sender, EventArgs e)
        {

        }

        private void button6_Click(object sender, EventArgs e)
        {
            LoadFormInPanel(new ARCHIVE());
        }

        private void button7_Click(object sender, EventArgs e)
        {
            RoomMaintenance maintenanceForm = new RoomMaintenance();
            maintenanceForm.ShowDialog();
        }
    }
}