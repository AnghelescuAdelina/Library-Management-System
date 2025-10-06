using Library_Lending.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Serialization;

namespace Library_Lending
{
    public partial class AddBookForm : Form
    {
        private const string ConnectionString = (@"Data Source=..\..\Files\LibraryLending.db");
        private List<Book> _books;

        public AddBookForm()
        {
            InitializeComponent();
            _books = new List<Book>();
        }


        private void btnMoreOptions_Click(object sender, EventArgs e)
        {
            cmsOptions.Show(btnMoreOptions, 0, 0);
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            MenuForm menuForm = new MenuForm();
            menuForm.Show();
            this.Hide();
        }

        private void DisplayBooks()
        {
            lvBooks.Items.Clear();

            foreach (Book book in _books)
            {
                var listViewItem = new ListViewItem(book.Title);
                listViewItem.SubItems.Add(book.Author);
                listViewItem.SubItems.Add(book.Quantity.ToString());

                listViewItem.Tag = book;
                lvBooks.Items.Add(listViewItem);
            }
        }

        private void AddBook(Book book)
        {
            var query = "insert into Books(Title, Author, Quantity)" +
                " values(@title,@author,@quantity); " +
                "SELECT last_insert_rowid()";

            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                var command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@title", book.Title);
                command.Parameters.AddWithValue("author", book.Author);
                command.Parameters.AddWithValue("@quantity", book.Quantity);

                book.BookId = (long)command.ExecuteScalar();

                _books.Add(book);
            }
        }

        private void btnAddBook_Click(object sender, EventArgs e)
        {
            var title = tbBookTitle.Text;
            var author = tbAuthor.Text;
            var quantityText = tbQuantity.Text;

            if (int.TryParse(quantityText, out int quantity))
            {
                var book = new Book(title, author, quantity);

                try
                {
                    AddBook(book);
                    DisplayBooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid number for quantity.");
            }

        }

        private void LoadBooks()
        {
            const string query = "SELECT * FROM Books";

            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                var command = new SQLiteCommand(query, connection);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        long id = (long)reader["BookID"];
                        string title = (string)reader["Title"];
                        string author = (string)reader["Author"];
                        int quantity = (int)(long)reader["Quantity"];

                        Book book = new Book(id, title, author, quantity);
                        _books.Add(book);
                    }
                }
            }
        }

        private void AddBookForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadBooks();
                DisplayBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void DeleteBook(Book book)
        {
            const string query = "DELETE FROM Books where BookID = @id";

            using (SQLiteConnection connection = new SQLiteConnection(ConnectionString))
            {
                connection.Open();

                SQLiteCommand command = new SQLiteCommand(query, connection);
                command.Parameters.AddWithValue("@id", book.BookId);

                command.ExecuteNonQuery();

                _books.Remove(book);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (lvBooks.SelectedItems.Count == 0)
            {
                MessageBox.Show("Choose a book");
                return;
            }

            if (MessageBox.Show("Are you sure?", "Delete book", MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning) == DialogResult.Yes)
            {
                try
                {
                    ListViewItem selectedItem = lvBooks.SelectedItems[0];
                    Book book = (Book)selectedItem.Tag;

                    DeleteBook(book);
                    DisplayBooks();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message);
                }
            }
        }

        private void serializeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));

            try
            {
                using (FileStream stream = File.Create("SerializedXML.xml"))
                {
                    serializer.Serialize(stream, _books);
                }

                MessageBox.Show("Books serialized and written to binary file successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error serializing books: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void deserializeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            XmlSerializer serializer = new XmlSerializer(typeof(List<Book>));
            try
            {
               
                using (FileStream stream = File.OpenRead("SerializedXML.xml"))
            {
                _books = (List<Book>)serializer.Deserialize(stream);
                DisplayBooks();
            }


                MessageBox.Show("Lendings deserialized and written to text file successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (FileNotFoundException)
            {
                MessageBox.Show("The lendings binary file does not exist.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deserializing lendings: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
