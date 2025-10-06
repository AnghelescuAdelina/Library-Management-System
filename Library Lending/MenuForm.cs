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
    public partial class MenuForm : Form
    {
        private const string ConnectionString = (@"Data Source=..\..\Files\LibraryLending.db");
        public MenuForm()
        {
            InitializeComponent();
            LoadBooks();
        }

        private void label1_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            DialogResult check = MessageBox.Show("Are you sure you want to logout?", "Confirmation Message", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (check == DialogResult.Yes)
            {
                LoginForm lForm = new LoginForm();
                lForm.Show();
                this.Hide();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void btnReturnBook_Click(object sender, EventArgs e)
        {
            if (lvBooks.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lvBooks.SelectedItems[0];
                long bookId = long.Parse(selectedItem.Text);

                UpdateBookStatus(bookId, 0, 1);
            }
        }

        private void btnAddBooks_Click(object sender, EventArgs e)
        {
            AddBookForm addBookForm = new AddBookForm();
            addBookForm.Show();
            this.Hide();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            ReportForm reportForm = new ReportForm();
            reportForm.Show();
            this.Hide();
        }

        public void LoadBooks()
        {
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                string query = "SELECT * FROM Books";
                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        lvBooks.Items.Clear();
                        while (reader.Read())
                        {
                            ListViewItem item = new ListViewItem(reader["BookID"].ToString());
                            item.SubItems.Add(reader["Title"].ToString());
                            item.SubItems.Add(reader["Author"].ToString());
                            item.SubItems.Add(reader["Quantity"].ToString());
                            lvBooks.Items.Add(item);
                        }
                    }
                }
            }
        }
        private long GetCurrentUserId()
        {
            return CurrentUser.UserId;
        }
        private void UpdateBookStatus(long bookId, int status, int quantityChange)
        {
            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();
                using (SQLiteTransaction transaction = connection.BeginTransaction())
                {
                    string updateBookQuery = "UPDATE Books SET Quantity = Quantity + @QuantityChange WHERE BookID = @BookID";
                    using (SQLiteCommand updateBookCommand = new SQLiteCommand(updateBookQuery, connection))
                    {
                        updateBookCommand.Parameters.AddWithValue("@QuantityChange", quantityChange);
                        updateBookCommand.Parameters.AddWithValue("@BookID", bookId);
                        updateBookCommand.ExecuteNonQuery();
                    }
                    string checkLendingQuery = "SELECT COUNT(*) FROM Lending WHERE BookID = @BookID AND ReaderID = @ReaderID";
                    using (SQLiteCommand checkLendingCommand = new SQLiteCommand(checkLendingQuery, connection))
                    {
                        checkLendingCommand.Parameters.AddWithValue("@BookID", bookId);
                        checkLendingCommand.Parameters.AddWithValue("@ReaderID", GetCurrentUserId());

                        long count = (long)checkLendingCommand.ExecuteScalar();

                        if (count > 0)
                        {
                            string updateLendingQuery = "UPDATE Lending SET Status = @Status WHERE BookID = @BookID AND ReaderID = @ReaderID";
                            using (SQLiteCommand updateLendingCommand = new SQLiteCommand(updateLendingQuery, connection))
                            {
                                updateLendingCommand.Parameters.AddWithValue("@Status", status);
                                updateLendingCommand.Parameters.AddWithValue("@BookID", bookId);
                                updateLendingCommand.Parameters.AddWithValue("@ReaderID", GetCurrentUserId());
                                updateLendingCommand.ExecuteNonQuery();
                            }
                        }
                        else
                        {

                            string insertLendingQuery = "INSERT INTO Lending (BookID, ReaderID, Status) VALUES (@BookID, @ReaderID, @Status)";
                            using (SQLiteCommand insertLendingCommand = new SQLiteCommand(insertLendingQuery, connection))
                            {
                                insertLendingCommand.Parameters.AddWithValue("@BookID", bookId);
                                insertLendingCommand.Parameters.AddWithValue("@ReaderID", GetCurrentUserId());
                                insertLendingCommand.Parameters.AddWithValue("@Status", status);
                                insertLendingCommand.ExecuteNonQuery();
                            }
                        }
                    }

                    transaction.Commit();
                }
            }

            LoadBooks();
        }

        private void btnBorrowBook_Click(object sender, EventArgs e)
        {
            if (lvBooks.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lvBooks.SelectedItems[0];
                long bookId = long.Parse(selectedItem.Text);
                int quantity = int.Parse(selectedItem.SubItems[3].Text);

                if (quantity > 0)
                {
                    UpdateBookStatus(bookId, 1, -1);
                }
                else
                {
                    MessageBox.Show("No more copies available to borrow.");
                }
            }
        }

        private void MenuForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
        private int GetBorrowedBookCount()
        {
            int borrowedCount = 0;

            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM Lending WHERE Status = 'Borrowed'";

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    borrowedCount = Convert.ToInt32(command.ExecuteScalar());
                }
            }

            return borrowedCount;
        }

        private int GetReturnedBookCount()
        {
            int returnedCount = 0;

            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                string query = "SELECT COUNT(*) FROM Lending WHERE Status = 'Returned'";

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    returnedCount = Convert.ToInt32(command.ExecuteScalar());
                }
            }

            return returnedCount;
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            var statisticsForm = new StatisticsForm();
            statisticsForm.LoadStatistics(GetCurrentUserId());
            statisticsForm.Show();

        }
    }
}

