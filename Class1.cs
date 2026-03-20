using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace PriceCheck
{
    internal class Class1
    {
        public string dbconnect()
        {
            string con = "Data Source=ARCHIE\\SQLEXPRESS;Initial Catalog=PriceCheck;Integrated Security=True";
            return con;
        }
    }
}
