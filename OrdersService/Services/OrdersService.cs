using Microsoft.EntityFrameworkCore;
using OrdersService.Data;
using System.Text.Json;
using OrdersService.Models;

namespace OrdersService.Services;

public class OrderService : IOrdersService
{
    private readonly OrderDataContext _db;
    private readonly ILogger<OrderService> _log;

    public OrderService(OrderDataContext context, ILogger<OrderService> logger)
    {
        _db = context;
        _log = logger;
    }

    public async Task<OrderDetails?> PlaceOrder(NewOrderRequest request)
    {
        try
        {
            var executionPlan = _db.Database.CreateExecutionStrategy();

            var resultOrder = await executionPlan.ExecuteAsync(async () =>
            {
                await using var dbTransaction = await _db.Database.BeginTransactionAsync();

                _log.LogInformation("Starting transaction for order creation");

                var newOrder = new Order
                {
                    OrderID = Guid.NewGuid(),
                    AccountID = request.ClientAccountId,
                    OrderName = request.ItemDescription,
                    Price = request.Cost,
                    OrderStatus = OrderState.Waiting,
                    CreatedAt = DateTime.UtcNow,
                };
                _db.OrderRecords.Add(newOrder);

                var pendingEvent = new OutgoingEvent
                {
                    EventType = "OrderCreated",
                    EventData = JsonSerializer.Serialize(new
                    {
                        OrderId = newOrder.OrderID,
                        AccountId = newOrder.AccountID,
                        Price = newOrder.Price,
                        OrderName = newOrder.OrderName
                    }),
                    OccurredOnUtc = DateTime.UtcNow
                };
                _db.OutgoingMessages.Add(pendingEvent);

                await _db.SaveChangesAsync();
                await dbTransaction.CommitAsync();

                _log.LogInformation("Order {OrderId} created and committed successfully", newOrder.OrderID);

                return new OrderDetails
                {
                    OrderID = newOrder.OrderID,
                    AccountID = newOrder.AccountID,
                    OrderName = newOrder.OrderName,
                    Price = newOrder.Price,
                    OrderStatus = OrderState.Waiting,
                    CreatedAt = newOrder.CreatedAt,
                };
            });

            return resultOrder;
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to create order after all attempts");
            throw;
        }
    }

    public async Task<IEnumerable<OrderDetails>?> RetrieveAllOrders(Guid accountId)
    {
        var orderList = await _db.OrderRecords
            .Where(o => o.AccountID == accountId)
            .OrderByDescending(o => o.CreatedAt)
            .ToListAsync();
        return orderList.Select(MapToOrderDetails);
    }

    public async Task<StatusResponse?> CheckOrderState(Guid id)
    {
        var orderRecord = await _db.OrderRecords
            .Where(o => o.OrderID == id)
            .FirstOrDefaultAsync();
        return orderRecord != null ? new StatusResponse { OrderState = orderRecord.OrderStatus } : null;
    }

    private static OrderDetails MapToOrderDetails(Order order)
    {
        return new OrderDetails
        {
            OrderID = order.OrderID,
            AccountID = order.AccountID,
            OrderName = order.OrderName,
            OrderStatus = order.OrderStatus,
            Price = order.Price,
            CreatedAt = order.CreatedAt
        };
    }
}