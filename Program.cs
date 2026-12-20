using System;
using System.Xml.Linq;


namespace GroceryDeliverySystem
{
    class Program
    {
        static void Main(string[] args)
        {
            Product product = new Product();
            Console.WriteLine(product.Price);
            product.Name = "Milk";
            product.Price = 5;

            Product product2 = new Product();
            product2.Name = "Bread";
            product2.Price = 3;
            Console.WriteLine("product: name="+product2.Name+" price "+product2.Price);
            Console.WriteLine("product: name="+product.Name+" price "+product.Price);
            Console.WriteLine("sum of prices: "+(product.Price+product2.Price));



            Product product3 = product;

            product3.Name = "Juice";

            Console.WriteLine(product.Name);
            Product product4 = new Product();
            product4= product3;
            product4.Name ="Orange";

            Console.WriteLine(product.Name);
            Console.WriteLine(product3.Name);
            Console.WriteLine(product4.Name);

            //{
            //1.أنشئ product3 واجعله يشير إلى product.
            //2.غيّر اسم product3 إلى Juice.
            //3.اطبع product.Name.
            //4.أنشئ كائنًا جديدًا واجعله يشير إليه product3.
            //5.غيّر اسمه إلى Orange.
            //6.اطبع product.Name وproduct3.Name.}
            product.Price = 50;
            product.Price = -20;

            Console.WriteLine(product.Price);

            product.Name = "Milk";
            product.Name = "   ";

            Console.WriteLine(product.Name);


        }
    }
}