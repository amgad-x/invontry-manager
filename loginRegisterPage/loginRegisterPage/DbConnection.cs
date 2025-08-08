using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MySql.Data.MySqlClient;  // Import MySQL connector for .NET

namespace loginRegisterPage
{
    // This class manages the database connection for the application
    public class DbConnection
    {
        // Connection string for MySQL database       
        private static string connectionString = "server=127.0.0.1;user=root;password=87654321;database=loginregisterdb;";

        // Method to create and return a new MySqlConnection object
        public static MySqlConnection GetConnection()
        {
           
            return new MySqlConnection(connectionString);
        }
    }

}

