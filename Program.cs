using System;

namespace GroceryDeliverySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            CustomerManager customerManager = new CustomerManager( );
            customerManager.AddCustomer(new Customer(1, "John Doe", "123-456-7890", "123 Main St"));
            customerManager.AddCustomer(new Customer(2, "Jane Smith", "987-654-3210", "456 Elm St"));
            customerManager.AddCustomer(new Customer(3, "Alice Johnson", "555-123-4567", "789 Oak St"));

            Customer customer = new Customer();
            ProductManager manager = new ProductManager();

            manager.AddProduct(new Product("Milk", 500, 1, 10));
            manager.AddProduct(new Product("Bread", 200, 2, 20));
            manager.AddProduct(new Product("Rice", 1000, 3, 15));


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
                        order.OrderView();
                        Console.WriteLine("Order created successfully.");

                        break;

                    case "2":

                        if (order == null)
                        {
                            Console.WriteLine("Create an order first.");
                            break;
                        }

                        Console.Write("Enter product ID: ");
                        string productInput = Console.ReadLine();

                        if (!int.TryParse(productInput, out int productId))
                        {
                            Console.WriteLine("Invalid product ID.");
                            break;
                        }

                        Product product = manager.GetProductById(productId);

                        if (product == null)
                        {
                            Console.WriteLine("Product not found.");
                            break;
                        }

                        order.AddItem(product, 2);

                        Console.WriteLine($"{product.Name} added successfully.");

                        break;

                    case "3":

                        if (order == null)
                        {
                            Console.WriteLine("Create an order first.");
                            break;
                        }

                        Console.Write("Enter product ID to remove: ");
                        string removeProductInput = Console.ReadLine();

                        if (!int.TryParse(removeProductInput, out int removeProductId))
                        {
                            Console.WriteLine("Invalid product ID.");
                            break;
                        }

                        Product productToRemove = manager.GetProductById(removeProductId);

                        if (productToRemove == null)
                        {
                            Console.WriteLine("Product not found.");
                            break;
                        }

                        order.RemoveItem(productToRemove);

                        Console.WriteLine($"{productToRemove.Name} removed successfully.");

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
