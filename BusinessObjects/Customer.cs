using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;



namespace BusinessObjects
{
    public class Customer
    {
        public int CustomerID { get; set; }
        public string CustomerFullName { get; set; } = string.Empty;
        public string Telephone { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public DateTime CustomerBirthday { get; set; }
        public int CustomerStatus { get; set; } = 1; // 1 active, 2 deleted
        public string Password { get; set; } = string.Empty;
    }
}

