using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Gadgethub.Controller;
using Gadgethub.Data;

namespace Gadgethub.Controller
{
    public class CustomerController
    {
        public int RegisterCustomer(Customers customer)
        {
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = @"INSERT INTO Customers (Username, Password, Email, FullName)
                             VALUES (@Username, @Password, @Email, @FullName)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", customer.Username);
            cmd.Parameters.AddWithValue("@Password", customer.Password);
            cmd.Parameters.AddWithValue("@Email", customer.Email);
            cmd.Parameters.AddWithValue("@FullName", customer.FullName);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        public Customers LoginCustomer(string username, string password)
        {
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = "SELECT * FROM Customers WHERE Username = @Username AND Password = @Password";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Customers
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(),
                    Email = row["Email"].ToString(),
                    FullName = row["FullName"].ToString()
                };
            }

            return null;
        }

        public List<Customers> GetAllCustomers()
        {
            List<Customers> list = new List<Customers>();
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = "SELECT * FROM Customers";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Customers
                {
                    CustomerID = Convert.ToInt32(row["CustomerID"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(),
                    Email = row["Email"].ToString(),
                    FullName = row["FullName"].ToString()
                });
            }

            return list;
        }
    }
}
