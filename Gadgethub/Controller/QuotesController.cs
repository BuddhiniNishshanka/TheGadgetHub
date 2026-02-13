using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using Gadgethub.Controller;
using Gadgethub.Data;

namespace Gadgethub.Controller
{
    public class QuotesController
    {

       
        public int AddQuote(Quotes quote)
        {
            string query = @"
                INSERT INTO Quotes (OrderID, SupplierID, UnitPrice)
                VALUES (@OrderID, @SupplierID, @UnitPrice);
                SELECT CAST(SCOPE_IDENTITY() AS int);";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", quote.OrderID);
                cmd.Parameters.AddWithValue("@SupplierID", quote.SupplierID);
                cmd.Parameters.AddWithValue("@UnitPrice", quote.UnitPrice);

                conn.Open();
                int insertedId = (int)cmd.ExecuteScalar();
                return insertedId;
            }
        }

        // Get all quotes
        public List<Quotes> GetAllQuotes()
        {
            List<Quotes> list = new List<Quotes>();
            string query = "SELECT * FROM Quotes";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Quotes
                        {
                            QuoteID = Convert.ToInt32(reader["QuoteID"]),
                            OrderID = Convert.ToInt32(reader["OrderID"]),
                            SupplierID = Convert.ToInt32(reader["SupplierID"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                        });
                    }
                }
            }
            return list;
        }

        // Get quotes by order ID
        public List<Quotes> GetQuotesByOrder(int orderID)
        {
            List<Quotes> list = new List<Quotes>();
            string query = "SELECT * FROM Quotes WHERE OrderID = @OrderID";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@OrderID", orderID);
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new Quotes
                        {
                            QuoteID = Convert.ToInt32(reader["QuoteID"]),
                            OrderID = Convert.ToInt32(reader["OrderID"]),
                            SupplierID = Convert.ToInt32(reader["SupplierID"]),
                            UnitPrice = Convert.ToDecimal(reader["UnitPrice"])
                        });
                    }
                }
            }
            return list;
        }

        // Delete a quote by ID
        public bool DeleteQuote(int quoteID)
        {
            string query = "DELETE FROM Quotes WHERE QuoteID = @QuoteID";

            using (SqlConnection conn = DataAccesLayer.CreateConnection())
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@QuoteID", quoteID);
                conn.Open();
                return cmd.ExecuteNonQuery() > 0;
            }
        }
    }
}
