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
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void LogibButton_Click(object sender, EventArgs e)
        {
            string userID = UserIDTextBox.Text;
            string pin = PINTextBox.Text;

            if (ValidateCredentials(userID, pin))
            {
                string role = GetUserRole(userID);
                NavigateToAppropriateForm(role);
            }
            else
            {
                MessageBox.Show("Invalid UserID or PIN. Please try again.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private bool ValidateCredentials(string userID, string pin)
        {
            bool isValid = false;

            string connectionString = @"Data Source=WIN-UHE6FNJ5LAD\SQLEXPRESS;Initial Catalog=FoodOrderSystem;Persist Security Info=True;User ID=sa;Password=Rashmi@123;TrustServerCertificate=True"; // Connection string
            string query = "SELECT COUNT(1) FROM Users WHERE UserID = @UserID AND PIN = @PIN";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);
                cmd.Parameters.AddWithValue("@PIN", pin);

                try
                {
                    conn.Open();
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    if (count == 1)
                    {
                        isValid = true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }

            return isValid;
        }

        private string GetUserRole(string userID)
        {
            string role = "";
            string connectionString = @"Data Source=WIN-UHE6FNJ5LAD\SQLEXPRESS;Initial Catalog=FoodOrderSystem;Persist Security Info=True;User ID=sa;Password=Rashmi@123;TrustServerCertificate=True"; //Connection string
            string query = "SELECT Role FROM Users WHERE UserID = @UserID";

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@UserID", userID);

                try
                {
                    conn.Open();
                    role = cmd.ExecuteScalar().ToString();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }

            return role;
        }

        private void NavigateToAppropriateForm(string role)
        {
            this.Hide(); // Hide LoginForm

            if (role == "Student")
            {
                StudentForm studentForm = new StudentForm(UserIDTextBox.Text);
                studentForm.FormClosed += StudentForm_FormClosed; // Subscribe to the FormClosed event
                studentForm.Show(); // Show StudentForm
            }
            else if (role == "Admin")
            {
                AdminForm adminForm = new AdminForm(); // Assuming AdminForm is the name of your admin form
                adminForm.FormClosed += AdminForm_FormClosed; // Subscribe to the FormClosed event
                adminForm.Show(); // Show AdminForm
            }
        }

        private void StudentForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ClearTextFields();
            this.Show(); // Show LoginForm when StudentForm is closed
        }

        private void AdminForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            ClearTextFields();
            this.Show(); // Show LoginForm when AdminForm is closed
        }

        private void ClearTextFields()
        {
            // Clear the textboxes. 
            UserIDTextBox.Text = string.Empty;
            PINTextBox.Text = string.Empty;
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
