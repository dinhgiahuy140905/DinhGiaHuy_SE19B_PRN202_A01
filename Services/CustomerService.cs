using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BusinessObjects;
using Repositories;

namespace Services
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _repo;

        public CustomerService()
        {
            _repo = new CustomerRepository();
        }

        public List<Customer> GetCustomers(string? keyword = null)
            => _repo.GetCustomers(keyword);

        public Customer? GetById(int id)
            => _repo.GetById(id);

        public void Add(Customer customer)
            => _repo.Add(customer);

        public void Update(Customer customer)
            => _repo.Update(customer);

        public void Delete(int id)
            => _repo.Delete(id);
    }
}

