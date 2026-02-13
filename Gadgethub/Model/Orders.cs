using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gadgethub.Model
{
    public class Orders
    {
        public int OrderID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int SupplierID { get; set; }
        public int Quantity { get; set; }
        public string Status { get; set; }
        public decimal UnitPrice { get; set; }

    }
}