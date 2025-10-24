using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using BusinessObjects;

namespace Repositories
{
    public class CustomerRepository : ICustomerRepository
    {
        private static readonly string filePath = Path.Combine("Data", "Customers.json");

        public List<Customer> GetCustomers(string? keyword = null)
        {
            if (!File.Exists(filePath)) return new List<Customer>();
            string json = File.ReadAllText(filePath);
            var list = JsonSerializer.Deserialize<List<Customer>>(json) ?? new List<Customer>();

            if (!string.IsNullOrEmpty(keyword))
                list = list.Where(c => c.CustomerFullName.Contains(keyword, System.StringComparison.OrdinalIgnoreCase)).ToList();

            return list;
        }

        public Customer? GetById(int id)
        {
            return GetCustomers().FirstOrDefault(c => c.CustomerID == id);
        }

        public void Add(Customer customer)
        {
            var list = GetCustomers();
            list.Add(customer);
            Save(list);
        }

        public void Update(Customer customer)
        {
            var list = GetCustomers();
            var existing = list.FirstOrDefault(c => c.CustomerID == customer.CustomerID);
            if (existing != null)
            {
                list.Remove(existing);
                list.Add(customer);
                Save(list);
            }
        }

        public void Delete(int id)
        {
            var list = GetCustomers();
            var existing = list.FirstOrDefault(c => c.CustomerID == id);
            if (existing != null)
            {
                list.Remove(existing);
                Save(list);
            }
        }

        private void Save(List<Customer> list)
        {
            string json = JsonSerializer.Serialize(list, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(filePath, json);
        }
    }
}
