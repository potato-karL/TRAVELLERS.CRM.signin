using System;
using System.Data;
using System.Drawing;
using System.Net.NetworkInformation;
using System.Windows.Forms;
using System.Data;
using System.Data.SqlClient;


namespace signin
{
    public partial class CHECKED_INN : Form
    {
        private DataTable allGuestsData; // Store all guests for filtering

        public CHECKED_INN()
        {
            InitializeComponent();
            SetupEventHandlers();
            LoadCheckedInGuests();
        }

        private void SetupEventHandlers()
        {
            // Connect the refresh button click event
            refreshButton.Click += (s, e) => LoadCheckedInGuests();

            // Add search functionality - textBox2 is the search textbox
            textBox2.TextChanged += SearchTextBox_TextChanged;
            textBox2.KeyPress += SearchTextBox_KeyPress;
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            // Perform search as user types
            PerformSearch();
        }

        private void SearchTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            // Trigger search when Enter key is pressed
            if (e.KeyChar == (char)Keys.Enter)
            {
                e.Handled = true;
                PerformSearch();
            }
        }

        private void PerformSearch()
        {
            string searchTerm = textBox2.Text.Trim();

            if (string.IsNullOrEmpty(searchTerm))
            {
                // If search is empty, show all guests
                DisplayAllGuests();
                return;
            }

            try
            {
                // Clear existing cards
                cardContainer.Controls.Clear();

                if (allGuestsData == null || allGuestsData.Rows.Count == 0)
                {
                    LoadCheckedInGuests();
                    return;
                }

                // Filter the data based on search term
                DataRow[] filteredRows = allGuestsData.Select(
                    $"[Guest Name] LIKE '%{searchTerm.Replace("'", "''")}%' OR " +
                    $"[Room] LIKE '%{searchTerm.Replace("'", "''")}%' OR " +
                    $"CONVERT([ID], 'System.String') LIKE '%{searchTerm.Replace("'", "''")}%'"
                );

                if (filteredRows.Length > 0)
                {
                    int yPosition = 10;

                    foreach (DataRow row in filteredRows)
                    {
                        Panel card = CreateGuestCard(row);
                        card.Location = new Point(10, yPosition);
                        cardContainer.Controls.Add(card);
                        yPosition += card.Height + 10;
                    }

                    this.Text = $"CHECKED-IN / IN HOUSE GUESTS - {filteredRows.Length} guests found";
                    totalGuestsLabel.Text = $"Total Guests: {filteredRows.Length}";
                }
                else
                {
                    // Show no results message
                    Label noResultsLabel = new Label
                    {
                        Text = $"No guests found matching '{searchTerm}'",
                        Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Size = new Size(400, 50),
                        Location = new Point(50, 50),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    cardContainer.Controls.Add(noResultsLabel);

                    this.Text = "CHECKED-IN / IN HOUSE GUESTS - No results";
                    totalGuestsLabel.Text = "Total Guests: 0";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error searching guests: {ex.Message}", "Search Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                DisplayAllGuests(); // Show all guests on error
            }
        }

        private void DisplayAllGuests()
        {
            try
            {
                // Clear existing cards
                cardContainer.Controls.Clear();

                if (allGuestsData == null || allGuestsData.Rows.Count == 0)
                {
                    // Show empty state
                    Label emptyLabel = new Label
                    {
                        Text = "No guests currently checked in",
                        Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Size = new Size(300, 50),
                        Location = new Point(50, 50),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    cardContainer.Controls.Add(emptyLabel);

                    this.Text = "CHECKED-IN / IN HOUSE GUESTS";
                    totalGuestsLabel.Text = "Total Guests: 0";
                    return;
                }

                int yPosition = 10;

                foreach (DataRow row in allGuestsData.Rows)
                {
                    Panel card = CreateGuestCard(row);
                    card.Location = new Point(10, yPosition);
                    cardContainer.Controls.Add(card);
                    yPosition += card.Height + 10;
                }

                this.Text = $"CHECKED-IN / IN HOUSE GUESTS - {allGuestsData.Rows.Count} guests";
                totalGuestsLabel.Text = $"Total Guests: {allGuestsData.Rows.Count}";
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error displaying guests: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private Panel CreateGuestCard(DataRow row)
        {
            // Main card panel
            Panel card = new Panel
            {
                Size = new Size(cardContainer.Width - 40, 120),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Margin = new Padding(0, 0, 0, 10)
            };

            // Top section with booking info
            Panel topSection = new Panel
            {
                Size = new Size(card.Width - 2, 60),
                Location = new Point(0, 0),
                BackColor = Color.WhiteSmoke
            };

            // Booking ID
            Label bookingIdLabel = new Label
            {
                Text = $"Booking ID: {row["ID"]}",
                Location = new Point(15, 10),
                Size = new Size(150, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            // Room
            Label roomLabel = new Label
            {
                Text = $"Room: {row["Room"]}",
                Location = new Point(200, 10),
                Size = new Size(120, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            // Rate
            Label rateLabel = new Label
            {
                Text = $"Rate: {row["Hourly Rate"]}",
                Location = new Point(350, 10),
                Size = new Size(200, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                ForeColor = Color.Black
            };

            // Guest name
            Label guestLabel = new Label
            {
                Text = $"Guest: {row["Guest Name"]}",
                Location = new Point(15, 35),
                Size = new Size(400, 20),
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                ForeColor = Color.DimGray
            };

            topSection.Controls.Add(bookingIdLabel);
            topSection.Controls.Add(roomLabel);
            topSection.Controls.Add(rateLabel);
            topSection.Controls.Add(guestLabel);

            // Separator line
            Panel separator = new Panel
            {
                Size = new Size(card.Width - 2, 2),
                Location = new Point(0, 60),
                BackColor = Color.LightGray
            };

            // Bottom section with buttons
            Panel bottomSection = new Panel
            {
                Size = new Size(card.Width - 2, 58),
                Location = new Point(0, 62),
                BackColor = Color.White
            };

            // Check Out button
            Button checkOutBtn = new Button
            {
                Text = "Check Out",
                Size = new Size(100, 30),
                Location = new Point(15, 15),
                BackColor = Color.Tomato,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Tag = row // Store the data row for later use
            };
            checkOutBtn.FlatAppearance.BorderSize = 0;
            checkOutBtn.Click += CheckOutButton_Click;

            // Add Charge button
            Button addChargeBtn = new Button
            {
                Text = "Add Charge",
                Size = new Size(100, 30),
                Location = new Point(130, 15),
                BackColor = Color.Orange,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9F, FontStyle.Regular),
                Tag = row // Store the data row for later use
            };
            addChargeBtn.FlatAppearance.BorderSize = 0;
            addChargeBtn.Click += AddChargeButton_Click;

            bottomSection.Controls.Add(checkOutBtn);
            bottomSection.Controls.Add(addChargeBtn);

            // Add all sections to card
            card.Controls.Add(topSection);
            card.Controls.Add(separator);
            card.Controls.Add(bottomSection);

            return card;
        }

        private void CheckOutButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            DataRow row = btn?.Tag as DataRow;

            if (row != null)
            {
                try
                {
                    // Extract data from the clicked guest card
                    string bookingId = row["ID"].ToString();
                    string guestName = row["Guest Name"].ToString();
                    string roomNumber = row["Room"].ToString();
                    string hourlyRate = row["Hourly Rate"].ToString();

                    // Get additional check-in details from database
                    DbConnection db = new DbConnection();
                    DataTable guestDetails = db.GetGuestDetailsByName(guestName);

                    string checkInTime = "";

                    if (guestDetails.Rows.Count > 0)
                    {
                        DataRow detailRow = guestDetails.Rows[0];

                        if (detailRow["CheckInDate"] != DBNull.Value && detailRow["CheckInTime"] != DBNull.Value)
                        {
                            DateTime checkInDate = Convert.ToDateTime(detailRow["CheckInDate"]);

                            if (detailRow["CheckInTime"] is TimeSpan timeSpan)
                            {
                                checkInTime = $"{checkInDate:dd/MM/yyyy} {timeSpan:hh\\:mm}";
                            }
                            else if (detailRow["CheckInTime"] is DateTime timeAsDateTime)
                            {
                                checkInTime = $"{checkInDate:dd/MM/yyyy} {timeAsDateTime:HH:mm}";
                            }
                            else
                            {
                                try
                                {
                                    DateTime convertedTime = Convert.ToDateTime(detailRow["CheckInTime"]);
                                    checkInTime = $"{checkInDate:dd/MM/yyyy} {convertedTime:HH:mm}";
                                }
                                catch
                                {
                                    checkInTime = $"{checkInDate:dd/MM/yyyy} 00:00";
                                }
                            }
                        }
                    }
                    else
                    {
                        // If no detailed check-in time found, use current date/time as fallback
                        checkInTime = DateTime.Now.ToString("dd/MM/yyyy HH:mm");
                    }

                    // Extract data from the clicked guest card again
                    bookingId = row["ID"].ToString();
                    guestName = row["Guest Name"].ToString();
                    roomNumber = row["Room"].ToString();

                    string rawRate = row["Hourly Rate"].ToString(); // Example rawRate = "6 Hours - ₱1000"

                    // Split into duration and price
                    string[] parts = rawRate.Split('-');
                    string duration = parts[0].Trim(); // "6 Hours"

                    // Clean numeric value for hourlyRate
                    hourlyRate = System.Text.RegularExpressions.Regex.Replace(parts[1], @"[^\d]", ""); // "1000"

                    // Create BILLING form
                    BILLING billingForm = new BILLING(guestName, bookingId, roomNumber, checkInTime, hourlyRate);

                    // Show the billing form
                    billingForm.ShowDialog();

                    // After billing is done, refresh the guest list
                    DbConnection dbConn = new DbConnection();
                    dbConn.UpdateRoomStatus(roomNumber, "Available");

                    // Refresh the guest list after billing form closes
                    LoadCheckedInGuests();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        $"Error loading guest details for billing: {ex.Message}",
                        "Error",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error
                    );

                    // Show billing form without pre-filled data as fallback
                    BILLING billingForm = new BILLING();
                    billingForm.ShowDialog();
                    LoadCheckedInGuests();
                }
            }
        }

        private void AddChargeButton_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            DataRow row = btn?.Tag as DataRow;

            if (row != null)
            {
                try
                {
                    // Extract guest information from the clicked card
                    string guestName = row["Guest Name"].ToString();
                    string roomNumber = row["Room"].ToString();
                    string checkInId = row["ID"].ToString();

                    // Open AMENITIES form with guest information
                    AMENTIES amenitiesForm = new AMENTIES(guestName, roomNumber, checkInId);
                    DialogResult result = amenitiesForm.ShowDialog();

                    // Reload the checked-in guests after adding charges
                    if (result == DialogResult.OK)
                    {
                        LoadCheckedInGuests();
                        MessageBox.Show($"Charge successfully added to {guestName}'s account!", "Success",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error opening amenities form: {ex.Message}", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        public void LoadCheckedInGuests()
        {
            try
            {
                // Clear search textbox
                if (textBox2 != null)
                {
                    textBox2.Clear();
                }

                // Clear existing cards
                cardContainer.Controls.Clear();

                DbConnection db = new DbConnection();
                DataTable dt = db.GetCheckedInGuests();

                // Store the data for searching
                allGuestsData = dt;

                if (dt != null && dt.Rows.Count > 0)
                {
                    int yPosition = 10;

                    foreach (DataRow row in dt.Rows)
                    {
                        Panel card = CreateGuestCard(row);
                        card.Location = new Point(10, yPosition);
                        cardContainer.Controls.Add(card);
                        yPosition += card.Height + 10;
                    }

                    this.Text = $"CHECKED-IN / IN HOUSE GUESTS - {dt.Rows.Count} guests";
                    totalGuestsLabel.Text = $"Total Guests: {dt.Rows.Count}";
                }
                else
                {
                    // Show empty state
                    Label emptyLabel = new Label
                    {
                        Text = "No guests currently checked in",
                        Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                        ForeColor = Color.Gray,
                        Size = new Size(300, 50),
                        Location = new Point(50, 50),
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    cardContainer.Controls.Add(emptyLabel);

                    this.Text = "CHECKED-IN / IN HOUSE GUESTS";
                    totalGuestsLabel.Text = "Total Guests: 0";
                }

                // Handle resize for responsive design
                cardContainer.Resize += (s, e) =>
                {
                    foreach (Control control in cardContainer.Controls)
                    {
                        if (control is Panel card && card.Tag == null) // Don't resize the empty label
                        {
                            card.Width = cardContainer.Width - 40;
                        }
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading checked-in guests: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);

                // Clear the container on error
                cardContainer.Controls.Clear();

                // Show error message in the container
                Label errorLabel = new Label
                {
                    Text = "Error loading guest data. Please try again.",
                    Font = new Font("Segoe UI", 12F, FontStyle.Italic),
                    ForeColor = Color.Red,
                    Size = new Size(400, 50),
                    Location = new Point(50, 50),
                    TextAlign = ContentAlignment.MiddleCenter
                };
                cardContainer.Controls.Add(errorLabel);

                this.Text = "CHECKED-IN / IN HOUSE GUESTS - Error";
                totalGuestsLabel.Text = "Total Guests: Error";
            }
        }

        private void CHECKED_INN_Load(object sender, EventArgs e)
        {
            LoadCheckedInGuests();
        }

        private void panelBookings_Paint(object sender, PaintEventArgs e) { }

        private void CHECKED_INN_Load_1(object sender, EventArgs e)
        {
            LoadCheckedInGuests();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void cardContainer_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}