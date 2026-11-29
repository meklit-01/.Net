using AddisEats.LoggingApi.Models;

namespace AddisEata.LoggingApi.Services;

public interface IOrderService
{
    IOrderService CreateOrder(CreateOrderRequest request);

    List<Order> GetAllOrders();
}