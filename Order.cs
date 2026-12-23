using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    internal class Order : IDiscount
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
        public void OrderView()
        {
            Console.WriteLine("========== Order Details ==========");

            Console.WriteLine($"Customer: {Customer.Name}");

            Console.WriteLine("-----------------------------------");

            for (int i = 0; i < Items.Count; i++)
            {
                OrderItem item = Items[i];

                Console.WriteLine($"Product: {item.Product.Name}");
                Console.WriteLine($"Quantity: {item.Quantity}");
                Console.WriteLine($"Unit Price: {item.UnitPrice:0.##}");
                Console.WriteLine($"Product: {item.Product.Id}");

                Console.WriteLine($"Total: {item.Total:0.##}");

                Console.WriteLine("-----------------------------------");
            }

            Console.WriteLine($"Order Total: {TotalAmount:0.##}");
            Console.WriteLine("===================================");

        }
        public void TotalAmountCalculation()
        {
            decimal total = TotalAmount;
            Console.WriteLine($"Total Amount: {total}");

        }

        public string Name => "Order Discount";
        public string Description => "Applies a discount to the total order amount.";
        public decimal ApplyDiscount(decimal totalAmount)
        {
            if (totalAmount > 100)
            {
                return totalAmount * 0.9m; // 10% discount
            }
            else
            {
                return totalAmount; // No discount
            }
        }


    }
}
