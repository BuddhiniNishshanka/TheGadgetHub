using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gadgethub.Model
{
    public class ConfirmedOrders
    {
        public int ConfirmID { get; set; }
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public int SupplierID { get; set; }
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal TotalAmount { get; set; }
        public string ProductName { get; set; }

        public string CompanyName { get; set; }
    }
}