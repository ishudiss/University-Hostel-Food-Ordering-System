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
    public partial class FeedbackForm : Form
    {
        private string userID;
        private string connectionString = @"Data Source=WIN-UHE6FNJ5LAD\SQLEXPRESS;Initial Catalog=FoodOrderSystem;Persist Security Info=True;User ID=sa;Password=Rashmi@123;TrustServerCertificate=True"; // Connection string to DB

        public FeedbackForm(string userID)
        {
            InitializeComponent();
            this.userID = userID;
            PopulateOrderIDComboBox();
            PopulateFeedbackCategoryComboBox();
        }

        private void PopulateOrderIDComboBox()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "SELECT OrderID FROM Orders WHERE UserID = @UserID";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                OrderIdComboBox.DisplayMember = "OrderID";
                OrderIdComboBox.ValueMember = "OrderID";
                OrderIdComboBox.DataSource = dt;
            }
        }

        private void PopulateFeedbackCategoryComboBox()
        {
            FeedbackCategoryComboBox.Items.Add("Urgent");
            FeedbackCategoryComboBox.Items.Add("Non-Urgent");
            FeedbackCategoryComboBox.Items.Add("Information");
            FeedbackCategoryComboBox.Items.Add("Suggestion");
        }
        private void FeedbackForm_Load(object sender, EventArgs e)
        {

        }

        private void SubmitButton_Click(object sender, EventArgs e)
        {
            string feedbackText = FeedbackTextBox.Text;
            string feedbackCategory = FeedbackCategoryComboBox.SelectedItem.ToString();
            int orderID = Convert.ToInt32(OrderIdComboBox.SelectedValue);

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                string query = "INSERT INTO Feedback (OrderID, FeedbackText, Category) VALUES (@OrderID, @FeedbackText, @Category)";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                cmd.Parameters.AddWithValue("@FeedbackText", feedbackText);
                cmd.Parameters.AddWithValue("@Category", feedbackCategory);

                try
                {
                    conn.Open();
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Feedback submitted successfully.");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }
}
