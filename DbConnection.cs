using Microsoft.Data.SqlClient;

using System;

using System.Data;

using System.Data.Common;

using System.Security.Cryptography;

using System.Text;



namespace signin

{

    public class DbConnection

    {

        private const string V = @"SELECT Role, Guest_ID, Password FROM [USERS] WHERE [EmailAddress] = @Email";



        private readonly string connectionString =

          "Data Source=db30459.public.databaseasp.net;Initial Catalog=db30459;User ID=db30459;Password=Xy7=+Pr9z!8T;Encrypt=True;TrustServerCertificate=True;MultipleActiveResultSets=False;";



        private SqlConnection connection;
        private SqlConnection conn;

        public DbConnection()

        {

            connection = new SqlConnection(connectionString);

        }



        // Open connection

        public void Open()

        {

            if (connection.State == ConnectionState.Closed)

                connection.Open();

        }



        // Close connection

        public void Close()

        {

            if (connection.State == ConnectionState.Open)

                connection.Close();

        }



        // Hash password with SHA256

        // ✅ Unified password hashing (SHA256 → Base64)

        private string HashPassword(string password)

        {

            using (var sha256 = SHA256.Create())

            {

                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));

                return Convert.ToBase64String(bytes);

            }

        }
        public string GetRoomStatus(string roomNumber)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Status FROM Rooms WHERE RoomNumber = @RoomNumber";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);

                conn.Open();
                object result = cmd.ExecuteScalar();
                return result?.ToString() ?? "Unknown";
            }
        }

        public bool ArchiveBooking(string confirmationNo)
        {
            if (string.IsNullOrWhiteSpace(confirmationNo))
            {
                MessageBox.Show("Invalid Confirmation Number.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;TrustServerCertificate=True"))
                using (SqlCommand cmd = new SqlCommand("UPDATE Bookings SET Status = 'Archived' WHERE ConfirmationNo = @ConfirmationNo", con))
                {
                    cmd.Parameters.AddWithValue("@ConfirmationNo", confirmationNo);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                        return true;
                    else
                    {
                        MessageBox.Show("No booking found with that confirmation number.", "Archive Failed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error archiving booking: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return false;
            }
        }



        // ✅ Validate login for USERS

        public bool ValidateLogin(string email, string password)

        {

            try

            {

                Open();

                string query = @"SELECT COUNT(*) 

               FROM [USERS] 

               WHERE [EmailAddress] = @EmailAddress 

                AND [Password] = @Password";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@EmailAddress", email);

                    cmd.Parameters.AddWithValue("@Password", HashPassword(password));



                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;

                }

            }

            finally

            {

                Close();

            }

        }



        // ✅ Register new user or guest

        public bool RegisterUser(string fullName, string email, string phone,

                     string role, string username, string password)

        {

            try

            {

                Open();



                string query;



                if (role.Equals("guest", StringComparison.OrdinalIgnoreCase))

                {

                    query = @"INSERT INTO [Guests] 

             ([Guest_Name], [Contact], [Email], [Username], [Password]) 

             VALUES (@FullName, @Phone, @Email, @Username, @Password)";

                }

                else

                {

                    query = @"INSERT INTO [USERS] 

             ([FullName], [EmailAddress], [PhoneNumber], [Role], [Username], [Password]) 

             VALUES (@FullName, @Email, @Phone, @Role, @Username, @Password)";

                }



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@FullName", fullName);

                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.Parameters.AddWithValue("@Phone", phone);

                    cmd.Parameters.AddWithValue("@Username", username);

                    cmd.Parameters.AddWithValue("@Password", HashPassword(password));



                    if (!role.Equals("guest", StringComparison.OrdinalIgnoreCase))

                    {

                        cmd.Parameters.AddWithValue("@Role", role);

                    }



                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception("Database Insert Error: " + ex.Message, ex);

            }

            finally

            {

                Close();

            }

        }



        public bool RegisterEmployee(string fullName, string email, string phone, string role, string username, string password)

        {

            try

            {

                using (SqlConnection conn = new SqlConnection(connectionString))

                {

                    conn.Open();

                    string query = @"INSERT INTO Employees (FullName, EmailAddress, PhoneNumber, Role, Username, Password)

               VALUES (@FullName, @Email, @Phone, @Role, @Username, @Password)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))

                    {

                        cmd.Parameters.AddWithValue("@FullName", fullName);

                        cmd.Parameters.AddWithValue("@Email", email);

                        cmd.Parameters.AddWithValue("@Phone", phone);

                        cmd.Parameters.AddWithValue("@Role", role);

                        cmd.Parameters.AddWithValue("@Username", username);

                        cmd.Parameters.AddWithValue("@Password", password);



                        int rows = cmd.ExecuteNonQuery();

                        return rows > 0;

                    }

                }

            }

            catch

            {

                return false; // error inserting employee

            }

        }







        // ✅ Authenticate: check USERS first, then Guests

        public (bool success, string role, int? guestId) AuthenticateUser(string email, string password)

        {

            try

            {

                Open();



                // Try with hashed password first (more secure)

                string hashedPassword = HashPassword(password);



                // 1. Check USERS table with HASHED password

                string userQuery = @"SELECT Role, Guest_ID FROM USERS 

              WHERE EmailAddress = @Email AND Password = @Password";



                using (SqlCommand cmd = new SqlCommand(userQuery, connection))

                {

                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.Parameters.AddWithValue("@Password", hashedPassword);



                    using (SqlDataReader reader = cmd.ExecuteReader())

                    {

                        if (reader.Read())

                        {

                            string role = reader["Role"].ToString();

                            object guestIdObj = reader["Guest_ID"];

                            int? guestId = guestIdObj != DBNull.Value ? Convert.ToInt32(guestIdObj) : (int?)null;

                            return (true, role, guestId);

                        }

                    }

                }



                // 2. If hashed didn't work, try PLAIN TEXT password (for backward compatibility)

                using (SqlCommand cmd = new SqlCommand(userQuery, connection))

                {

                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.Parameters.AddWithValue("@Password", password); // Plain text



                    using (SqlDataReader reader = cmd.ExecuteReader())

                    {

                        if (reader.Read())

                        {

                            string role = reader["Role"].ToString();

                            object guestIdObj = reader["Guest_ID"];

                            int? guestId = guestIdObj != DBNull.Value ? Convert.ToInt32(guestIdObj) : (int?)null;

                            return (true, role, guestId);

                        }

                    }

                }



                // 3. Check Guests table with HASHED password

                string guestQuery = @"SELECT Guest_ID FROM Guests 

               WHERE Email = @Email AND Password = @Password";



                using (SqlCommand cmd = new SqlCommand(guestQuery, connection))

                {

                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.Parameters.AddWithValue("@Password", hashedPassword);



                    object result = cmd.ExecuteScalar();

                    if (result != null)

                    {

                        int guestId = Convert.ToInt32(result);

                        return (true, "Guest", guestId);

                    }

                }



                // 4. Check Guests table with PLAIN TEXT password

                using (SqlCommand cmd = new SqlCommand(guestQuery, connection))

                {

                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.Parameters.AddWithValue("@Password", password); // Plain text



                    object result = cmd.ExecuteScalar();

                    if (result != null)

                    {

                        int guestId = Convert.ToInt32(result);

                        return (true, "Guest", guestId);

                    }

                }



                // 5. Login failed

                return (false, null, null);

            }

            finally

            {

                Close();

            }

        }



        // ✅ Register guest directly
        public bool RestoreBooking(string confirmationNo)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connectionString))
                using (SqlCommand cmd = new SqlCommand(
                    "UPDATE Bookings SET Status = 'Booked' WHERE ConfirmationNo = @ConfirmationNo", con))
                {
                    cmd.Parameters.AddWithValue("@ConfirmationNo", confirmationNo);

                    con.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error restoring booking: " + ex.Message);
                return false;
            }
        }

        public bool RegisterGuest(string fullName, string contact, string email, string username, string password)

        {

            try

            {

                Open();

                string query = @"INSERT INTO [Guests] 

               (Guest_Name, Contact, Email, Username, Password)

               VALUES (@Name, @Contact, @Email, @Username, @Password)";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@Name", fullName);

                    cmd.Parameters.AddWithValue("@Contact", contact);

                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.Parameters.AddWithValue("@Username", username);

                    cmd.Parameters.AddWithValue("@Password", HashPassword(password));



                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            finally

            {

                Close();

            }

        }



        // ✅ Validate guest login (by Username)

        public bool ValidateGuestLogin(string username, string password)

        {

            try

            {

                Open();

                string query = @"SELECT COUNT(*) 

               FROM Guests 

               WHERE Username = @Username 

                AND Password = @Password";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@Username", username);

                    cmd.Parameters.AddWithValue("@Password", HashPassword(password));



                    int count = (int)cmd.ExecuteScalar();

                    return count > 0;

                }

            }

            finally

            {

                Close();

            }

        }





        // Display guestmanagement

        public DataTable GetGuestManagementData()
        {
            var dt = new DataTable();
            try
            {
                Open();
                string query = @"
SELECT 
    g.Guest_ID,
    g.Guest_Name,
    g.Contact,
    b.Status AS BookingStatus,
    c.CheckInDate
FROM Guests g
LEFT JOIN Bookings b ON g.Guest_Name = b.Guest_Name
LEFT JOIN Check_In c ON g.Guest_ID = c.GuestID";
                using (var cmd = new SqlCommand(query, connection))
                using (var da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            finally
            {
                Close();
            }
            return dt;
        }



   


        // 

        public DataRow GetGuestById(int guestId)

        {

            Open();

            string query = "SELECT Guest_Name, Contact FROM Guests WHERE Guest_ID = @GuestID";



            using (SqlDataAdapter da = new SqlDataAdapter(query, connection))

            {

                da.SelectCommand.Parameters.AddWithValue("@GuestID", guestId);

                DataTable dt = new DataTable();

                da.Fill(dt);



                if (dt.Rows.Count > 0)

                    return dt.Rows[0];

            }



            Close();

            return null;

        }





        // ✅ Get all Check-In records

        public DataTable GetAllCheckIns()

        {

            using (SqlConnection conn = new SqlConnection(connectionString))

            using (SqlCommand cmd = new SqlCommand(

              @"SELECT 

  CheckIn_ID,

  ConfirmationNo,

  ContactNo,

  RoomNumber,

  CheckInDate,

  Status,

  CheckInTime,

  CheckOutDate,

  GuestID,

  Guest_Name,

  HourlyRate,

  BookingID

FROM Check_In

ORDER BY CheckInDate DESC", conn))

            {

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;

            }

        }





        // SAVE CHECK IN TO DB

        // Save Check-In



        public bool SaveCheckIn(string confirmationNo, string guestName, string contactNo, string room,

                     DateTime checkInDate, DateTime checkInTime,

                     int bookingId, string hourlyRate, string status)

        {

            try

            {

                Open();

                string query = @"

          INSERT INTO Check_In 

          (ConfirmationNo, Guest_Name, ContactNo, RoomNumber, CheckInDate, CheckInTime, BookingID, HourlyRate, Status) 

          VALUES 

          (@ConfirmationNo, @GuestName, @ContactNo, @RoomNumber, @CheckInDate, @CheckInTime, @BookingID, @HourlyRate, @Status)";

                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@ConfirmationNo", confirmationNo);

                    cmd.Parameters.AddWithValue("@GuestName", guestName);

                    cmd.Parameters.AddWithValue("@ContactNo", contactNo);

                    cmd.Parameters.AddWithValue("@RoomNumber", room);

                    cmd.Parameters.AddWithValue("@CheckInDate", checkInDate.Date);

                    cmd.Parameters.AddWithValue("@CheckInTime", checkInTime.TimeOfDay);

                    cmd.Parameters.AddWithValue("@BookingID", bookingId);

                    cmd.Parameters.AddWithValue("@HourlyRate", hourlyRate);

                    cmd.Parameters.AddWithValue("@Status", status);

                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("SaveCheckIn Error: " + ex.Message); return false; }

            finally { Close(); }

        }





        // Add this method to your DbConnection class

        // ✅ CORRECTED METHOD - Add this to your DbConnection.cs

        public DataRow GetGuestLatestBooking(string guestName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
        SELECT TOP 1
            BookingID,
            ISNULL(ConfirmationNo, '') AS ConfirmationNo,
            Guest_Name,
            ISNULL(ContactNo, '') AS ContactNo,
            ISNULL(RoomNumber, '') AS RoomNumber,
            ISNULL(RoomRate, '') AS RoomRate,
            CheckInDate,
            ISNULL(CheckInTime, '') AS CheckInTime,
            Status,
            ISNULL(NumberOfGuests, 0) AS NumberOfGuests,
            ISNULL(SpecialRequests, '') AS SpecialRequests
        FROM Bookings
        WHERE Guest_Name = @Guest_Name
          AND Status = 'Booked'
        ORDER BY CheckInDate DESC", conn))
            {
                cmd.Parameters.AddWithValue("@Guest_Name", guestName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }



        // Update Booking Status





        // ✅ Get all checked-in bookings

        public DataTable GetCheckedInGuests()

        {

            DataTable dt = new DataTable();

            try

            {

                Open();

                // THIS IS THE FIX: Using CheckIn_ID with an underscore

                string query = @"

          SELECT 

            CheckIn_ID AS ID, 

            Guest_Name AS [Guest Name], 

            RoomNumber AS Room,

            HourlyRate AS [Hourly Rate]

          FROM 

            Check_In

          WHERE

            Status = 'CheckedIn'

          ORDER BY

            CheckIn_ID DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))

                {

                    adapter.Fill(dt);

                }

            }

            finally { Close(); }

            return dt;

        }









        // Helper to get next CheckIn_ID

        private int GetNextCheckInId()

        {

            string query = "SELECT ISNULL(MAX(CheckIn_ID), 0) + 1 FROM [Check_In]";

            using (SqlCommand cmd = new SqlCommand(query, connection))

            {

                return Convert.ToInt32(cmd.ExecuteScalar());

            }

        }



        //Display the booking with checkin button and the check in

        // Add this method to your DbConnection.cs file





        // Add any other methods your other forms might need below



        public SqlConnection GetConnection()

        {

            return new SqlConnection(connectionString);

        }



        // ✅ NEW SaveBooking method specifically for Bookings table (separate from Check_In)

        public bool SaveBooking(

              string confirmationNo,

              string guestName,

              string contactNo,

              string selectedRoom,

              DateTime checkInDate,

              string checkInTime,

              string status,

              decimal roomRate,

              int? guestId,         // 🔹 now supported

              out string errorMessage)

        {

            errorMessage = "";



            try

            {

                using (SqlConnection conn = GetConnection())

                {

                    conn.Open();

                    string query = @"INSERT INTO Bookings 

        (ConfirmationNo, Guest_Name, ContactNo, RoomNumber, CheckInDate, CheckInTime, Status, RoomRate, Guest_ID) 

        VALUES (@ConfirmationNo, @GuestName, @ContactNo, @RoomNumber, @CheckInDate, @CheckInTime, @Status, @RoomRate, @GuestId)";



                    SqlCommand cmd = new SqlCommand(query, conn);

                    cmd.Parameters.AddWithValue("@ConfirmationNo", confirmationNo);

                    cmd.Parameters.AddWithValue("@GuestName", guestName);

                    cmd.Parameters.AddWithValue("@ContactNo", contactNo);

                    cmd.Parameters.AddWithValue("@RoomNumber", selectedRoom);

                    cmd.Parameters.AddWithValue("@CheckInDate", checkInDate);

                    cmd.Parameters.AddWithValue("@CheckInTime", checkInTime);

                    cmd.Parameters.AddWithValue("@Status", status);

                    cmd.Parameters.AddWithValue("@RoomRate", roomRate);



                    // If no guestId provided (e.g., admin booking), insert NULL

                    cmd.Parameters.AddWithValue("@GuestId", (object)guestId ?? DBNull.Value);



                    cmd.ExecuteNonQuery();

                }

                return true;

            }

            catch (Exception ex)

            {

                errorMessage = ex.Message;

                return false;

            }

        }



        public DataRow GetLatestBookingByGuest(string guestName)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand(@"
        SELECT TOP 1 
            ConfirmationNo,
            Guest_Name,
            ContactNo,
            RoomNumber,
            CheckInDate,
            HourlyRate,
            Status
        FROM Bookings
        WHERE Guest_Name = @Guest_Name
          AND Status = 'Booked'
        ORDER BY CheckInDate DESC", conn))
            {
                cmd.Parameters.AddWithValue("@Guest_Name", guestName);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }








        // Helper method to get the next available BookingID for Bookings table

        private int GetNextBookingId()

        {

            try

            {

                string query = "SELECT ISNULL(MAX(BookingID), 0) + 1 FROM [Bookings]";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    object result = cmd.ExecuteScalar();

                    return Convert.ToInt32(result);

                }

            }

            catch

            {

                return 1; // Start from 1 if table is empty or error occurs

            }

        }









        // ✅ GetBookings method for Bookings table (for BOOKINGTRANSACTION)



        public DataTable GetBookings()

        {

            DataTable dt = new DataTable();

            try

            {

                Open();

                string query = @"SELECT 

          BookingID, ConfirmationNo, Guest_Name, RoomNumber, ContactNo, 

          CheckInDate, CheckInTime, RoomRate, Status

          FROM [Bookings] ORDER BY BookingID DESC";

                using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))

                {

                    adapter.Fill(dt);

                }

            }

            finally { Close(); }

            return dt;

        }




        //Update
        public bool UpdateBooking(int bookingId, string guestName, string contactNo,
              string roomNumber, DateTime checkInDate, string status)
        {
            try
            {
                Open();

                string queryBookings = @"UPDATE Bookings 
                 SET Guest_Name = @guestName, 
                     ContactNo = @contactNo, 
                     RoomNumber = @roomNumber,
                     CheckInDate = @checkInDate,
                     Status = @status 
                 WHERE BookingID = @bookingId";

                using (SqlCommand cmd = new SqlCommand(queryBookings, connection))
                {
                    cmd.Parameters.AddWithValue("@bookingId", bookingId);
                    cmd.Parameters.AddWithValue("@guestName", guestName);
                    cmd.Parameters.AddWithValue("@contactNo", contactNo);
                    cmd.Parameters.AddWithValue("@roomNumber", roomNumber);
                    cmd.Parameters.AddWithValue("@checkInDate", checkInDate);
                    cmd.Parameters.AddWithValue("@status", status);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected == 0)
                    {
                        // Debug check
                        MessageBox.Show($"Not found in Bookings table — trying Check_In for ID {bookingId}");

                        string queryCheckIn = @"UPDATE Check_In
                                SET Guest_Name = @guestName, 
                                    ContactNo = @contactNo, 
                                    RoomNumber = @roomNumber,
                                    CheckInDate = @checkInDate,
                                    Status = @status 
                                WHERE CheckIn_ID = @bookingId";

                        using (SqlCommand cmdCheckIn = new SqlCommand(queryCheckIn, connection))
                        {
                            cmdCheckIn.Parameters.AddWithValue("@bookingId", bookingId);
                            cmdCheckIn.Parameters.AddWithValue("@guestName", guestName);
                            cmdCheckIn.Parameters.AddWithValue("@contactNo", contactNo);
                            cmdCheckIn.Parameters.AddWithValue("@roomNumber", roomNumber);
                            cmdCheckIn.Parameters.AddWithValue("@checkInDate", checkInDate);
                            cmdCheckIn.Parameters.AddWithValue("@status", status);

                            rowsAffected = cmdCheckIn.ExecuteNonQuery();

                            if (rowsAffected == 0)
                            {
                                MessageBox.Show($"No record with CheckIn_ID = {bookingId} found in Check_In table.");
                            }
                        }
                    }
                    else
                    {
                        MessageBox.Show($"Updated successfully in Bookings table! ID = {bookingId}");
                    }

                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Update error: {ex.Message}");
                return false;
            }
            finally
            {
                Close();
            }
        }

        public bool UpdateBookingByConfirmationNo(string confirmationNo, string guestName, string contactNo, string roomNumber, DateTime checkInDate, string status)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // ✅ Update Check_In table
                    string queryCheckIn = @"
                UPDATE Check_In
                SET Guest_Name = @GuestName,
                    ContactNo = @ContactNo,
                    RoomNumber = @RoomNumber,
                    CheckInDate = @CheckInDate,
                    Status = @Status
                WHERE ConfirmationNo = @ConfirmationNo";

                    using (SqlCommand cmd = new SqlCommand(queryCheckIn, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@GuestName", guestName);
                        cmd.Parameters.AddWithValue("@ContactNo", contactNo);
                        cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);
                        cmd.Parameters.AddWithValue("@CheckInDate", checkInDate);
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@ConfirmationNo", confirmationNo);
                        cmd.ExecuteNonQuery();
                    }

                    // ✅ Also update Bookings table (if it exists)
                    string queryBooking = @"
                UPDATE Bookings
                SET Status = @Status
                WHERE ConfirmationNo = @ConfirmationNo";

                    using (SqlCommand cmd = new SqlCommand(queryBooking, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@Status", status);
                        cmd.Parameters.AddWithValue("@ConfirmationNo", confirmationNo);
                        cmd.ExecuteNonQuery();
                    }

                    transaction.Commit();
                    return true;
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show($"Database Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }



        public DataTable GetCheckInByConfirmation(string confirmationNo)
        {
            try
            {
                Open();
                string query = "SELECT * FROM CheckIn WHERE ConfirmationNo = @confirmationNo";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@confirmationNo", confirmationNo);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error fetching check-in: {ex.Message}");
                return null;
            }
            finally
            {
                Close();
            }
        }

        // Add this method to your DbConnection.cs class

        public DataTable GetBookingByConfirmation(string confirmationNo)
        {
            try
            {
                Open();

                // Combine results from Bookings and CheckIn so both can be found
                string query = @"
            SELECT BookingID, ConfirmationNo, Guest_Name, ContactNo, RoomNumber, CheckInDate, Status 
            FROM Bookings 
            WHERE ConfirmationNo = @confirmationNo

            UNION ALL

            SELECT CheckInID AS BookingID, ConfirmationNo, Guest_Name, ContactNo, RoomNumber, CheckInDate, Status 
            FROM CheckIn 
            WHERE ConfirmationNo = @confirmationNo";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@confirmationNo", confirmationNo);

                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    return dt;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error getting booking/check-in: {ex.Message}");
                return null;
            }
            finally
            {
                Close();
            }
        }


        public bool DeleteBooking(string confirmationNo)
        {
            try
            {
                Open();
                string query = "DELETE FROM Bookings WHERE ConfirmationNo = @confirmationNo";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@confirmationNo", confirmationNo);
                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Delete error: {ex.Message}");
                return false;
            }
            finally
            {
                Close();
            }
        }



        // Mark room as available (when booking is deleted) - FIXED for SQL Server
        public void MarkRoomAsAvailable(string roomNumber)
        {
            try
            {
                Open();
                string query = "UPDATE Rooms SET Status = 'Available' WHERE RoomNumber = @roomNumber";
                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@roomNumber", roomNumber);
                    cmd.ExecuteNonQuery();
                }
            }
            catch (Exception ex)
            {
                System.Windows.Forms.MessageBox.Show($"Error marking room available: {ex.Message}");
            }
            finally
            {
                Close();
            }
        }



        // ✅ Get Single Booking (optional - for future use)

        public DataRow GetBookingById(int bookingId)

        {

            try

            {

                Open();



                string query = @"SELECT * FROM [Bookings] WHERE BookingID = @BookingID";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@BookingID", bookingId);



                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))

                    {

                        DataTable dt = new DataTable();

                        adapter.Fill(dt);



                        return dt.Rows.Count > 0 ? dt.Rows[0] : null;

                    }

                }

            }

            finally

            {

                Close();

            }

        }





        public DataTable GetBookingsByDateRange(DateTime start, DateTime end)

        {

            using (SqlConnection conn = new SqlConnection(connectionString))

            using (SqlCommand cmd = new SqlCommand(

              @"SELECT 

   Check_in_ID,

   ConfirmationNo,

   Guest_Name,

   RoomNumber,

   ContactNo,

   CheckInDate,

   CheckInTime,

   CheckOutDate,

   HourlyRate,

   Status

 FROM  Check_In

 WHERE CheckInDate >= @Start

  AND CheckInDate < DATEADD(day, 1, @End)

 ORDER BY CheckInDate DESC", conn))

            {

                cmd.Parameters.Add("@Start", SqlDbType.Date).Value = start.Date;

                cmd.Parameters.Add("@End", SqlDbType.Date).Value = end.Date;

                SqlDataAdapter da = new SqlDataAdapter(cmd);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;

            }

        }













        // ✅ Check if room is available (optional - for future use)

        public bool IsRoomAvailable(string roomNumber, DateTime checkInDate, int? excludeBookingId = null)

        {

            try

            {

                Open();



                string query = @"SELECT COUNT(*) FROM [Bookings] 

                WHERE RoomNumber = @RoomNumber 

                AND CheckInDate = @CheckInDate 

                AND Status NOT IN ('Cancelled', 'Checkout')";



                if (excludeBookingId.HasValue)

                {

                    query += " AND BookingID != @ExcludeBookingId";

                }



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);

                    cmd.Parameters.AddWithValue("@CheckInDate", checkInDate);



                    if (excludeBookingId.HasValue)

                    {

                        cmd.Parameters.AddWithValue("@ExcludeBookingId", excludeBookingId.Value);

                    }



                    int count = (int)cmd.ExecuteScalar();

                    return count == 0; // Room is available if no active bookings found

                }

            }

            finally

            {

                Close();

            }

        }



        // ======================== BILLING METHODS ========================



        // ✅ Get all billing records - CORRECTED VERSION

        // ✅ Fixed Get all billing records method

        public DataTable GetBillingRecords()

        {

            DataTable dt = new DataTable();



            try

            {

                Open();

                // Updated query with correct column names

                string query = @"SELECT 

          b.Billing_ID,

          b.BookingID,

          b.RoomNumber,

          bk.Guest_Name, -- Get Guest_Name from Bookings table instead

          b.EmployeeName,

          b.TotalAmount,

          b.PaymentStatus,

          b.Generated_Date,

          b.PaymentMethod,

          b.Notes    

          FROM [Billing] b

          INNER JOIN [Bookings] bk ON b.BookingID = bk.BookingID

          ORDER BY b.Generated_Date DESC";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))

                {

                    adapter.Fill(dt);

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error loading billing records: {ex.Message}");

            }

            finally

            {

                Close();

            }



            return dt;

        }



        // ✅ Get bookings that can have billing created (confirmed bookings without billing)

        public DataTable GetBookingsForBilling()

        {

            DataTable dt = new DataTable();



            try

            {

                Open();

                string query = @"SELECT 

     b.BookingID,

     b.RoomNumber,

     b.Guest_Name,

     b.TotalPrice,

     b.ConfirmationNo,

     (b.ConfirmationNo + ' - ' + b.Guest_Name + ' (Room ' + b.RoomNumber + ')') AS DisplayText



     FROM [Bookings] b

     WHERE b.Status = 'Confirmed' 

     AND NOT EXISTS (

       SELECT 1 FROM [Billing] bl WHERE bl.BookingID = b.BookingID

     )

     ORDER BY b.CheckInDate DESC";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))

                {

                    adapter.Fill(dt);

                }

            }

            finally

            {

                Close();

            }



            return dt;

        }



        // ✅ Create billing record

        // ✅ Fixed Create billing record method

        public bool CreateBillingRecord(int bookingId, string roomNumber, string guestName,

            decimal totalAmount, string employeeName,

            string paymentStatus = "Pending", string paymentMethod = null, string notes = null)

        {

            try

            {

                Open();



                using (SqlTransaction transaction = connection.BeginTransaction())

                {

                    try

                    {

                        // Create billing record

                        string insertBillingQuery = @"INSERT INTO [Billing] 

      ([BookingID], [RoomNumber], [EmployeeName], [TotalAmount], [PaymentStatus], [PaymentMethod], [Notes], [Generated_Date]) 

      VALUES (@BookingID, @RoomNumber, @EmployeeName, @TotalAmount, @PaymentStatus, @PaymentMethod, @Notes, @GeneratedDate)";



                        using (SqlCommand cmd1 = new SqlCommand(insertBillingQuery, connection, transaction))

                        {

                            cmd1.Parameters.AddWithValue("@BookingID", bookingId);

                            cmd1.Parameters.AddWithValue("@RoomNumber", roomNumber);

                            cmd1.Parameters.AddWithValue("@EmployeeName", employeeName);

                            cmd1.Parameters.AddWithValue("@TotalAmount", totalAmount);

                            cmd1.Parameters.AddWithValue("@PaymentStatus", paymentStatus);

                            cmd1.Parameters.AddWithValue("@PaymentMethod", paymentMethod ?? (object)DBNull.Value);

                            cmd1.Parameters.AddWithValue("@Notes", notes ?? (object)DBNull.Value);

                            cmd1.Parameters.AddWithValue("@GeneratedDate", DateTime.Now);

                            cmd1.ExecuteNonQuery();

                        }



                        // Update booking status to match billing status

                        string updateBookingQuery = @"UPDATE [Bookings] 

           SET Status = @PaymentStatus 

           WHERE BookingID = @BookingID";



                        using (SqlCommand cmd2 = new SqlCommand(updateBookingQuery, connection, transaction))

                        {

                            cmd2.Parameters.AddWithValue("@BookingID", bookingId);

                            cmd2.Parameters.AddWithValue("@PaymentStatus", paymentStatus);

                            cmd2.ExecuteNonQuery();

                        }



                        transaction.Commit();

                        return true;

                    }

                    catch

                    {

                        transaction.Rollback();

                        throw;

                    }

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error creating billing record: {ex.Message}");

            }

            finally

            {

                Close();

            }

        }





        // ✅ Update billing record

        public bool UpdateBillingRecord(int billingId, string employeeName, decimal totalAmount,

             string paymentStatus, string paymentMethod = null, string notes = null)

        {

            try

            {

                Open();



                using (SqlTransaction transaction = connection.BeginTransaction())

                {

                    try

                    {

                        // Update billing record - using correct column names

                        string updateBillingQuery = @"UPDATE [Billing] 

         SET EmployeeName = @EmployeeName, 

           TotalAmount = @TotalAmount, 

           PaymentStatus = @PaymentStatus,

           PaymentMethod = @PaymentMethod,

           Notes = @Notes

         WHERE Billing_ID = @BillingID";



                        using (SqlCommand cmd1 = new SqlCommand(updateBillingQuery, connection, transaction))

                        {

                            cmd1.Parameters.AddWithValue("@BillingID", billingId);

                            cmd1.Parameters.AddWithValue("@EmployeeName", employeeName);

                            cmd1.Parameters.AddWithValue("@TotalAmount", totalAmount);

                            cmd1.Parameters.AddWithValue("@PaymentStatus", paymentStatus);

                            cmd1.Parameters.AddWithValue("@PaymentMethod", paymentMethod ?? (object)DBNull.Value);

                            cmd1.Parameters.AddWithValue("@Notes", notes ?? (object)DBNull.Value);

                            cmd1.ExecuteNonQuery();

                        }



                        // Synchronize booking status with billing status

                        string updateBookingQuery = @"UPDATE [Bookings] 

           SET Status = @PaymentStatus 

           WHERE BookingID = (

             SELECT BookingID FROM [Billing] WHERE Billing_ID = @BillingID

           )";



                        using (SqlCommand cmd2 = new SqlCommand(updateBookingQuery, connection, transaction))

                        {

                            cmd2.Parameters.AddWithValue("@BillingID", billingId);

                            cmd2.Parameters.AddWithValue("@PaymentStatus", paymentStatus);

                            cmd2.ExecuteNonQuery();

                        }



                        transaction.Commit();

                        return true;

                    }

                    catch

                    {

                        transaction.Rollback();

                        throw;

                    }

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error updating billing record: {ex.Message}");

            }

            finally

            {

                Close();

            }

        }



        // ✅ Updated helper method to change booking status when billing is paid

        private bool UpdateBookingStatusFromBilling(int billingId)

        {

            try

            {

                string query = @"UPDATE [Bookings] 

      SET Status = 'Paid' 

      WHERE BookingID = (

       SELECT BookingID FROM [Billing] WHERE Billing_ID = @BillingID

      )";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@BillingID", billingId);

                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex)

            {

                // Log error but don't fail the billing update

                System.Diagnostics.Debug.WriteLine($"Error updating booking status: {ex.Message}");

                return false;

            }

            finally

            {

                Close();

            }

        }



        // ✅ Get billing by ID

        public DataRow GetBillingById(int billingId)

        {

            try

            {

                Open();



                string query = @"SELECT * FROM [Billing] WHERE Billing_ID = @BillingID";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@BillingID", billingId);



                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))

                    {

                        DataTable dt = new DataTable();

                        adapter.Fill(dt);



                        return dt.Rows.Count > 0 ? dt.Rows[0] : null;

                    }

                }

            }

            finally

            {

                Close();

            }

        }



        // ✅ Delete billing record

        public bool DeleteBillingRecord(int billingId)

        {

            try

            {

                Open();



                string query = "DELETE FROM [Billing] WHERE Billing_ID = @BillingID";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@BillingID", billingId);



                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            finally

            {

                Close();

            }

        }



        // ✅ Method to process payment and automatically update booking status

        // ✅ Also fix the ProcessPayment method

        public bool ProcessPayment(int billingId, string paymentMethod, string notes = null)

        {

            try

            {

                Open();



                using (SqlTransaction transaction = connection.BeginTransaction())

                {

                    try

                    {

                        // Update billing record to "Paid"

                        string updateBillingQuery = @"UPDATE [Billing] 

           SET PaymentStatus = 'Paid', 

             PaymentMethod = @PaymentMethod,

             Notes = @Notes

           WHERE Billing_ID = @BillingID";



                        using (SqlCommand cmd1 = new SqlCommand(updateBillingQuery, connection, transaction))

                        {

                            cmd1.Parameters.AddWithValue("@BillingID", billingId);

                            cmd1.Parameters.AddWithValue("@PaymentMethod", paymentMethod);

                            cmd1.Parameters.AddWithValue("@Notes", notes ?? (object)DBNull.Value);

                            cmd1.ExecuteNonQuery();

                        }



                        // Update booking status to "Paid"

                        string updateBookingQuery = @"UPDATE [Bookings] 

           SET Status = 'Paid' 

           WHERE BookingID = (

             SELECT BookingID FROM [Billing] WHERE Billing_ID = @BillingID

           )";



                        using (SqlCommand cmd2 = new SqlCommand(updateBookingQuery, connection, transaction))

                        {

                            cmd2.Parameters.AddWithValue("@BillingID", billingId);

                            cmd2.ExecuteNonQuery();

                        }



                        transaction.Commit();

                        return true;

                    }

                    catch

                    {

                        transaction.Rollback();

                        throw;

                    }

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error processing payment: {ex.Message}");

            }

            finally

            {

                Close();

            }

        }



        // ✅ Method to manually synchronize booking status with billing status (utility method)

        public bool SyncBookingWithBillingStatus(int bookingId)

        {

            try

            {

                Open();



                string query = @"UPDATE [Bookings] 

      SET Status = (

       SELECT TOP 1 PaymentStatus 

       FROM [Billing] 

       WHERE BookingID = @BookingID

      )

      WHERE BookingID = @BookingID 

      AND EXISTS (

       SELECT 1 FROM [Billing] WHERE BookingID = @BookingID

      )";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@BookingID", bookingId);

                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error syncing booking status: {ex.Message}");

            }

            finally

            {

                Close();

            }

        }











        // ✅ Submit feedback from a guest

        // ======================== CUSTOMER FEEDBACK METHODS ========================

        // Add these methods to your existing DbConnection.cs class



        // ✅ Save customer feedback (updated to match your table structure)

        public bool SaveCustomerFeedback(string guestName, string email, string subject, string message)

        {

            try

            {

                Open();



                // Updated query to match your table structure from the screenshot

                string query = @"INSERT INTO [dbo].[Feedback] 

             (Guest_Name, Email, Subject, Message, Date_Submitted) 

             VALUES (@Guest_Name, @Email, @Subject, @Message, @Date_Submitted)";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@Guest_Name", guestName);

                    cmd.Parameters.AddWithValue("@Email", email);

                    cmd.Parameters.AddWithValue("@Subject", subject);

                    cmd.Parameters.AddWithValue("@Message", message);

                    cmd.Parameters.AddWithValue("@Date_Submitted", DateTime.Now);



                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error saving customer feedback: {ex.Message}");

            }

            finally

            {

                Close();

            }

        }



        // ✅ Get all customer feedback for admin view

        public DataTable GetCustomerFeedback()

        {

            DataTable dt = new DataTable();

            try

            {

                Open();

                string query = @"SELECT 

        Feedback_ID,

        Guest_ID,

        Guest_Name,

        Email,

        Subject,

        Message,

        Date_Submitted

        FROM [dbo].[Feedback] 

        ORDER BY Date_Submitted DESC";

                using (SqlCommand cmd = new SqlCommand(query, connection))

                using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))

                {

                    adapter.Fill(dt);

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error loading customer feedback: {ex.Message}");

            }

            finally

            {

                Close();

            }

            return dt;

        }



        // ✅ Delete feedback

        public bool DeleteFeedback(int feedbackId)

        {

            try

            {

                Open();



                string query = "DELETE FROM [dbo].[Feedback] WHERE Feedback_ID = @FeedbackID";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@FeedbackID", feedbackId);



                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Error deleting feedback: {ex.Message}");

            }

            finally

            {

                Close();

            }

        }



        // ✅ Get feedback count for dashboard

        public int GetTotalFeedbackCount()

        {

            try

            {

                Open();

                string query = "SELECT COUNT(*) FROM [dbo].[Feedback]";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    return (int)cmd.ExecuteScalar();

                }

            }

            catch

            {

                return 0;

            }

            finally

            {

                Close();

            }

        }





        // Add this new method to your DbConnection.cs file



        public bool ProcessCheckOut(int checkInId, string guestName, string paymentMode, decimal totalPrice, string referenceNo)

        {

            try

            {

                Open();



                // Step 1: Update the guest's status in the Check_In table

                string updateQuery = "UPDATE Check_In SET Status = 'CheckedOut' WHERE CheckIn_ID = @CheckInID";

                using (SqlCommand updateCmd = new SqlCommand(updateQuery, connection))

                {

                    updateCmd.Parameters.AddWithValue("@CheckInID", checkInId);

                    updateCmd.ExecuteNonQuery();

                }



                // Step 2: Insert the payment record into the Payments table

                string insertQuery = @"

      INSERT INTO Payments (CheckIn_ID, GuestName, PaymentMode, TotalPrice, ReferenceNo, PaymentDate)

      VALUES (@CheckInID, @GuestName, @PaymentMode, @TotalPrice, @ReferenceNo, @PaymentDate)";



                using (SqlCommand insertCmd = new SqlCommand(insertQuery, connection))

                {

                    insertCmd.Parameters.AddWithValue("@CheckInID", checkInId);

                    insertCmd.Parameters.AddWithValue("@GuestName", guestName);

                    insertCmd.Parameters.AddWithValue("@PaymentMode", paymentMode);

                    insertCmd.Parameters.AddWithValue("@TotalPrice", totalPrice);

                    insertCmd.Parameters.AddWithValue("@ReferenceNo", string.IsNullOrEmpty(referenceNo) ? (object)DBNull.Value : referenceNo);

                    insertCmd.Parameters.AddWithValue("@PaymentDate", DateTime.Now);



                    return insertCmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex)

            {

                System.Diagnostics.Debug.WriteLine("ProcessCheckOut Error: " + ex.Message);

                MessageBox.Show($"Payment Error: {ex.Message}", "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                return false;

            }

            finally

            {

                Close();

            }

        }







        public bool UpdateBookingStatus(int bookingId, string newStatus)

        {

            try

            {

                Open();

                string query = "UPDATE Bookings SET Status = @Status WHERE BookingID = @BookingID";

                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@Status", newStatus);

                    cmd.Parameters.AddWithValue("@BookingID", bookingId);

                    return cmd.ExecuteNonQuery() > 0;

                }

            }

            catch (Exception ex) { System.Diagnostics.Debug.WriteLine("UpdateBookingStatus Error: " + ex.Message); return false; }

            finally { Close(); }

        }







        public DataTable GetGuests()

        {

            DataTable dt = new DataTable();

            try

            {

                Open();

                string query = "SELECT Guest_ID, Guest_Name, Contact FROM Guests";

                using (SqlCommand cmd = new SqlCommand(query, connection))

                using (SqlDataAdapter da = new SqlDataAdapter(cmd))

                {

                    da.Fill(dt);

                }

            }

            finally

            {

                Close();

            }

            return dt;

        }



        //new

        public bool AddServiceCharge(string guestName, string checkInId, string roomNumber, string serviceName, decimal servicePrice)

        {

            try

            {

                Open();

                string query = @"INSERT INTO ServiceCharges (CheckInID, GuestName, RoomNumber, ServiceName, ServicePrice, ChargeDate, Status)

            VALUES (@CheckInID, @GuestName, @RoomNumber, @ServiceName, @ServicePrice, @ChargeDate, 'Pending')";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@CheckInID", checkInId);

                    cmd.Parameters.AddWithValue("@GuestName", guestName);

                    cmd.Parameters.AddWithValue("@RoomNumber", roomNumber);

                    cmd.Parameters.AddWithValue("@ServiceName", serviceName);

                    cmd.Parameters.AddWithValue("@ServicePrice", servicePrice);

                    cmd.Parameters.AddWithValue("@ChargeDate", DateTime.Now);



                    int result = cmd.ExecuteNonQuery();

                    return result > 0;

                }

            }

            catch (Exception ex)

            {

                throw new Exception($"Database error: {ex.Message}");

            }

            finally { Close(); }

        }



        public DataTable GetGuestDetailsByName(string guestName)

        {

            DataTable dt = new DataTable();

            try

            {

                Open();

                string query = @"SELECT TOP 1 

            CheckIn_ID as BookingID,

            Guest_Name,

            ContactNo,

            RoomNumber,

            CheckInTime,

            CheckInDate

          FROM Check_In 

          WHERE Guest_Name = @GuestName 

          ORDER BY CheckInDate DESC";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@GuestName", guestName);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))

                    {

                        adapter.Fill(dt);

                    }

                }

            }

            finally { Close(); }

            return dt;

        }



        public void MarkRoomAsOccupiedInDB(string roomName)

        {

            using (SqlConnection conn = new SqlConnection(connectionString))

            {

                string query = "UPDATE Rooms SET Status = 'Occupied' WHERE RoomNumber = @RoomNumber";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@RoomNumber", roomName);



                conn.Open();

                cmd.ExecuteNonQuery();

            }

        }



        public void MarkRoomAsAvailableInDB(string roomName)

        {

            using (SqlConnection conn = new SqlConnection(connectionString))

            {

                string query = "UPDATE Rooms SET Status = 'Available' WHERE RoomNumber = @RoomNumber";

                SqlCommand cmd = new SqlCommand(query, conn);

                cmd.Parameters.AddWithValue("@RoomNumber", roomName);



                conn.Open();

                cmd.ExecuteNonQuery();

            }

        }



        public bool UpdateRoomStatus(string roomNumber, string status)
        {
            try
            {
                using (SqlConnection con = new SqlConnection("Data Source=LAPTOP-RTM8TEI4;Initial Catalog=DB_CRM_TRAVELLERS;Integrated Security=True;Trust Server Certificate=True"))
                {
                    con.Open();

                    string query = "UPDATE Rooms SET Status = @status WHERE RoomNumber = @roomNumber";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@status", status);
                        cmd.Parameters.AddWithValue("@roomNumber", roomNumber);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0; // true if update successful
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating room status: " + ex.Message);
                return false;
            }
        }





        public DataTable GetGuestsWithCheckInCount()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
            SELECT 
                g.Guest_ID AS ID,
                g.Guest_Name AS [Guest Name],
                g.Contact,
                ISNULL(COUNT(c.CheckIn_ID), 0) AS [Total Records]
            FROM 
                Guests g
            LEFT JOIN 
                Check_In c ON g.Guest_Name = c.Guest_Name
            GROUP BY 
                g.Guest_ID, 
                g.Guest_Name, 
                g.Contact
            ORDER BY 
                g.Guest_ID";

                SqlCommand cmd = new SqlCommand(query, conn);
                SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                adapter.Fill(dt);

                return dt;
            }
        }

        public void InsertGuest(string name, string contact)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Guests (Guest_Name, Contact) VALUES (@Name, @Contact)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Contact", contact);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateGuest(int guestId, string name, string contact)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Guests SET Guest_Name = @Name, Contact = @Contact WHERE Guest_ID = @Guest_ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Contact", contact);
                cmd.Parameters.AddWithValue("@Guest_ID", guestId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }

        public void DeleteGuest(int guestId)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "DELETE FROM Guests WHERE Guest_ID = @Guest_ID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@Guest_ID", guestId);
                conn.Open();
                cmd.ExecuteNonQuery();
            }
        }







        public DataTable GetGuestServiceCharges(string guestName)

        {

            DataTable dt = new DataTable();

            try

            {

                Open();

                string query = @"SELECT 

            ServiceName,

            ServicePrice,

            ChargeDate,

            Status

          FROM ServiceCharges

          WHERE GuestName = @GuestName

          ORDER BY ChargeDate DESC";



                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    cmd.Parameters.AddWithValue("@GuestName", guestName);

                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))

                    {

                        adapter.Fill(dt);

                    }

                }

            }

            finally { Close(); }

            return dt;

        }





        public decimal GetGrossIncomeToday()

        {

            decimal result = 0;

            try

            {

                Open();

                string query = @"SELECT ISNULL(SUM(TotalPrice),0) 

             FROM Payments 

             WHERE CAST(PaymentDate AS DATE) = CAST(GETDATE() AS DATE)";

                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    object val = cmd.ExecuteScalar();

                    if (val != DBNull.Value) result = Convert.ToDecimal(val);

                }

            }

            finally { Close(); }

            return result;

        }



        public decimal GetWeeklyGrossIncome()

        {

            decimal result = 0;

            try

            {

                Open();

                string query = @"SELECT ISNULL(SUM(TotalPrice),0) 

             FROM Payments

             WHERE DATEPART(YEAR, PaymentDate) = DATEPART(YEAR, GETDATE())

              AND DATEPART(WEEK, PaymentDate) = DATEPART(WEEK, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    object val = cmd.ExecuteScalar();

                    if (val != DBNull.Value) result = Convert.ToDecimal(val);

                }

            }

            finally { Close(); }

            return result;

        }



        public double GetAverageStayHours()

        {

            double result = 0;

            try

            {

                Open();

                string query = @"SELECT ISNULL(AVG(DATEDIFF(HOUR, CheckInDate, CheckOutDate)),0)

             FROM Check_In

             WHERE Status = 'CheckedOut' AND CheckOutDate IS NOT NULL";

                using (SqlCommand cmd = new SqlCommand(query, connection))

                {

                    object val = cmd.ExecuteScalar();

                    if (val != DBNull.Value) result = Convert.ToDouble(val);

                }

            }

            finally { Close(); }

            return result;

        }







        public decimal GetOccupancyRate()
        {
            decimal occupancy = 0;

            // ⚡ Actual number of rooms
            int totalRooms = 12;

            try
            {
                Open();
                string query = @"
            SELECT COUNT(DISTINCT RoomNumber)
            FROM Check_In
            WHERE Status = 'CheckedIn'";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    object result = cmd.ExecuteScalar();
                    if (result != DBNull.Value && totalRooms > 0)
                    {
                        int activeRooms = Convert.ToInt32(result);
                        occupancy = (activeRooms * 100.0m) / totalRooms;
                    }
                }
            }
            finally { Close(); }

            return occupancy;
        }


        private void CheckoutGuest(int checkInId)
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                con.Open();

                string query = @"UPDATE Check_In
                         SET CheckOutDate = GETDATE(),
                             Status = 'CheckedOut'
                         WHERE CheckIn_ID = @CheckInID";

                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@CheckInID", checkInId);
                    cmd.ExecuteNonQuery();
                }
            }
        }









        public DataTable GetLatestCheckIns()

        {

            using (SqlConnection conn = GetConnection())

            {

                string query = @"

      SELECT TOP 10 

          Guest_Name,

          RoomNumber,

          CheckInDate,

          CheckOutDate,

          Status

      FROM Check_In

      WHERE Status = 'CheckedIn'

      ORDER BY CheckInDate DESC";



                SqlDataAdapter da = new SqlDataAdapter(query, conn);

                DataTable dt = new DataTable();

                da.Fill(dt);

                return dt;

            }

        }





        public bool IsRoomAvailableInDB(string roomName)

        {

            bool isAvailable = true;



            try

            {

                using (SqlConnection conn = new SqlConnection(connectionString))

                {

                    conn.Open();



                    string query = "SELECT Status FROM Rooms WHERE RoomNumber = @RoomNumber";



                    using (SqlCommand cmd = new SqlCommand(query, conn))

                    {

                        cmd.Parameters.AddWithValue("@RoomNumber", roomName);



                        object result = cmd.ExecuteScalar();



                        if (result != null && result.ToString() == "Available")

                            isAvailable = true;

                        else

                            isAvailable = false;

                    }

                }

            }

            catch (Exception ex)

            {

                MessageBox.Show("Database error checking room availability: " + ex.Message);

            }



            return isAvailable;

        }



        internal bool RegisterEmployee(string fullName, string email, string phone, string username)

        {

            throw new NotImplementedException();

        }


        public DataTable GetRevenueTrend(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            try
            {
                Open();
                string query = @"
            SELECT 
                CAST(PaymentDate AS DATE) AS Day,
                SUM(TotalPrice) AS TotalRevenue
            FROM Payments
            WHERE PaymentDate BETWEEN @StartDate AND @EndDate
            GROUP BY CAST(PaymentDate AS DATE)
            ORDER BY Day";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            finally { Close(); }
            return dt;
        }

        public DataTable GetPaymentMethodsDistribution(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            try
            {
                Open();
                string query = @"
            SELECT ModeOfPayment, COUNT(*) AS Count
            FROM Payments
            WHERE PaymentDate BETWEEN @StartDate AND @EndDate
            GROUP BY ModeOfPayment";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            finally { Close(); }
            return dt;
        }

        public DataTable GetBookingsTrend(DateTime startDate, DateTime endDate)
        {
            DataTable dt = new DataTable();
            try
            {
                Open();
                string query = @"
            SELECT CAST(CheckInDate AS DATE) AS Day, COUNT(*) AS Bookings
            FROM Payments
            WHERE CheckInDate BETWEEN @StartDate AND @EndDate
            GROUP BY CAST(CheckInDate AS DATE)
            ORDER BY Day";

                using (SqlCommand cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@StartDate", startDate);
                    cmd.Parameters.AddWithValue("@EndDate", endDate);
                    using (SqlDataAdapter adapter = new SqlDataAdapter(cmd))
                    {
                        adapter.Fill(dt);
                    }
                }
            }
            finally { Close(); }
            return dt;
        }
        public bool DeductInventory(string itemName, int quantity)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                // Check current stock
                string checkQuery = "SELECT Stock FROM Inventory WHERE ItemName = @itemName";
                SqlCommand checkCmd = new SqlCommand(checkQuery, conn);
                checkCmd.Parameters.AddWithValue("@itemName", itemName);

                object result = checkCmd.ExecuteScalar();
                if (result == null) return false;

                int currentStock = Convert.ToInt32(result);

                if (currentStock < quantity) return false; // not enough stock

                // Deduct stock
                string updateQuery = "UPDATE Inventory SET Stock = Stock - @qty, LastUpdated = GETDATE() WHERE ItemName = @itemName";
                SqlCommand updateCmd = new SqlCommand(updateQuery, conn);
                updateCmd.Parameters.AddWithValue("@qty", quantity);
                updateCmd.Parameters.AddWithValue("@itemName", itemName);

                updateCmd.ExecuteNonQuery();
                return true;
            }
        }

        public DataTable GetAllBookingsAndCheckIns()
        {
            DataTable dt = new DataTable();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                conn.Open();

                string query = @"
        SELECT 
            ISNULL(b.BookingID, c.CheckIn_ID) AS ID,
            ISNULL(b.ConfirmationNo, c.ConfirmationNo) AS ConfirmationNo,
            ISNULL(b.Guest_Name, c.Guest_Name) AS Guest_Name,
            ISNULL(b.RoomNumber, c.RoomNumber) AS RoomNumber,
            ISNULL(b.ContactNo, c.ContactNo) AS ContactNo,
            ISNULL(b.CheckInDate, c.CheckInDate) AS CheckInDate,
            ISNULL(b.CheckInTime, c.CheckInTime) AS CheckInTime,
            ISNULL(b.RoomRate, c.HourlyRate) AS HourlyRate,
            ISNULL(b.Status, c.Status) AS Status,
            CASE 
                WHEN b.BookingID IS NOT NULL THEN 'Booking'
                WHEN c.CheckIn_ID IS NOT NULL THEN 'Check-In'
                ELSE 'Unknown'
            END AS Source
        FROM Bookings b
        FULL OUTER JOIN Check_In c 
            ON b.ConfirmationNo = c.ConfirmationNo
        ORDER BY 
            ISNULL(b.CheckInDate, c.CheckInDate) DESC";

                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                adapter.Fill(dt);
            }

            return dt;
        }


        //internal void DeleteGuest(int guestId)
        //{
        //    throw new NotImplementedException();
        //}


        public DataTable ExecuteQuery(string query)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = new SqlConnection(connectionString))
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    con.Open();
                    SqlDataAdapter adapter = new SqlDataAdapter(cmd);
                    adapter.Fill(dt);
                }
            }
            return dt;
        }




    }

}