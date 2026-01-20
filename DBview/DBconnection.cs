using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DBview
{
    internal class DBconnection
    {
        public static SqlConnection conn_DB()
        {
            string connectionString = "Data Source=.\\SQLExpress; Initial Catalog=Northwind;" +
            " Integrated Security=True; Encrypt=False;";
            SqlConnection conn = new SqlConnection(connectionString);
            conn.Open();

            return conn;
        }
    }
}
