using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Library_Lending.Entities
{
    public class CurrentUser
    {
        private static long _userId;

        public static long UserId
        {
            get { return _userId; }
            set { _userId = value; }
        }
    }
}
