using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.StartPanel;

namespace Library_Lending.Entities
{
    public class Book
    {
        public long? BookId { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }
        public int Quantity { get; set; }   

        public Book(string title, string author, int quantity)
        {
            Title = title;
            Author = author;
            Quantity = quantity;
        }
        public Book() { }
        public Book(long bookId, string title,string author, int quantity)
            : this(title, author, quantity)
        {
            BookId = bookId;
        }
    }
}
