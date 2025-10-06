using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Lending.Entities
{
    public class Reader
    {
        public long? ReaderId { get; set; }
        public string EmailAddress { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }

    
        public Reader(string emailAddress, string username, string password) {
            EmailAddress = emailAddress; 
            Username = username;
            Password = password;
        }
        public Reader(long readerId, string emailAddress, string username, string password)
            : this(emailAddress, username, password)
        {
            ReaderId = readerId;
        }
    }


}
