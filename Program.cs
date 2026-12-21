
using System;

namespace GroceryDeliverySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Customer customer = new Customer(
                1, "John Doe", "123-456-7890", "123 Main St"
            );

            Product product = new Product();
            product.AddProduct(
                new Product("milk", 500, 1, 10)
            );

            Order order = null;

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine("\n===== Grocery Store =====");
                Console.WriteLine("1. Create Order");
                Console.WriteLine("2. Add Item to Order");
                Console.WriteLine("3. Remove Item from Order");
                Console.WriteLine("4. View Order");
                Console.WriteLine("5. View Order Total");
                Console.WriteLine("6. Apply Discount");
                Console.WriteLine("7. Exit");

                Console.Write("Select an option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":

                        order = new Order(customer);

                        Console.WriteLine("Order created successfully.");

                        break;

                    case "2":

                        if (order == null)
                        {
                            Console.WriteLine("Create an order first.");
                            break;
                        }

                        order.AddItem(product, 2);

                        Console.WriteLine("Item added successfully.");

                        break;

                    case "3":

                        if (order == null)
                        {
                            Console.WriteLine("Create an order first.");
                            break;
                        }

                        order.RemoveItem(product);

                        Console.WriteLine("Item removed.");

                        break;

                    case "4":

                        if (order == null)
                        {
                            Console.WriteLine("Create an order first.");
                            break;
                        }

                        order.OrderView();

                        break;

                    case "5":

                        if (order == null)
                        {
                            Console.WriteLine("Create an order first.");
                            break;
                        }

                        order.TotalAmountCalculation();

                        break;

                    case "6":

                        if (order == null)
                        {
                            Console.WriteLine("Create an order first.");
                            break;
                        }

                        decimal discountedTotal =
                            order.ApplyDiscount(order.TotalAmount);

                        Console.WriteLine(
                            $"Original Total: {order.TotalAmount}"
                        );

                        Console.WriteLine(
                            $"Discounted Total: {discountedTotal}"
                        );

                        break;

                    case "7":

                        exit = true;

                        Console.WriteLine("Goodbye!");

                        break;

                    default:

                        Console.WriteLine("Invalid option.");

                        break;
                }
            }
        }
    }
}
