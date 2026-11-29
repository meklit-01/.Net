namespace AddisEats.LoggingApi.Models;

public class CreateOrderRequest
{
    public string CustomerName { get; set; }= string.Empty;
    public string ItemName {  get; set; }= string.Empty;
    public decimal Price {  get; set; };
}