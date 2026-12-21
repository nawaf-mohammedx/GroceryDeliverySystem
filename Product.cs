using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    internal class Product : IDiscount
    {
        private string _name;
        private int _price;
        private int _quantity;
        private int _id;

        public int Price
        {
            get { return _price; }
            set
            {
                if (value >= 0)
                {
                    _price = value;
                }
            }
        }

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _name = value;
                }
            }
        }

        public int Quantity
        {
            get { return _quantity; }
            set
            {
                if (value >= 0)
                {
                    _quantity = value;
                }
            }
        }

        public int Id
        {
            get { return _id; }
            private set { _id = value; }
        }

        //public Product()
        //{
        //    _name = "Default Product";
        //    _price = 0;
        //    _quantity = 0;
        //    _id = 0;
        //}

        public Product(string name, int price, int id, int quantity )
        {
            Name = name;
            Price = price;
            Id = id;
            Quantity = quantity;
        }



        public void ViewProductDetails()
        {
            Console.WriteLine($"Product ID: {Id}, Name: {Name}, Price: {Price}, Quantity: {Quantity}");
        }

        public void IncreaseQuantity(int amount)
        {
            if (amount > 0)
            {
                Quantity += amount;
            }
        }

        public void DecreaseQuantity(int amount)
        {
            if (amount > 0 && Quantity - amount >= 0)
            {
                Quantity -= amount;
            }
        }

        public void AdjustPrice(int newPrice)
        {
            if (newPrice >= 0)
            {
                Price = newPrice;
            }
        }

        public string Description
        {
            get { return $"Product: {Name}, Price: {Price}, Quantity: {Quantity}"; }
        }

        public decimal ApplyDiscount(decimal totalAmount)
        {
            // Example discount logic: 10% off if total amount exceeds $100
            if (totalAmount > 100)
            {
                return totalAmount * 0.9m; // Apply 10% discount
            }
            return totalAmount;
        }


        //public void AddProduct(Product product)
        //{
        //     List<Product> products = new List<Product>();
        //    products.Add(product);
        //}


    }
}