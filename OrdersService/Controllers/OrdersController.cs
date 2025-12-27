using Microsoft.AspNetCore.Mvc;
using OrdersService.Models;
using OrdersService.Services;

namespace OrderController.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController : ControllerBase
{
    private readonly IOrdersService _orderProcessor;
    private readonly ILogger<OrdersController> _log;

    public OrdersController(IOrdersService ordersService, ILogger<OrdersController> logger)
    {
        _orderProcessor = ordersService;
        _log = logger;
    }

    [HttpPost]
    public async Task<ActionResult<OrderDetails>> PlaceNewOrder([FromBody] NewOrderRequest request)
    {
        try
        {
            _log.LogInformation("Reached orders controller");
            OrderDetails orderResult = await _orderProcessor.PlaceOrder(request);
            _log.LogInformation("SUCCESS");
            return Ok(orderResult);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to create order");
            return StatusCode(500, "Internal server error during order creation");
        }
    }

    [HttpGet("all/{accountId}")]
    public async Task<ActionResult<IEnumerable<OrderDetails>>> RetrieveAllOrders(Guid accountId)
    {
        try
        {
            IEnumerable<OrderDetails> allOrders = await _orderProcessor.RetrieveAllOrders(accountId);
            return Ok(allOrders);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to retrieve orders");
            return StatusCode(500, "Internal server error while fetching orders");
        }
    }

    [HttpGet("{orderId}")]
    public async Task<ActionResult<StatusResponse>> CheckOrderStatus(Guid orderId)
    {
        try
        {
            StatusResponse statusResult = await _orderProcessor.CheckOrderState(orderId);
            if (statusResult == null)
            {
                return NotFound($"Order with ID {orderId} was not found");
            }
            return Ok(statusResult);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Failed to retrieve order");
            return StatusCode(500, "Internal server error while fetching order");
        }
    }

    [HttpGet("health")]
    public IActionResult ServiceHealth()
    {
        return Ok(new
        {
            State = "Operational",
            Time = DateTime.UtcNow,
            Microservice = "Orders Service",
            ApiVersion = "1.0.0"
        });
    }
}