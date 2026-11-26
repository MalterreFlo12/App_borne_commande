using System;
using System.Collections.Generic;
using System.Text;
using MySqlConnector;

namespace Food.Data
{
    internal class Database
    {
        private const string ConnectionString =
            "Server=localhost;Database=food;Uid=root;Pwd=floflo12;";

        public static MySqlConnection GetConnection()
        {
            return new MySqlConnection(ConnectionString);
        }
    }
}
