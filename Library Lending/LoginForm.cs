using Library_Lending.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace Library_Lending
{
    public partial class LoginForm : Form
    {
        private const string ConnectionString = (@"Data Source=..\..\Files\LibraryLending.db");
        public LoginForm()
        {
            InitializeComponent();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnSignUp_Click(object sender, EventArgs e)
        {
            RegisterForm registerForm = new RegisterForm();
            registerForm.Show();
            this.Hide();
        }

        private void cbPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbPassword_Login.PasswordChar = cbPassword.Checked ? '\0' : '*';
        }

        private long? ValidateUser(string username, string password)
        {
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string query = "SELECT Id FROM Users WHERE Username = @username AND Password = @password";

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@username", username);
                    command.Parameters.AddWithValue("@password", password);

                    object result = command.ExecuteScalar();
                    if (result != null)
                    {
                        return Convert.ToInt64(result);
                    }
                    else
                    {
                        return null;
                    }


                }
            }
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(tbUsername_Login.Text) || string.IsNullOrWhiteSpace(tbPassword_Login.Text))
            {
                MessageBox.Show("Please fill all blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string username = tbUsername_Login.Text;
            string password = tbPassword_Login.Text;

            long? userId = ValidateUser(username, password);
            if (userId.HasValue)
            {
                CurrentUser.UserId = userId.Value;

                MenuForm menuForm = new MenuForm();
                menuForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Invalid username or password", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
