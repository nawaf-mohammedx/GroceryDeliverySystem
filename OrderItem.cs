using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    internal class OrderItem
    {

        public Product Product { get; }
        public int Quantity { get; }
        public decimal UnitPrice { get; }

        public decimal Total => UnitPrice * Quantity;

        public OrderItem(Product product, int quantity)
        {
            Product = product;
            Quantity = quantity;
            UnitPrice = product.Price;
        }
        public void RemoveItemFromOrder(Order order)
        {
            if (order == null)
            {
                throw new ArgumentNullException(nameof(order), "Order cannot be null.");
            }
            order.RemoveItem(Product);
        }
    }
}
