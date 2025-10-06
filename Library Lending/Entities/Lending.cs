using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Lending.Entities
{
    public class Lending
    {
        public long? BookId { get; set; }
        public long? ReaderID { get; set; }
        public string Status { get; set; }

        public Lending() { }
    }
}
