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
    public class ConfirmOrderController
    {
        public int ConfirmOrder(ConfirmedOrders confirmed)
        {
            SqlConnection con = DataAccesLayer.CreateConnection();
            con.Open();

            SqlTransaction transaction = con.BeginTransaction();

            try
            {

                string stockCheckQuery = @"SELECT Stock FROM Products WHERE ProductID = @ProductID";
                using (SqlCommand stockCheckCmd = new SqlCommand(stockCheckQuery, con, transaction))
                {
                    stockCheckCmd.Parameters.AddWithValue("@ProductID", confirmed.ProductID);
                    int currentStock = Convert.ToInt32(stockCheckCmd.ExecuteScalar());

                    if (currentStock < confirmed.Quantity)
                    {
                        transaction.Rollback();
                        throw new Exception("Not enough stock available for this product.");
                    }
                }


                string insertQuery = @"INSERT INTO ConfirmedOrders (OrderID, ProductID, SupplierID, Quantity, UnitPrice)
                                       VALUES (@OrderID, @ProductID, @SupplierID, @Quantity, @UnitPrice)";
                using (SqlCommand insertCmd = new SqlCommand(insertQuery, con, transaction))
                {
                    insertCmd.Parameters.AddWithValue("@OrderID", confirmed.OrderID);
                    insertCmd.Parameters.AddWithValue("@ProductID", confirmed.ProductID);
                    insertCmd.Parameters.AddWithValue("@SupplierID", confirmed.SupplierID);
                    insertCmd.Parameters.AddWithValue("@Quantity", confirmed.Quantity);
                    insertCmd.Parameters.AddWithValue("@UnitPrice", confirmed.UnitPrice);
                    insertCmd.ExecuteNonQuery();
                }


                string stockUpdateQuery = @"UPDATE Products SET Stock = Stock - @Quantity WHERE ProductID = @ProductID";
                using (SqlCommand stockCmd = new SqlCommand(stockUpdateQuery, con, transaction))
                {
                    stockCmd.Parameters.AddWithValue("@Quantity", confirmed.Quantity);
                    stockCmd.Parameters.AddWithValue("@ProductID", confirmed.ProductID);
                    stockCmd.ExecuteNonQuery();
                }


                string statusQuery = @"UPDATE Orders SET Status = 'Confirmed' WHERE OrderID = @OrderID";
                using (SqlCommand statusCmd = new SqlCommand(statusQuery, con, transaction))
                {
                    statusCmd.Parameters.AddWithValue("@OrderID", confirmed.OrderID);
                    statusCmd.ExecuteNonQuery();
                }

                transaction.Commit();
                return 1;
            }
            catch (Exception ex)
            {
                transaction.Rollback();

                return 0;
            }
            finally
            {
                con.Close();
            }
        }


        public List<ConfirmedOrders> GetAllConfirmedOrders()
        {
            List<ConfirmedOrders> list = new List<ConfirmedOrders>();
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = @"
                SELECT c.ConfirmID, c.OrderID, c.ProductID, c.SupplierID, c.Quantity, c.UnitPrice, 
                       (c.Quantity * c.UnitPrice) AS TotalAmount,
                       p.ProductName, s.CompanyName
                FROM ConfirmedOrders c
                INNER JOIN Products p ON c.ProductID = p.ProductID
                INNER JOIN Suppliers s ON c.SupplierID = s.SupplierID";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new ConfirmedOrders
                {
                    ConfirmID = Convert.ToInt32(row["ConfirmID"]),
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    SupplierID = Convert.ToInt32(row["SupplierID"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    UnitPrice = Convert.ToDecimal(row["UnitPrice"]),
                    TotalAmount = Convert.ToDecimal(row["TotalAmount"]),
                    ProductName = row["ProductName"].ToString(),
                    CompanyName = row["CompanyName"].ToString()
                });
            }

            return list;
        }
    }
}