using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Gadgethub.Controller;
using Gadgethub.Data;

namespace Gadgethub.Controller
{
    public class ProductsController
    {
        
        public int InsertProduct(Products product)
        {
            var supplier = new SupplierController().GetSupplierById(product.SupplierID);
            if (supplier == null)
            {
                throw new Exception("Supplier does not exist. Cannot add product.");
            }

            string query = @"INSERT INTO Products (SupplierID, ProductName, Description, Stock)
                             VALUES (@SupplierID, @ProductName, @Description, @Stock);
                             SELECT SCOPE_IDENTITY();";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SupplierID", product.SupplierID);
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Description", product.Description);
                cmd.Parameters.AddWithValue("@Stock", product.Stock);

                conn.Open();
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        // Get all products by a specific supplier
        public List<Products> GetProductsBySupplier(int supplierID)
        {
            List<Products> productList = new List<Products>();
            string query = @"SELECT * FROM Products WHERE SupplierID = @SupplierID";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@SupplierID", supplierID);
                conn.Open();

                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Products product = new Products
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            SupplierID = Convert.ToInt32(reader["SupplierID"]),
                            ProductName = reader["ProductName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Stock = Convert.ToInt32(reader["Stock"])
                        };
                        productList.Add(product);
                    }
                }
            }

            return productList;
        }

        // Get all products 
        public List<Products> GetAllProducts()
        {
            List<Products> productList = new List<Products>();
            string query = "SELECT * FROM Products";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Products product = new Products
                        {
                            ProductID = Convert.ToInt32(reader["ProductID"]),
                            SupplierID = Convert.ToInt32(reader["SupplierID"]),
                            ProductName = reader["ProductName"].ToString(),
                            Description = reader["Description"].ToString(),
                            Stock = Convert.ToInt32(reader["Stock"])
                        };
                        productList.Add(product);
                    }
                }
            }

            return productList;
        }

        // Update existing product, returns number of rows affected
        public int UpdateProduct(Products product)
        {
            string query = @"UPDATE Products 
                             SET ProductName = @ProductName, Description = @Description, Stock = @Stock
                             WHERE ProductID = @ProductID";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Description", product.Description);
                cmd.Parameters.AddWithValue("@Stock", product.Stock);
                cmd.Parameters.AddWithValue("@ProductID", product.ProductID);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        // Delete product by ID, returns number of rows affected
        public int DeleteProduct(int productID)
        {
            string query = @"DELETE FROM Products WHERE ProductID = @ProductID";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@ProductID", productID);
                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }
    }
}
    
