
namespace AddisEats.Catalog;

public class Order
{
    public int Id { get; set; }

    public string CustomerName { get; set; } = "";

    public string Area { get; set; } = "";

    public decimal Total { get; set; }

    public DateTime OrderDate { get; set; }
}
