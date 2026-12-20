using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    internal class Product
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

        public Product()
        {
            _name = "Default Product";
            _price = 0;
            _quantity = 0;
            _id = 0;
        }

        // Fix: Move 'quantity' to the end and make it optional.
        public Product(string name, int price, int id, int quantity = 0)
        {
            Name = name;
            Price = price;
            Id = id;
            Quantity = quantity;
        }



        //        - عرض بيانات المنتج.
        //- زيادة كمية المنتج.
        //- تقليل كمية المنتج.
        //- تعديل السعر.

        //View product details.Increase product quantity.Decrease product quantity.Adjust price.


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
    }
}