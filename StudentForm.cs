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
    public partial class StudentForm : Form
    {
        private string userID;
        private string connectionString = @"Data Source=WIN-UHE6FNJ5LAD\SQLEXPRESS;Initial Catalog=FoodOrderSystem;Persist Security Info=True;User ID=sa;Password=Rashmi@123;TrustServerCertificate=True"; // Connection string
        public StudentForm(string userID)
        {
            InitializeComponent();
            this.userID = userID;
            PopulateRoomNumber();
            PopulateMenus();
            PopulateComboBoxes();
        }
        private void PopulateComboBoxes()
        {
            // Hardcoded values for Canteen, MealType, and DeliveryPlace
            CanteenComboBox.Items.AddRange(new string[] { "Faculty_Canteen", "Hostel_Canteen" });
            MealTypeComboBox.Items.AddRange(new string[] { "Breakfast", "Lunch", "Dinner" });
            DeliveryPlaceComboBox.Items.AddRange(new string[] { "Faculty", "Hostel" });
        }
        private void StudentForm_Load(object sender, EventArgs e)
        {

        }
        private void PopulateRoomNumber()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT RoomNo FROM Users WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    conn.Open();
                    RoomNoTextBox.Text = cmd.ExecuteScalar().ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void PopulateMenus()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MenuType FROM Menu";
                SqlDataAdapter da = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow dr in dt.Rows)
                {
                    MenuComboBox.Items.Add(dr["MenuType"].ToString());
                }
            }
        }
        private decimal GetPriceForMenu(string menuType)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT Price FROM Menu WHERE MenuType = @MenuType";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MenuType", menuType);

                try
                {
                    conn.Open();
                    return (decimal)cmd.ExecuteScalar();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                    return 0;
                }
            }
        }
        private decimal CalculateSubTotal()
        {
            // Logic to calculate subtotal based on menu selection and quantity
            // Each menu item has a fixed price in a dictionary or fetched from database

            decimal price = GetPriceForMenu(MenuComboBox.SelectedItem.ToString());
            int quantity = int.Parse(QuantityTextBox.Text);
            return price * quantity;
        }

        private void PlaceOrderButton_Click(object sender, EventArgs e)
        {
            int menuId = GetMenuID(MenuComboBox.SelectedItem.ToString());
            if (menuId == -1)
            {
                MessageBox.Show("Invalid menu selection.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Orders (UserID, MenuID, MealType, Canteen, Quantity, SubTotal, DeliveryPlace) VALUES (@UserID, @MenuID, @MealType, @Canteen, @Quantity, @SubTotal, @DeliveryPlace)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@MenuID", menuId);
                cmd.Parameters.AddWithValue("@MealType", MealTypeComboBox.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Canteen", CanteenComboBox.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@Quantity", int.Parse(QuantityTextBox.Text));
                cmd.Parameters.AddWithValue("@SubTotal", CalculateSubTotal());
                cmd.Parameters.AddWithValue("@DeliveryPlace", DeliveryPlaceComboBox.SelectedItem.ToString());

                try
                {
                    conn.Open();
                    int result = cmd.ExecuteNonQuery();
                    if (result > 0)
                    {
                        MessageBox.Show("Order placed successfully.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private int GetMenuID(string menuType)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT MenuID FROM Menu WHERE MenuType = @MenuType";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@MenuType", menuType);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt32(result);
                    }
                    else
                    {
                        return -1;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                    return -1;
                }
            }
        }
        private void FeedbackButton_Click(object sender, EventArgs e)
        {
            FeedbackForm feedbackForm = new FeedbackForm(userID);
            feedbackForm.FormClosed += FeedbackForm_FormClosed;
            feedbackForm.Show();
            this.Hide();
        }

        private void FeedbackForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            this.Show(); 
        }
        private void LogoutButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

       
    }
}
