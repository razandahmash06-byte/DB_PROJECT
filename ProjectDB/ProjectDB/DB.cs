using System;
using System.Data;
using Oracle.ManagedDataAccess.Client;

namespace ProjectDB
{
    public class DB
    {
       
        private static string connectionString = "User Id=Reading; Password=password; Data Source=;";

        public static OracleConnection GetConnection()
        {
            return new OracleConnection(connectionString);
        }
    }
}