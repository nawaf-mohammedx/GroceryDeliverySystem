using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    internal class Order
    {
        private  int _id;
        private Customer _customer;
        private List<OrderItem> _items;
        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }
        public Customer Customer
        {
            get { return _customer; }
            set
            {
                if (value == null)
                {
                    throw new ArgumentNullException(nameof(Customer), "Customer cannot be null.");
                }
                _customer = value;
            }
        }
        public List<OrderItem> Items
        {
            get { return _items; }
            private set { _items = value; }
        }
        public decimal TotalAmount => Items.Sum(item => item.Total);
        public Order(Customer customer)
        {
            Customer = customer ?? throw new ArgumentNullException(nameof(customer), "Customer cannot be null.");
            Items = new List<OrderItem>();
        }
        public void AddItem(Product product, int quantity)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Product cannot be null.");
            }
            if (quantity <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(quantity), "Quantity must be greater than zero.");
            }
            OrderItem orderItem = new OrderItem(product, quantity);
            Items.Add(orderItem);
        }

        public void RemoveItem(Product product)
        {
            if (product == null)
            {
                throw new ArgumentNullException(nameof(product), "Product cannot be null.");
            }
            OrderItem itemToRemove = Items.FirstOrDefault(item => item.Product == product);
            if (itemToRemove != null)
            {
                Items.Remove(itemToRemove);
            }
        }

        public void TotalAmountCalculation()
        {
            decimal total = TotalAmount;
            Console.WriteLine($"Total Amount: {total}");

        }

    }
}
