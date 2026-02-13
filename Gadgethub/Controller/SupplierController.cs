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
    public class SupplierController
    {
        // Register new supplier
        public int RegisterSupplier(Suppliers supplier)
        {
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = @"INSERT INTO Suppliers (Username, Password, CompanyName, Email)
                             VALUES (@Username, @Password, @CompanyName, @Email)";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", supplier.Username);
            cmd.Parameters.AddWithValue("@Password", supplier.Password);
            cmd.Parameters.AddWithValue("@CompanyName", supplier.CompanyName);
            cmd.Parameters.AddWithValue("@Email", supplier.Email);

            con.Open();
            int result = cmd.ExecuteNonQuery();
            con.Close();
            return result;
        }

        // Login validation
        public Suppliers LoginSupplier(string username, string password)
        {
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = @"SELECT * FROM Suppliers WHERE Username = @Username AND Password = @Password";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Username", username);
            cmd.Parameters.AddWithValue("@Password", password);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Suppliers
                {
                    SupplierID = Convert.ToInt32(row["SupplierID"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(),
                    CompanyName = row["CompanyName"].ToString(),
                    Email = row["Email"].ToString()
                };
            }

            return null;
        }

        // Get all suppliers
        public List<Suppliers> GetAllSuppliers()
        {
            List<Suppliers> list = new List<Suppliers>();
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = "SELECT * FROM Suppliers";
            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Suppliers
                {
                    SupplierID = Convert.ToInt32(row["SupplierID"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(),
                    CompanyName = row["CompanyName"].ToString(),
                    Email = row["Email"].ToString()
                });
            }

            return list;
        }

        // Get supplier by ID
        public Suppliers GetSupplierById(int supplierID)
        {
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = "SELECT * FROM Suppliers WHERE SupplierID = @SupplierID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@SupplierID", supplierID);

            DataTable dt = new DataTable();
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            da.Fill(dt);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                return new Suppliers
                {
                    SupplierID = Convert.ToInt32(row["SupplierID"]),
                    Username = row["Username"].ToString(),
                    Password = row["Password"].ToString(),
                    CompanyName = row["CompanyName"].ToString(),
                    Email = row["Email"].ToString()
                };
            }

            return null;
        }

        // Optional: Delete supplier (Admin use)
        public bool DeleteSupplier(int supplierID)
        {
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = "DELETE FROM Suppliers WHERE SupplierID = @SupplierID";
            SqlCommand cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@SupplierID", supplierID);

            con.Open();
            int rowsAffected = cmd.ExecuteNonQuery();
            con.Close();

            return rowsAffected > 0;
        }
    }


}

