using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // first customer in the USA
        Address address1 = new Address("123 Main Street", "New York", "NY", "USA");
        Customer customer1 = new Customer("Prince Dzoumbou", address1);

        // products for the first order
        Product product1 = new Product("Laptop", "P100", 800, 1);
        Product product2 = new Product("Mouse", "P101", 25, 2);

        // create first order
        Order order1 = new Order(customer1);
        order1.AddProduct(product1);
        order1.AddProduct(product2);


        // second customer outside the USA
        Address address2 = new Address("15 Avenue de la Paix", "Brazzaville", "Pool", "Republic of Congo");
        Customer customer2 = new Customer("Alex Martin", address2);

        // products for the second order
        Product product3 = new Product("Keyboard", "P200", 40, 1);
        Product product4 = new Product("Headphones", "P201", 60, 2);
        Product product5 = new Product("USB Cable", "P202", 10, 3);

        // Create second order
        Order order2 = new Order(customer2);
        order2.AddProduct(product3);
        order2.AddProduct(product4);
        order2.AddProduct(product5);


        // Display first order
        Console.WriteLine("==================================");
        Console.WriteLine("ORDER 1");
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order1.GetTotalCost():F2}");

        // Display second order
        Console.WriteLine("\n==================================");
        Console.WriteLine("ORDER 2");
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine($"Total Price: ${order2.GetTotalCost():F2}");
    }
}