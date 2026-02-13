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
    public class OrdersController
    {
  
            
            public int PlaceOrder(Orders order)
            {
                string query = @"
                INSERT INTO Orders (ProductID, SupplierID, Quantity, Status)
                VALUES (@ProductID, @SupplierID, @Quantity, @Status);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

                using (SqlConnection conn = DataAccesLayer.CreateConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ProductID", order.ProductID);
                    cmd.Parameters.AddWithValue("@SupplierID", order.SupplierID);
                    cmd.Parameters.AddWithValue("@Quantity", order.Quantity);
                    cmd.Parameters.AddWithValue("@Status", order.Status);

                    conn.Open();
                    int insertedOrderId = (int)cmd.ExecuteScalar(); 
                    return insertedOrderId;
                }
            }

            public int ConfirmOrder(ConfirmedOrders confirmed)
            {
                SqlConnection con = DataAccesLayer.CreateConnection();
                con.Open();

                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    // Insert into ConfirmedOrders
                    string insertQuery = @"INSERT INTO ConfirmedOrders (OrderID, ProductID, SupplierID, Quantity, UnitPrice)
                                       VALUES (@OrderID, @ProductID, @SupplierID, @Quantity, @UnitPrice)";
                    SqlCommand insertCmd = new SqlCommand(insertQuery, con, transaction);
                    insertCmd.Parameters.AddWithValue("@OrderID", confirmed.OrderID);
                    insertCmd.Parameters.AddWithValue("@ProductID", confirmed.ProductID);
                    insertCmd.Parameters.AddWithValue("@SupplierID", confirmed.SupplierID);
                    insertCmd.Parameters.AddWithValue("@Quantity", confirmed.Quantity);
                    insertCmd.Parameters.AddWithValue("@UnitPrice", confirmed.UnitPrice);
                    insertCmd.ExecuteNonQuery();

                    // Update product stock
                    string stockUpdateQuery = @"UPDATE Products SET Stock = Stock - @Quantity WHERE ProductID = @ProductID";
                    SqlCommand stockCmd = new SqlCommand(stockUpdateQuery, con, transaction);
                    stockCmd.Parameters.AddWithValue("@Quantity", confirmed.Quantity);
                    stockCmd.Parameters.AddWithValue("@ProductID", confirmed.ProductID);
                    stockCmd.ExecuteNonQuery();

                    // Update order status
                    string statusQuery = @"UPDATE Orders SET Status = 'Confirmed' WHERE OrderID = @OrderID";
                    SqlCommand statusCmd = new SqlCommand(statusQuery, con, transaction);
                    statusCmd.Parameters.AddWithValue("@OrderID", confirmed.OrderID);
                    statusCmd.ExecuteNonQuery();

                    transaction.Commit();
                    return 1;
                }
                catch
                {
                    transaction.Rollback();
                    return 0;
                }
                finally
                {
                    con.Close();
                }
            }

            // View all confirmed orders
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
                        ProductName = row["ProductName"].ToString(),
                        CompanyName = row["CompanyName"].ToString()
                    });
                }

                return list;
            }
            
            // View confirmed orders by supplier
            public List<ConfirmedOrders> GetConfirmedOrdersBySupplier(int supplierID)
            {
                List<ConfirmedOrders> list = new List<ConfirmedOrders>();
                SqlConnection con = DataAccesLayer.CreateConnection();
                string query = @"
                SELECT c.ConfirmID, c.OrderID, c.ProductID, c.SupplierID, c.Quantity, c.UnitPrice, 
                       (c.Quantity * c.UnitPrice) AS TotalAmount,
                       p.ProductName, s.CompanyName
                FROM ConfirmedOrders c
                INNER JOIN Products p ON c.ProductID = p.ProductID
                INNER JOIN Suppliers s ON c.SupplierID = s.SupplierID
                WHERE c.SupplierID = @SupplierID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SupplierID", supplierID);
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
                        ProductName = row["ProductName"].ToString(),
                        CompanyName = row["CompanyName"].ToString()
                    });
                }

                return list;
            }

            // Get all orders 
            public List<Orders> GetAllOrders()
            {
            List<Orders> list = new List<Orders>();
            SqlConnection con = DataAccesLayer.CreateConnection();
            string query = @"
        SELECT o.OrderID, o.ProductID, o.SupplierID, o.Quantity, o.Status, 
               p.ProductName
        FROM Orders o
        INNER JOIN Products p ON o.ProductID = p.ProductID";

            SqlCommand cmd = new SqlCommand(query, con);
            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            foreach (DataRow row in dt.Rows)
            {
                list.Add(new Orders
                {
                    OrderID = Convert.ToInt32(row["OrderID"]),
                    ProductID = Convert.ToInt32(row["ProductID"]),
                    SupplierID = Convert.ToInt32(row["SupplierID"]),
                    Quantity = Convert.ToInt32(row["Quantity"]),
                    Status = row["Status"].ToString(),
                    ProductName = row["ProductName"].ToString() 
                });
            }

            return list;
        }

        // Get orders by supplier
        public List<Orders> GetOrdersBySupplier(int supplierID)
        {
            List<Orders> list = new List<Orders>();
            using (SqlConnection con = DataAccesLayer.CreateConnection())
            {
                string query = @"
            SELECT o.OrderID, o.ProductID, o.SupplierID, o.Quantity, o.Status,
                   p.ProductName  -- Join to get product name
            FROM Orders o
            INNER JOIN Products p ON o.ProductID = p.ProductID
            WHERE o.SupplierID = @SupplierID";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@SupplierID", supplierID);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new Orders
                    {
                        OrderID = Convert.ToInt32(row["OrderID"]),
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        SupplierID = Convert.ToInt32(row["SupplierID"]),
                        Quantity = Convert.ToInt32(row["Quantity"]),
                        Status = row["Status"].ToString(),
                        ProductName = row["ProductName"].ToString()  
                    });
                }
            }
            return list;
        }


        // Update order status
        public int UpdateOrderStatus(int orderID, string status)
            {
                string query = @"UPDATE Orders SET Status = @Status WHERE OrderID = @OrderID";

                using (SqlConnection conn = DataAccesLayer.CreateConnection())
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@OrderID", orderID);

                    conn.Open();
                    return cmd.ExecuteNonQuery();
                }
            }
        public List<Orders> GetQuotedOrdersWithUnitPrice()
        {
            List<Orders> list = new List<Orders>();
            using (SqlConnection con = DataAccesLayer.CreateConnection())
            {
                string query = @"
            SELECT o.OrderID, o.ProductID, p.ProductName, o.SupplierID, o.Quantity, o.Status, q.UnitPrice
            FROM Orders o
            INNER JOIN Products p ON o.ProductID = p.ProductID
            LEFT JOIN Quotes q ON o.OrderID = q.OrderID AND o.SupplierID = q.SupplierID
            WHERE o.Status = 'Quoted'";

                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                foreach (DataRow row in dt.Rows)
                {
                    list.Add(new Orders
                    {
                        OrderID = Convert.ToInt32(row["OrderID"]),
                        ProductID = Convert.ToInt32(row["ProductID"]),
                        ProductName = row["ProductName"].ToString(),
                        SupplierID = Convert.ToInt32(row["SupplierID"]),
                        Quantity = Convert.ToInt32(row["Quantity"]),
                        Status = row["Status"].ToString(),
                        UnitPrice = row["UnitPrice"] == DBNull.Value ? 0 : Convert.ToDecimal(row["UnitPrice"])
                    });
                }
            }
            return list;
        }


    }
    } 

