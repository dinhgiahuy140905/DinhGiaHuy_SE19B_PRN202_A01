using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;

namespace DataAccessObjects
{
    public class CustomerDAO
    {
        private static List<Customer> customers = new List<Customer>()
        {
            new Customer { CustomerID = 1, CustomerFullName = "Nguyen Van A", EmailAddress = "a@mail.com", Telephone="0123456789", CustomerBirthday = new System.DateTime(1995,1,1), Password = "pass1" },
            new Customer { CustomerID = 2, CustomerFullName = "Tran Thi B", EmailAddress = "b@mail.com", Telephone="0987654321", CustomerBirthday = new System.DateTime(1998,2,2), Password = "pass2" }
        };

        private static CustomerDAO? instance;
        private static readonly object lockObj = new();

        public static CustomerDAO Instance
        {
            get
            {
                lock (lockObj)
                {
                    instance ??= new CustomerDAO();
                    return instance;
                }
            }
        }

        public List<Customer> GetCustomers() => customers;

        public Customer? GetById(int id) => customers.SingleOrDefault(c => c.CustomerID == id);

        public void Add(Customer c)
        {
            if (customers.Any(x => x.CustomerID == c.CustomerID || x.EmailAddress == c.EmailAddress))
                throw new System.Exception("Customer exists.");
            customers.Add(c);
        }

        public void Update(Customer c)
        {
            var ex = GetById(c.CustomerID);
            if (ex == null) throw new System.Exception("Customer not found");
            ex.CustomerFullName = c.CustomerFullName;
            ex.Telephone = c.Telephone;
            ex.EmailAddress = c.EmailAddress;
            ex.CustomerBirthday = c.CustomerBirthday;
            ex.CustomerStatus = c.CustomerStatus;
            ex.Password = c.Password;
        }

        public void Delete(int id)
        {
            var ex = GetById(id);
            if (ex == null) throw new System.Exception("Customer not found");
            customers.Remove(ex);
        }
    }
}

