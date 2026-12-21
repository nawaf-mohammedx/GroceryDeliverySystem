using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GroceryDeliverySystem
{
    public interface IDiscount
    {
        string Name { get; }
        string Description { get; }
        decimal ApplyDiscount(decimal totalAmount);

    }
}
