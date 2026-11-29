using AddisEats.OrderBook.Models;
using AddisEats.OrderBook.Services;

MenuItem doroWot = new(
    1,
    "Doro Wot",
    "Ethiopian",
    450m
);

MenuItem shiro = new(
    2,
    "Shiro",
    "Ethiopian",
    150m
);



// Menu items
MenuItem doroWot2 = new(1, "Doro Wot", "Ethiopian", 450m);
MenuItem shiro2 = new(2, "Shiro", "Ethiopian", 150m);
MenuItem burger = new(3, "Burger", "Fast Food", 350m);
MenuItem pizza = new(4, "Pizza", "Fast Food", 600m);

// Order lines
List<OrderLine> lines1 = new()
{
    new OrderLine(doroWot2, 2),
    new OrderLine(shiro2, 1)
};

List<OrderLine> lines2 = new()
{
    new OrderLine(burger, 3),
    new OrderLine(pizza, 1)
};

List<OrderLine> lines3 = new()
{
    new OrderLine(doroWot, 1),
    new OrderLine(burger, 2)
};

// Orders
Order order1 = new(1, "Abebe", "Saris", lines1);
Order order2 = new(2, "Hana", "Bole", lines2);
Order order3 = new(3, "Abel", "Saris", lines3);

// Order book
OrderBook orderBook = new();

orderBook.AddOrder(order1);
orderBook.AddOrder(order2);
orderBook.AddOrder(order3);

// 1. Orders by area
Console.WriteLine("ORDERS IN SARIS");

foreach (Order order in orderBook.GetOrdersByArea("Saris"))
{
    Console.WriteLine($"{order.Customer}: {order.Total} ETB");
}

// 2. Total revenue
Console.WriteLine($"\nTotal Revenue: {orderBook.GetTotalRevenue()} ETB");

// 3. Busiest category
Console.WriteLine($"Busiest Category: {orderBook.GetBusiestCategory()}");

// 4. Pagination
Console.WriteLine("\nPAGE 1");

foreach (Order order in orderBook.GetPage(1))
{
    Console.WriteLine($"{order.Customer}: {order.Total} ETB");
}