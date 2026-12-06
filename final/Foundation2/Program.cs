using System;

class Program
{
    static void Main(string[] args)
    {
        Address address1 = new Address("87 South St", "Portland", "Oregon", "USA");
        Address address2 = new Address("9918 Rocky Road", "Toronto", "Ontario", "Canada");

        Customer customer1 = new Customer("Fred Grond", address1);
        Customer customer2 = new Customer("Jimmy Saddler", address2);
        
        Product product1 = new Product("Cheese Tower", 606, 998.98, 1);
        Product product2 = new Product("Cow Pie Candle", 334, 55.79, 4);
        Product product3 = new Product("Couch Flamethrower", 4233, 567.90, 2);
        Product product4 = new Product("Fish Slingshot", 234, 47.00, 3);
        Product product5 = new Product("Automatic Shoelace Trimmer", 999, 2000.99, 1);

        Order order1 = new Order(customer1);
        Order order2 = new Order(customer2);

        order1.AddProduct(product1);
        order1.AddProduct(product2);
        order2.AddProduct(product3);
        order2.AddProduct(product4);
        order2.AddProduct(product5);

        Console.WriteLine(order1.GetShippingLabel());
        Console.WriteLine(order1.GetPackingLabel());
        Console.WriteLine($"Total Cost: ${order1.GetTotalCost():F2}\n");

        Console.WriteLine(order2.GetShippingLabel());
        Console.WriteLine(order2.GetPackingLabel());
        Console.WriteLine($"Total Cost: ${order2.GetTotalCost():F2}");
    }
}