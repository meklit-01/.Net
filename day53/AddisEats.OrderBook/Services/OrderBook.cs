using AddisEats.OrderBook.Models;

namespace AddisEats.OrderBook.Services;

public class OrderBook
{
    private readonly List<Order> _orders = new();

    public void AddOrder(Order order)
    {
        _orders.Add(order);
    }

    public IEnumerable<Order> GetOrdersByArea(string area)
    {
        return _orders
            .Where(order => order.Area == area)
            .OrderByDescending(order => order.Total);
    }
    public decimal GetTotalRevenue()
    {
        return _orders.Sum(order => order.Total);
    }
    public string? GetBusiestCategory()
    {
        return _orders
            .SelectMany(order => order.Lines)
            .GroupBy(line => line.Item.Category)
            .OrderByDescending(group =>
                group.Sum(line => line.Quantity))
            .Select(group => group.Key)
            .FirstOrDefault();
    }

    public IEnumerable<Order> GetPage(int pageNumber)
    {
        if (pageNumber <= 0)
        {
            throw new ArgumentException(
                "Page number must be positive.");
        }

        return _orders
            .Skip((pageNumber - 1) * 5)
            .Take(5);
    }
}