using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Services;
using Gadgethub.Controller;
using Gadgethub.Data;

namespace Gadgethub
{
    /// <summary>
    /// Summary description for GadgetWebService
    /// </summary>
    [WebService(Namespace = "http://tempuri.org/")]
    [WebServiceBinding(ConformsTo = WsiProfiles.BasicProfile1_1)]
    [System.ComponentModel.ToolboxItem(false)]
    // To allow this Web Service to be called from script, using ASP.NET AJAX, uncomment the following line. 
    // [System.Web.Script.Services.ScriptService]
    public class GadgetWebService : System.Web.Services.WebService
    {
        // ======= SUPPLIERS =======
        [WebMethod]
        public int RegisterSupplier(string username, string password, string companyName, string email)
        {
            var supplier = new Suppliers
            {
                Username = username,
                Password = password,
                CompanyName = companyName,
                Email = email
            };
            return new SupplierController().RegisterSupplier(supplier);
        }

        [WebMethod]
        public Suppliers LoginSupplier(string username, string password)
        {
            return new SupplierController().LoginSupplier(username, password);
        }

        [WebMethod]
        public List<Suppliers> GetAllSuppliers()
        {
            return new SupplierController().GetAllSuppliers();
        }

        [WebMethod]
        public Suppliers GetSupplierById(int supplierID)
        {
            return new SupplierController().GetSupplierById(supplierID);
        }

        [WebMethod]
        public bool DeleteSupplier(int supplierID)
        {
            return new SupplierController().DeleteSupplier(supplierID);
        }

        // ======= PRODUCTS =======
        [WebMethod]
        public int InsertProduct(int supplierID, string productName, string description, int stock)
        {
            var product = new Products
            {
                SupplierID = supplierID,
                ProductName = productName,
                Description = description,
                Stock = stock
            };
            return new ProductsController().InsertProduct(product);
        }

        [WebMethod]
        public List<Products> GetAllProducts()
        {
            return new ProductsController().GetAllProducts();
        }

        [WebMethod]
        public int UpdateProduct(int productID, string productName, string description, int stock)
        {
            var product = new Products
            {
                ProductID = productID,
                ProductName = productName,
                Description = description,
                Stock = stock
            };
            return new ProductsController().UpdateProduct(product);
        }

        [WebMethod]
        public int DeleteProduct(int productID)
        {
            return new ProductsController().DeleteProduct(productID);
        }

        [WebMethod]
        public List<Products> GetProductsBySupplier(int supplierID)
        {
            return new ProductsController().GetProductsBySupplier(supplierID);
        }

        // ======= ORDERS =======
        [WebMethod]
        public int PlaceOrder(int productID, int supplierID, int quantity, string status)
        {
            var order = new Orders
            {
                ProductID = productID,
                SupplierID = supplierID,
                Quantity = quantity,
                Status = status
            };
            return new OrdersController().PlaceOrder(order);
        }

        [WebMethod]
        public List<Orders> GetAllOrders()
        {
            return new OrdersController().GetAllOrders();
        }
        [WebMethod]
        public List<Orders> GetOrdersBySupplier(int supplierID)
        {
            return new OrdersController().GetOrdersBySupplier(supplierID);
        }

        [WebMethod]
        public int UpdateOrderStatus(int orderId, string status)
        {
            using (SqlConnection con = DataAccesLayer.CreateConnection())
            {
                string query = "UPDATE Orders SET Status = @Status WHERE OrderID = @OrderID";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@OrderID", orderId);
                con.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected;
            }
        }

        // ======= CONFIRMED ORDERS =======

        [WebMethod]
        public int ConfirmOrder(int orderId, int productId, int supplierId, int quantity, decimal unitPrice)
        {
            ConfirmOrderController controller = new ConfirmOrderController();
            ConfirmedOrders confirmed = new ConfirmedOrders
            {
                OrderID = orderId,
                ProductID = productId,
                SupplierID = supplierId,
                Quantity = quantity,
                UnitPrice = unitPrice
            };
            return controller.ConfirmOrder(confirmed);
        }
        [WebMethod]
        public int ConfirmOrderWeb(int orderId, int productId, int supplierId, int quantity, decimal unitPrice)
        {
            ConfirmedOrders confirmed = new ConfirmedOrders
            {
                OrderID = orderId,
                ProductID = productId,
                SupplierID = supplierId,
                Quantity = quantity,
                UnitPrice = unitPrice
            };


            ConfirmOrderController controller = new ConfirmOrderController();
            return controller.ConfirmOrder(confirmed);
        }

        [WebMethod]
        public List<ConfirmedOrders> GetAllConfirmedOrders()
        {
            return new ConfirmOrderController().GetAllConfirmedOrders();
        }


        [WebMethod]
        public List<ConfirmedOrders> GetConfirmedOrdersBySupplier(int supplierID)
        {
            return new OrdersController().GetConfirmedOrdersBySupplier(supplierID);
        }


        // ======= QUOTES =======

        [WebMethod]
        public int AddQuote(int orderID, int supplierID, decimal unitPrice)
        {
            var quote = new Quotes
            {
                OrderID = orderID,
                SupplierID = supplierID,
                UnitPrice = unitPrice
            };
            return new QuotesController().AddQuote(quote);
        }


        [WebMethod]
        public List<Quotes> GetAllQuotes()
        {
            return new QuotesController().GetAllQuotes();
        }

        [WebMethod]
        public List<Quotes> GetQuotesByOrder(int orderID)
        {
            return new QuotesController().GetQuotesByOrder(orderID);
        }

        [WebMethod]
        public bool DeleteQuote(int quoteID)
        {
            return new QuotesController().DeleteQuote(quoteID);
        }

        [WebMethod]
        public List<Orders> GetQuotedOrdersWithUnitPrice()
        {
            return new OrdersController().GetQuotedOrdersWithUnitPrice();
        }


    }
}
