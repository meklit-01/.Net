namespace AddisEats.OrderBook.Models;

public class Order
{
    public int Id { get; set; }

    public string Customer { get; set; }

    public string Area { get; set; }

    public List<OrderLine> Lines { get; set; }

    public decimal Total => Lines.Sum(
        line => line.Item.Price * line.Quantity
    );

    public Order(
        int id,
        string customer,
        string area,
        List<OrderLine> lines)
    {
        Id = id;
        Customer = customer;
        Area = area;
        Lines = lines;
    }
}