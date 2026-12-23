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
          ;

            bool exit = false;

            while (!exit)
            {
                Console.WriteLine();
                Console.WriteLine("========== Grocery Delivery System ==========");
                Console.WriteLine("1. Create a new order");
                Console.WriteLine("2. Add a product to the order");
                Console.WriteLine("3. Remove a product from the order");
                Console.WriteLine("4. View order details");
                Console.WriteLine("5. View order total");
                Console.WriteLine("6. Apply discount");
                Console.WriteLine("7. Add a new customer");
                Console.WriteLine("8. View customer details");
                Console.WriteLine("9. Update a customer");
                Console.WriteLine("10. Remove a customer");
                Console.WriteLine("11. remove a RemoveItemFromOrder");
                Console.WriteLine("12. Exit");
                Console.Write("Please select an option: ");

                string input = Console.ReadLine();

                switch (input)
                {
                    case "1":
                                                                                                                                                order = new Order(customer);
                        order.OrderView();
                        Console.WriteLine("The order was created successfully.");
                        break;

                    case "2":
                        if (order == null)
                        {
                            Console.WriteLine("You must create an order before adding products.");
                            break;
                        }

                        Console.Write("Please enter the product ID: ");
                        string productInput = Console.ReadLine();

                        if (!int.TryParse(productInput, out int productId))
                        {
                            Console.WriteLine("Invalid product ID. Please enter a valid number.");
                            break;
                        }

                        Product product = manager.GetProductById(productId);

                        if (product == null)
                        {
                            Console.WriteLine($"No product was found with ID {productId}.");
                            break;
                        }

                        order.AddItem(product, 2);
                        Console.WriteLine($"The product '{product.Name}' was added to the order successfully.");
                        break;

                    case "3":
                        if (order == null)
                        {
                            Console.WriteLine("You must create an order before removing products.");
                            break;
                        }

                        Console.Write("Please enter the product ID to remove: ");
                        string removeProductInput = Console.ReadLine();

                        if (!int.TryParse(removeProductInput, out int removeProductId))
                        {
                            Console.WriteLine("Invalid product ID. Please enter a valid number.");
                            break;
                        }

                        Product productToRemove = manager.GetProductById(removeProductId);

                        if (productToRemove == null)
                        {
                            Console.WriteLine($"No product was found with ID {removeProductId}.");
                            break;
                        }

                        order.RemoveItem(productToRemove);
                        Console.WriteLine($"The product '{productToRemove.Name}' was removed from the order.");
                        break;

                    case "4":
                        if (order == null)
                        {
                            Console.WriteLine("There is no active order to display.");
                            break;
                        }

                        order.OrderView();
                        break;

                    case "5":
                        if (order == null)
                        {
                            Console.WriteLine("You must create an order before viewing its total.");
                            break;
                        }

                        order.TotalAmountCalculation();
                        break;

                    case "6":
                        if (order == null)
                        {
                            Console.WriteLine("You must create an order before applying a discount.");
                            break;
                        }

                        decimal discountedTotal = order.ApplyDiscount(order.TotalAmount);

                        Console.WriteLine($"Original order total: {order.TotalAmount:0.##}");
                        Console.WriteLine($"Total after discount: {discountedTotal:0.##}");
                        break;

                    case "7":
                        Console.WriteLine();
                        Console.WriteLine("========== Add New Customer ==========");

                        Console.Write("Enter the customer ID: ");
                        string idInput = Console.ReadLine();

                        if (!int.TryParse(idInput, out int id))
                        {
                            Console.WriteLine("Invalid customer ID. Please enter a valid number.");
                            break;
                        }

                        Console.Write("Enter the customer name: ");
                        string name = Console.ReadLine();

                        Console.Write("Enter the customer phone number: ");
                        string phone = Console.ReadLine();

                        Console.Write("Enter the customer address: ");
                        string address = Console.ReadLine();

                        customerManager.AddCustomer(new Customer(id, name, phone, address));
                        Console.WriteLine("The customer was added successfully.");
                        break;

                    case "8":
                        Console.Write("Please enter the customer ID: ");
                        string viewCustomerInput = Console.ReadLine();

                        if (!int.TryParse(viewCustomerInput, out int viewCustomerId))
                        {
                            Console.WriteLine("Invalid customer ID. Please enter a valid number.");
                            break;
                        }

                        customerManager.ViewCustomer(viewCustomerId);
                        break;
                     case "9":
                        Console.Write("Please enter the customer ID to update: ");
                        string updateCustomerInput = Console.ReadLine();
                        if (!int.TryParse(updateCustomerInput, out int updateCustomerId))
                        {
                            Console.WriteLine("Invalid customer ID. Please enter a valid number.");
                            break;
                        }
                        Customer existingCustomer = customerManager.GetCustomerById(updateCustomerId);
                        if (existingCustomer == null)
                        {
                            Console.WriteLine($"No customer was found with ID {updateCustomerId}.");
                            break;
                        }
                        Console.Write("Enter the new customer name (leave blank to keep current): ");
                        string newName = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newName))
                        {
                            existingCustomer.Name = newName;
                        }
                        Console.Write("Enter the new customer phone number (leave blank to keep current): ");
                        string newPhone = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newPhone))
                        {
                            existingCustomer.Phone = newPhone;
                        }
                        Console.Write("Enter the new customer address (leave blank to keep current): ");
                        string newAddress = Console.ReadLine();
                        if (!string.IsNullOrWhiteSpace(newAddress))
                        {
                            existingCustomer.Address = newAddress;
                        }
                        Console.WriteLine("The customer details were updated successfully.");
                        break;
                    case "10":
                        Console.Write("Please enter the customer ID to remove: ");
                        string removeCustomerInput = Console.ReadLine();
                        if (!int.TryParse(removeCustomerInput, out int removeCustomerId))
                        {
                            Console.WriteLine("Invalid customer ID. Please enter a valid number.");
                            break;
                        }
                        Customer customerToRemove = customerManager.GetCustomerById(removeCustomerId);
                        if (customerToRemove == null)
                        {
                            Console.WriteLine($"No customer was found with ID {removeCustomerId}.");
                            break;
                        }
                        customerManager.RemoveCustomer(customerToRemove);
                        Console.WriteLine("The customer was removed successfully.");
                        break;
                        case "11":
                        Console.Write("remov for orderitem ");
                        if (order == null)
                        {
                            Console.WriteLine("You must create an order before removing products.");
                            break;
                        }
                        order.OrderView();

                        Console.Write("Please enter the product ID to remove from the order: ");
                        string removeOrderItemInput = Console.ReadLine();
                        if (!int.TryParse(removeOrderItemInput, out int removeOrderItemId))
                        {
                            Console.WriteLine("Invalid product ID. Please enter a valid number.");
                            break;
                        }
                        Product orderItemProductToRemove = manager.GetProductById(removeOrderItemId);
                        if (orderItemProductToRemove == null)
                        {
                            Console.WriteLine($"No product was found with ID {removeOrderItemId}.");
                            break;
                        }
                        order.RemoveItem(orderItemProductToRemove);
                        Console.WriteLine($"The product '{orderItemProductToRemove.Name}' was removed from the order.");
                        break;
                    case "12":
                        exit = true;
                        Console.WriteLine("Thank you for using the Grocery Delivery System. Goodbye!");
                        break;

                    default:
                        Console.WriteLine("Invalid option. Please select a number from 1 to 9.");
                        break;
                }
            }
        }
    }
}
