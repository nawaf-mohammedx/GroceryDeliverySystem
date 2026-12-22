using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    internal class CustomerManager
    {
        private List<Customer> _customers = new List<Customer>();

        public void AddCustomer(Customer customer)
        {
            _customers.Add(customer);
        }
        public void RemoveCustomer(Customer customer)
        {
            if (customer == null)
            {
                throw new ArgumentNullException(nameof(customer), "Customer cannot be null.");
            }
            else
            {
                _customers.Remove(customer);
            }

        }
        public Customer GetCustomerById(int id)
        {
            return _customers.FirstOrDefault(c => c.Id == id);

        }

        public void ViewCustomer(int id) {


            foreach (var item in _customers)
            {
                if (item.Id == id)
                {
                    Console.WriteLine(
    $"Customer found: ID = {item.Id}, Name = {item.Name}, " +
    $"Phone = {item.Phone}, Address = {item.Address}"
);
                }
                
            }


        }
        
        public void UpdateCustomer(int id)
        {
            Customer customer = GetCustomerById(id);

            if (customer == null)
            {
                Console.WriteLine($"No customer was found with ID {id}.");
                return;
            }

            Console.WriteLine(
    $"Customer details: ID = {customer.Id}, Name = {customer.Name}, " +
    $"Phone = {customer.Phone}, Address = {customer.Address}"
);
        }
    }

}
