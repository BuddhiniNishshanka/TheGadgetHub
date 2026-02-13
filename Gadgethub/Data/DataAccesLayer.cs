using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;

namespace Gadgethub.Data
{
    public class DataAccesLayer
    {
        public static SqlConnection CreateConnection()
        {
            string connectionString = @"Data Source=BUDDHINI\SQLEXPRESS;Database=Gadget_DB;Trusted_Connection=True;";
            return new SqlConnection(connectionString);
        }
    }
}