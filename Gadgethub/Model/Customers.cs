using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Gadgethub.Model
{
    public class Customers
    {
        public int CustomerID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
    }
}