
namespace AddisEats.Catalog;

public class OrderQueries
{
    // Exercise 5.1: Orders in Bole over 500 ETB
    public List<Order> GetBoleOrders(List<Order> orders)
    {
        return orders
            .Where(o => o.Area == "Bole" && o.Total > 500)
            .ToList();
    }

    // Exercise 5.2: Customer names alphabetically
    public List<string> GetCustomerNames(List<Order> orders)
    {
        return orders
            .Select(o => o.CustomerName)
            .OrderBy(name => name)
            .ToList();
    }

    // Exercise 5.3: Total revenue for Kazanchis
    public decimal GetKazanchisRevenue(List<Order> orders)
    {
        return orders
            .Where(o => o.Area == "Kazanchis")
            .Sum(o => o.Total);
    }

    // Exercise 5.4: Page 3, 10 orders per page, newest first
    public List<Order> GetPageThree(List<Order> orders)
    {
        return orders
            .OrderByDescending(o => o.OrderDate)
            .Skip(20)
            .Take(10)
            .ToList();
    }
}
