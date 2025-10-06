using Library_Lending.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library_Lending
{
    public partial class RegisterForm : Form
    {
        private const string ConnectionString =(@"Data Source=..\..\Files\LibraryLending.db");
        private readonly List<Reader> _readers;
        public RegisterForm()
        {
            InitializeComponent();
            _readers = new List<Reader>();
        }

        private void btnSignIn_Click(object sender, EventArgs e)
        {
            LoginForm loginForm = new LoginForm();
            loginForm.Show();
            this.Hide();
        }

        private void lblClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
        private bool UsernameOrEmailExist(string username, string email)
        {
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string queryUsername = "SELECT COUNT(*) FROM Users WHERE Username = @username";
                using (SQLiteCommand commandUsername = new SQLiteCommand(queryUsername, connection))
                {
                    commandUsername.Parameters.AddWithValue("@username", username);
                    int usernameCount = Convert.ToInt32(commandUsername.ExecuteScalar());
                    if (usernameCount > 0)
                    {
                        return true;
                    }
                }

                string queryEmail = "SELECT COUNT(*) FROM Users WHERE EmailAddress = @email";
                using (SQLiteCommand commandEmail = new SQLiteCommand(queryEmail, connection))
                {
                    commandEmail.Parameters.AddWithValue("@email", email);
                    int emailCount = Convert.ToInt32(commandEmail.ExecuteScalar());
                    if (emailCount > 0)
                    {
                        return true; 
                    }
                }
            }

            return false;
        }

        private void AddReader(Reader reader)
        {
            if (UsernameOrEmailExist(reader.Username, reader.EmailAddress))
            {
                MessageBox.Show("Username or email address already exists. Please choose a different one.", "Registration Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return; 
            }

            var query = "insert into Users(EmailAddress, Username, Password)" +
                " values(@emailAddress,@username,@password); " +
                "SELECT last_insert_rowid()";

            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@emailAddress", reader.EmailAddress);
                command.Parameters.AddWithValue("@username", reader.Username);
                command.Parameters.AddWithValue("@password", reader.Password);

                reader.ReaderId = (long)command.ExecuteScalar();

                _readers.Add(reader);
                MessageBox.Show("Registration successful! You can now log in with your new account.", "Registration Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
               
                tbRegisterEmail.Clear();
                tbRegisterUsername.Clear();
                tbRegisterPassword.Clear();
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (tbRegisterEmail.Text == "" || tbRegisterUsername.Text == "" || tbRegisterPassword.Text == "")
            {
                MessageBox.Show("Please fill in all the blank fields", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var emailAddress = tbRegisterEmail.Text;
            var username = tbRegisterUsername.Text;
            var password = tbRegisterPassword.Text;

            var reader = new Reader(emailAddress, username, password);

            try
            {
                AddReader(reader);

            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred while registering: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void cbRegisterPassword_CheckedChanged(object sender, EventArgs e)
        {
            tbRegisterPassword.PasswordChar= cbRegisterPassword.Checked ? '\0' : '*';
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
