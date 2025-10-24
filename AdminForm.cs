using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace UniversityHostelFoodOrderingSystem
{

    public partial class AdminForm : Form

    {
        private string connectionString = @"Data Source=WIN-UHE6FNJ5LAD\SQLEXPRESS;Initial Catalog=FoodOrderSystem;Persist Security Info=True;User ID=sa;Password=Rashmi@123;TrustServerCertificate=True";

        public AdminForm()
        {
            InitializeComponent();
            InitializeUserIDComboBox();
            UserIDComboBox.SelectedIndexChanged += UserIDComboBox_SelectedIndexChanged;
            UserIDTextBox.Enabled = false;
            PopulateReportTypeComboBox();
            PopulateCanteenComboBox();
        }
        private void InitializeUserIDComboBox()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT UserID FROM Users";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    SqlDataReader reader = cmd.ExecuteReader();
                    while (reader.Read())
                    {
                        UserIDComboBox.Items.Add(reader["UserID"].ToString());
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error initializing User IDs: {ex.Message}");
                }
            }
        }

        private void PopulateCanteenComboBox()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT DISTINCT Canteen FROM Orders";
                SqlCommand cmd = new SqlCommand(query, conn);

                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string canteen = reader["Canteen"].ToString();
                            CanteenComboBox.Items.Add(canteen);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error populating ReportTypeComboBox: {ex.Message}");
                }
            }
        }

        private void PopulateReportTypeComboBox()
        {
            ReportTypeComboBox.Items.Add("Order Quantity Report for Current Date");
            ReportTypeComboBox.Items.Add("Room Wise Quantity for Current Date");
            ReportTypeComboBox.Items.Add("Room Wise Total Price Values for Current Date");
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void AdminForm_Load(object sender, EventArgs e)
        {

        }

        private void AddUserButton_Click(object sender, EventArgs e)
        {
            if (UserIDComboBox.SelectedIndex != -1)
            {
                MessageBox.Show("Clearing the form before adding new user. Click OK to continue", "Clearing the form", MessageBoxButtons.OK);
                ClearForm();
                return;
            }

            if (string.IsNullOrWhiteSpace(NameTextBox.Text) ||
            string.IsNullOrWhiteSpace(RoleTextBox.Text) ||
            string.IsNullOrWhiteSpace(TelephoneTextBox.Text) ||
            string.IsNullOrWhiteSpace(RoomNoTextBox.Text) ||
            string.IsNullOrWhiteSpace(PINTextBox.Text))
            {
                MessageBox.Show("Please fill in all fields.");
                return;
            }

            // Add user logic
            string name = NameTextBox.Text;
            string role = RoleTextBox.Text;
            string telephone = TelephoneTextBox.Text;
            string roomNo = RoomNoTextBox.Text;
            string pin = PINTextBox.Text;

            int newUserId;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {

                SqlCommand getMaxUserIdCmd = new SqlCommand("SELECT MAX(UserID) FROM Users", conn);
                conn.Open();
                object result1 = getMaxUserIdCmd.ExecuteScalar();
                newUserId = (result1 != DBNull.Value) ? Convert.ToInt32(result1) + 1 : 1;

            }
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Users (UserID, Name, Role, Telephone, RoomNo, PIN) VALUES (@UserID, @Name, @Role, @Telephone, @RoomNo, @PIN)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", newUserId);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Telephone", telephone);
                cmd.Parameters.AddWithValue("@RoomNo", roomNo);
                cmd.Parameters.AddWithValue("@PIN", pin);

                try
                {
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("User added successfully. New user ID assigned. Please check by last user ID in User ID combo box", "Success");
                        InitializeUserIDComboBox(); // Refresh the UserIDComboBox
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void UpdateUserButton_Click(object sender, EventArgs e)
        {
            if (UserIDComboBox.SelectedIndex == -1 ||
            string.IsNullOrWhiteSpace(NameTextBox.Text) ||
            string.IsNullOrWhiteSpace(RoleTextBox.Text) ||
            string.IsNullOrWhiteSpace(TelephoneTextBox.Text) ||
            string.IsNullOrWhiteSpace(RoomNoTextBox.Text) ||
            string.IsNullOrWhiteSpace(PINTextBox.Text))
            {
                MessageBox.Show("Please select a UserID and fill in all fields.");
                return;
            }

            string userID = UserIDComboBox.SelectedItem.ToString();
            string name = NameTextBox.Text;
            string role = RoleTextBox.Text;
            string telephone = TelephoneTextBox.Text;
            string roomNo = RoomNoTextBox.Text;
            string pin = PINTextBox.Text;

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "UPDATE Users SET Name = @Name, Role = @Role, Telephone = @Telephone, RoomNo = @RoomNo, PIN = @PIN WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Role", role);
                cmd.Parameters.AddWithValue("@Telephone", telephone);
                cmd.Parameters.AddWithValue("@RoomNo", roomNo);
                cmd.Parameters.AddWithValue("@PIN", pin);

                try
                {
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("User updated successfully.");
                    }
                    else
                    {
                        MessageBox.Show("No user found with the provided UserID.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void DeleteUserButton_Click(object sender, EventArgs e)
        {
            if (UserIDComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a UserID.");
                return;
            }

            var confirmResult = MessageBox.Show("Caution: Are you sure you want to delete this user?", "Confirm Delete",MessageBoxButtons.YesNo);
            if (confirmResult == DialogResult.Yes)
            {
                string userID = UserIDComboBox.SelectedItem.ToString();

                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    string query = "UPDATE Users SET PIN = NULL WHERE UserID = @UserID";
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@UserID", userID);

                    try
                    {
                        conn.Open();
                        int result = cmd.ExecuteNonQuery();
                        if (result > 0)
                        {
                            MessageBox.Show("User deleted successfully.");
                            InitializeUserIDComboBox(); // Refresh the UserIDComboBox
                            ClearForm();
                        }
                        else
                        {
                            MessageBox.Show("No user found with the provided UserID.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Action Cancelled");
            }
        }

        private void ClearForm()
        {
            // Clear all textboxes and reset the ComboBox
            NameTextBox.Text = "";
            RoleTextBox.Text = "";
            TelephoneTextBox.Text = "";
            RoomNoTextBox.Text = "";
            PINTextBox.Text = "";
            UserIDComboBox.SelectedIndex = -1; // Reset the ComboBox
        }

        private void GenerateReportButton_Click(object sender, EventArgs e)
        {
            if (CanteenComboBox.SelectedIndex == -1 || ReportTypeComboBox.SelectedIndex == -1)
            {
                MessageBox.Show("Please select both a canteen and a report type.");
                return;
            }

            string selectedCanteen = CanteenComboBox.SelectedItem.ToString();
            string selectedReportType = ReportTypeComboBox.SelectedItem.ToString();
            string query = BuildReportQuery(selectedCanteen, selectedReportType);
            ExecuteReportQuery(query);
        }
        private string BuildReportQuery(string canteen, string reportType)
        {
            string currentDate = DateTime.Now.ToString("yyyy-MM-dd");

            switch (reportType)
            {
                case "Order Quantity Report for Current Date":
                    return $"SELECT Orders.Canteen, Orders.MealType, COUNT(*) AS Quantity FROM Orders INNER JOIN Users ON Orders.UserID = Users.UserID WHERE Orders.Canteen = '{canteen}' AND CAST(Orders.DateCreated AS DATE) = '{currentDate}' GROUP BY Orders.Canteen, Orders.MealType";

                case "Room Wise Quantity for Current Date":
                    return $"SELECT Orders.Canteen, Users.RoomNo, Orders.MealType, COUNT(*) AS Quantity FROM Orders INNER JOIN Users ON Orders.UserID = Users.UserID WHERE Orders.Canteen = '{canteen}' AND CAST(Orders.DateCreated AS DATE) = '{currentDate}' GROUP BY Orders.Canteen, Users.RoomNo, Orders.MealType";

                case "Room Wise Total Price Values for Current Date":
                    return $"SELECT Users.RoomNo, SUM(Orders.SubTotal) AS Total FROM Orders INNER JOIN Users ON Orders.UserID = Users.UserID WHERE Orders.Canteen = '{canteen}' AND CAST(Orders.DateCreated AS DATE) = '{currentDate}' GROUP BY Users.RoomNo";

                default:
                    return "";
            }
        }

        private void ExecuteReportQuery(string query)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                // Clear existing data
                ReportDataGridView.DataSource = null;
                ReportDataGridView.Columns.Clear();

                // Load new data
                ReportDataGridView.DataSource = dt;

                // Adjust column headers based on the report type
                foreach (DataGridViewColumn column in ReportDataGridView.Columns)
                {
                    switch (column.HeaderText)
                    {
                        case "Canteen":
                            column.HeaderText = "Canteen Name";
                            break;
                        case "RoomNo":
                            column.HeaderText = "Room Number";
                            break;
                        case "MealType":
                            column.HeaderText = "Type of Meal";
                            break;
                        case "Quantity":
                            column.HeaderText = "Total Quantity";
                            break;
                        case "Total":
                            column.HeaderText = "Total Price";
                            break;
                    }
                }
            }
        }

        private void UserIDComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            NameTextBox.Enabled = true;
            RoleTextBox.Enabled = true;
            TelephoneTextBox.Enabled = true;
            RoomNoTextBox.Enabled = true;
            PINTextBox.Enabled = true;

            if (UserIDComboBox.SelectedIndex == -1)
                return;

            string selectedUserId = UserIDComboBox.SelectedItem.ToString();

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Name, Role, Telephone, RoomNo, PIN FROM Users WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", selectedUserId);

                try
                {
                    conn.Open();
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            NameTextBox.Text = reader["Name"].ToString();
                            RoleTextBox.Text = reader["Role"].ToString();
                            TelephoneTextBox.Text = reader["Telephone"].ToString();
                            RoomNoTextBox.Text = reader["RoomNo"].ToString();
                            PINTextBox.Text = reader["PIN"].ToString();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }

}
