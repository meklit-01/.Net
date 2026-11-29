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

OrderLine line1 = new(doroWot, 2);
OrderLine line2 = new(shiro, 1);

List<OrderLine> lines = new()
{
    line1,
    line2
};

Order order = new(
    1,
    "Abebe",
    "Saris",
    lines
);

Console.WriteLine($"Order ID: {order.Id}");
Console.WriteLine($"Customer: {order.Customer}");
Console.WriteLine($"Area: {order.Area}");

Console.WriteLine("\nOrder Items:");

foreach (OrderLine line in order.Lines)
{
    Console.WriteLine(
        $"{line.Item.Name} x {line.Quantity} = " +
        $"{line.Item.Price * line.Quantity} ETB"
    );
}

Console.WriteLine($"\nTotal: {order.Total} ETB");

OrderBook orderBook = new();

orderBook.AddOrder(order);

Console.WriteLine("\nOrders in Saris:");

var sarisOrders = orderBook.GetOrdersByArea("Saris");

foreach (Order sarisOrder in sarisOrders)
{
    Console.WriteLine(
        $"{sarisOrder.Customer} - {sarisOrder.Total} ETB"
    );
}
Console.WriteLine(
    $"Total Revenue: {orderBook.GetTotalRevenue()} ETB"
);
Console.WriteLine(
    $"Busiest Category: {orderBook.GetBusiestCategory()}"
);
Console.WriteLine("\nPage 1:");

foreach (Order item in orderBook.GetPage(1))
{
    Console.WriteLine(
        $"{item.Customer} - {item.Total} ETB"
    );
}