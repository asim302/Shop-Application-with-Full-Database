using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shop_With_Full_Database
{
    internal class Util
    {
        public static string DBConnection()
        {
            // Connection String
            //string connection = "Server = localhost; Database = Layered_Shop_Database; Trusted_Connection = True";


            return "Server=localhost;Database=Layered_Shop_Database;Trusted_Connection=True;";
        }


        

    }
    
}
