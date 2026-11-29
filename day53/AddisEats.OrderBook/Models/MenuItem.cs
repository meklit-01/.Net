namespace AddisEats.OrderBook.Models;

public record MenuItem
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Category { get; set; }
    public decimal Price { get; set; }


    public MenuItem(
        int id,
        string name,
        string catagory,
        decimal price)
    {
        if(price <= 0)
        {
            throw new ArgumentException("Prive must be greaer than zero.");
        }

        Id = id;
        Name = name;
        Category = catagory;
        Price = price;
    }

}

