using AddisEats.OrderBook.Models;

namespace AddisEats.OrderBook.Models;

public record OrderLine
{
    public MenuItem Item { get; set; }
    public int Quantity { get; set; }

    public OrderLine(MenuItem item, int quantity)
    {
        if(quantity <= 0)
        {
            throw new ArgumentException("Quantity must be greater than zero.");
        }
        Item = item;
        Quantity = quantity;

    }
}
    
