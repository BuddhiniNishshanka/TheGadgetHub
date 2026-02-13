using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gadgethub.Model
{
    public class Products
    {
        public int ProductID { get; set; }
        public int SupplierID { get; set; }
        public string ProductName { get; set; }
        public string Description { get; set; }
        public int Stock { get; set; }
    }
}