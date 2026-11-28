using AddisEats.Catalog;
//Exercise 1
DeliveryCalculator calculator = new();

Console.WriteLine(calculator.DeliveryFee("Bole", true));

Console.WriteLine(calculator.DeliveryFee("Saris", isVip: false));

Console.WriteLine(calculator.DeliveryFee("Bole"));
//Exercise 2

DescribeService service = new();

service.Describe(10);
service.Describe("Addis Eats");
service.Describe(250.50m);

//Exercise 3

Restaurant restaurant = new()
{
    Id = 1,
    Name = "Addis",
    Area = "Bole"
};

Console.WriteLine(restaurant.Id);
Console.WriteLine(restaurant.Name);
Console.WriteLine(restaurant.DisplayName);
// Change the name
restaurant.Name = "Bole Burger";

Console.WriteLine(restaurant.DisplayName);

//Exercise 4
Customer customer1 = new("Abebe", "0912345678");
Customer customer2 = new("Abebe", "0912345678");

Console.WriteLine(customer1 == customer2);
//printing is readable by default cos custors are records, prints the object itself
Console.WriteLine(customer1);
//This gives the namespace of the class with its class name
Console.WriteLine(restaurant);

//Exercise 5

List<Order> orders = new()
{
    new Order
    {
        Id = 1,
        CustomerName = "Abebe",
        Area = "Bole",
        Total = 600,
        OrderDate = new DateTime(2026, 11, 25)
    },
    new Order
    {
        Id = 2,
        CustomerName = "Hana",
        Area = "Saris",
        Total = 300,
        OrderDate = new DateTime(2026, 11, 26)
    },
    new Order
    {
        Id = 3,
        CustomerName = "Abel",
        Area = "Bole",
        Total = 800,
        OrderDate = new DateTime(2026, 11, 27)
    },
    new Order
    {
        Id = 4,
        CustomerName = "Sara",
        Area = "Kazanchis",
        Total = 500,
        OrderDate = new DateTime(2026, 11, 28)
    },
    new Order
    {
        Id = 5,
        CustomerName = "John",
        Area = "Kazanchis",
        Total = 700,
        OrderDate = new DateTime(2026, 11, 28)
    }
};

OrderQueries queries = new();

// 1. Bole orders over 500
var boleOrders = queries.GetBoleOrders(orders);

foreach (var order in boleOrders)
{
    Console.WriteLine(order.CustomerName);
}

// 2. Customer names alphabetically
var names = queries.GetCustomerNames(orders);

foreach (var name in names)
{
    Console.WriteLine(name);
}

// 3. Kazanchis revenue
Console.WriteLine(queries.GetKazanchisRevenue(orders));

//Exersise 6
DiscountService service2 = new();

IDiscountPolicy percentage = new PercentageDiscount();
IDiscountPolicy fixedDiscount = new FixedDiscount();

Console.WriteLine(service2.Calculate(1000, percentage));
Console.WriteLine(service2.Calculate(1000, fixedDiscount));