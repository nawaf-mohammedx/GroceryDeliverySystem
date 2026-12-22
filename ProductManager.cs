using System;
using System.Collections.Generic;


using System.Collections.Generic;
using System.Linq;

namespace GroceryDeliverySystem
{
    internal class ProductManager
    {
        private List<Product> _products = new List<Product>();

        public void AddProduct(Product product)
        {
            _products.Add(product);
        }

        public Product GetProductById(int id)
        {
            return _products.FirstOrDefault(p => p.Id == id);
        }
        
    }
}
