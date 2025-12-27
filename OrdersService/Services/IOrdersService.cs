using OrdersService.Models;

namespace OrdersService.Services
{
    public interface IOrdersService
    {
        Task<OrderDetails?> PlaceOrder(NewOrderRequest request);
        Task<IEnumerable<OrderDetails>?> RetrieveAllOrders(Guid accountId);
        Task<StatusResponse?> CheckOrderState(Guid id);
    }
}