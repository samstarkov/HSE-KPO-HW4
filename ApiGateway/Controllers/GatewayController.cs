using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;
using System.Text;
using System.Text.Json;
using ApiGateway.Models;

namespace ApiGateway.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GatewayController : ControllerBase
{
    private readonly HttpClient _client;
    private readonly MicroserviceAddresses _urls;
    private readonly ILogger<GatewayController> _log;

    public GatewayController(
        HttpClient httpClient,
        IOptions<MicroserviceAddresses> serviceUrls,
        ILogger<GatewayController> logger)
    {
        _client = httpClient;
        _urls = serviceUrls.Value;
        _log = logger;
    }

    [HttpPost("account")]
    public async Task<IActionResult> RegisterAccount()
    {
        try
        {
            _log.LogInformation("Attempting to register new account");

            HttpResponseMessage httpResponse = await _client.PostAsync($"{_urls.PaymentService}/api/account", null);

            if (!httpResponse.IsSuccessStatusCode)
            {
                _log.LogError($"Payment microservice responded with {httpResponse.StatusCode}");
                return StatusCode((int)httpResponse.StatusCode, new { Message = "Account registration failed" });
            }

            string responseBody = await httpResponse.Content.ReadAsStringAsync();
            JsonElement parsedJson = JsonSerializer.Deserialize<JsonElement>(responseBody);
            return Ok(parsedJson);
        }
        catch (HttpRequestException httpEx)
        {
            _log.LogError(httpEx, "Cannot establish connection to Payment Microservice");
            return StatusCode(503, new { Message = "Payment Microservice unavailable" });
        }
        catch (Exception generalEx)
        {
            _log.LogError(generalEx, "Unexpected error during account registration");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    [HttpGet("account/{userId}")]
    public async Task<IActionResult> RetrieveAccount(Guid userId)
    {
        try
        {
            if (userId == Guid.Empty)
            {
                return BadRequest(new { Message = "Valid UserId is required" });
            }

            _log.LogInformation("Fetching account {UserId} through Payment Microservice", userId);

            HttpResponseMessage httpResponse = await _client.GetAsync($"{_urls.PaymentService}/api/account/{userId}");

            if (!httpResponse.IsSuccessStatusCode)
            {
                _log.LogError($"Payment microservice returned {httpResponse.StatusCode} for account {userId}");

                if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound(new { Message = "Account not found" });
                }

                return StatusCode((int)httpResponse.StatusCode, new { Message = "Failed to locate account" });
            }

            string responseBody = await httpResponse.Content.ReadAsStringAsync();
            JsonElement parsedJson = JsonSerializer.Deserialize<JsonElement>(responseBody);
            return Ok(parsedJson);
        }
        catch (HttpRequestException httpEx)
        {
            _log.LogError(httpEx, "Cannot establish connection to Payment Microservice");
            return StatusCode(503, new { Message = "Payment Microservice unavailable" });
        }
        catch (Exception generalEx)
        {
            _log.LogError(generalEx, "Unexpected error while searching for account");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    [HttpGet("account/{userId}/balance")]
    public async Task<IActionResult> RetrieveBalance(Guid userId)
    {
        try
        {
            if (userId == Guid.Empty)
            {
                return BadRequest(new { Message = "UserId must be provided in URL" });
            }

            _log.LogInformation("Retrieving balance for account {UserId} via Payment Microservice", userId);

            HttpResponseMessage httpResponse = await _client.GetAsync($"{_urls.PaymentService}/api/account/{userId}/balance");

            if (!httpResponse.IsSuccessStatusCode)
            {
                _log.LogError($"Payment microservice returned {httpResponse.StatusCode} for balance of {userId}");

                if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound(new { Message = "Account not found" });
                }

                return StatusCode((int)httpResponse.StatusCode, new { Message = "Failed to retrieve balance" });
            }

            string responseBody = await httpResponse.Content.ReadAsStringAsync();
            JsonElement parsedJson = JsonSerializer.Deserialize<JsonElement>(responseBody);

            return Ok(parsedJson);
        }
        catch (HttpRequestException httpEx)
        {
            _log.LogError(httpEx, "Cannot establish connection to Payment Microservice");
            return StatusCode(503, new { Message = "Payment Microservice unavailable" });
        }
        catch (Exception generalEx)
        {
            _log.LogError(generalEx, "Unexpected error while searching for account");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    [HttpPost("account/deposit")]
    public async Task<IActionResult> AddFunds([FromBody] MoneyTransferData request)
    {
        try
        {
            if (request.ClientIdentifier == Guid.Empty)
            {
                return BadRequest(new { Message = "ClientIdentifier must be provided in request" });
            }

            if (request.TransferValue <= 0)
            {
                return BadRequest(new { Message = "Deposit amount must be positive" });
            }

            _log.LogInformation("Processing deposit for account {ClientId}, amount {Amount} via Payment Microservice",
                request.ClientIdentifier, request.TransferValue);

            string jsonPayload = JsonSerializer.Serialize(request);
            var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            HttpResponseMessage httpResponse = await _client.PostAsync($"{_urls.PaymentService}/api/account/deposit", httpContent);

            if (!httpResponse.IsSuccessStatusCode)
            {
                _log.LogError($"Payment microservice returned {httpResponse.StatusCode} for deposit of {request.ClientIdentifier}");

                if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound(new { Message = "Account not found" });
                }

                return StatusCode((int)httpResponse.StatusCode, new { Message = "Failed to process deposit" });
            }

            string responseBody = await httpResponse.Content.ReadAsStringAsync();
            JsonElement parsedJson = JsonSerializer.Deserialize<JsonElement>(responseBody);

            return Ok(parsedJson);
        }
        catch (HttpRequestException httpEx)
        {
            _log.LogError(httpEx, "Cannot establish connection to Payment Microservice");
            return StatusCode(503, new { Message = "Payment Microservice unavailable" });
        }
        catch (Exception generalEx)
        {
            _log.LogError(generalEx, "Unexpected error while searching for account");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    [HttpPost("order")]
    public async Task<IActionResult> PlaceOrder([FromBody] NewOrderData request)
    {
        try
        {
            if (request.ClientAccountId == Guid.Empty)
            {
                return BadRequest(new { Message = "AccountId must be provided" });
            }

            if (string.IsNullOrEmpty(request.ItemDescription))
            {
                return BadRequest(new { Message = "Order name cannot be empty" });
            }

            if (request.Cost <= 0)
            {
                return BadRequest(new { Message = "Order price must be positive" });
            }

            _log.LogInformation("Attempting to place new order");

            string jsonPayload = JsonSerializer.Serialize(request);
            var httpContent = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            HttpResponseMessage httpResponse = await _client.PostAsync($"{_urls.OrderService}/api/orders", httpContent);

            if (!httpResponse.IsSuccessStatusCode)
            {
                _log.LogError($"Orders microservice returned {httpResponse.StatusCode}");
                return StatusCode((int)httpResponse.StatusCode, new { Message = "Order creation failed" });
            }

            string responseBody = await httpResponse.Content.ReadAsStringAsync();
            JsonElement parsedJson = JsonSerializer.Deserialize<JsonElement>(responseBody);
            return Ok(parsedJson);
        }
        catch (HttpRequestException httpEx)
        {
            _log.LogError(httpEx, "Cannot establish connection to Orders Microservice");
            return StatusCode(503, new { Message = "Orders Microservice unavailable" });
        }
        catch (Exception generalEx)
        {
            _log.LogError(generalEx, "Unexpected error during order creation");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    [HttpGet("orders/{accountId}")]
    public async Task<IActionResult> FetchAllOrders(Guid accountId)
    {
        try
        {
            if (accountId == Guid.Empty)
            {
                return BadRequest("Account ID must be provided in path");
            }

            _log.LogInformation("Fetching orders via Orders Microservice");

            HttpResponseMessage httpResponse = await _client.GetAsync($"{_urls.OrderService}/api/orders/all/{accountId}");

            if (!httpResponse.IsSuccessStatusCode)
            {
                _log.LogError($"Orders microservice returned {httpResponse.StatusCode} for orders retrieval");

                if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound(new { Message = "No orders found" });
                }

                return StatusCode((int)httpResponse.StatusCode, new { Message = "Failed to locate orders" });
            }

            string responseBody = await httpResponse.Content.ReadAsStringAsync();
            JsonElement parsedJson = JsonSerializer.Deserialize<JsonElement>(responseBody);
            return Ok(parsedJson);
        }
        catch (HttpRequestException httpEx)
        {
            _log.LogError(httpEx, "Cannot establish connection to Orders Microservice");
            return StatusCode(503, new { Message = "Orders Microservice unavailable" });
        }
        catch (Exception generalEx)
        {
            _log.LogError(generalEx, "Unexpected error while searching for orders");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    [HttpGet("order/{orderId}")]
    public async Task<IActionResult> CheckOrderStatus(Guid orderId)
    {
        try
        {
            if (orderId == Guid.Empty)
            {
                return BadRequest(new { Message = "Valid OrderId is required" });
            }

            _log.LogInformation("Checking status of order {OrderId} via Orders Microservice", orderId);

            HttpResponseMessage httpResponse = await _client.GetAsync($"{_urls.OrderService}/api/orders/{orderId}");

            if (!httpResponse.IsSuccessStatusCode)
            {
                _log.LogError($"Orders microservice returned {httpResponse.StatusCode} for order {orderId}");

                if (httpResponse.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    return NotFound(new { Message = "Order not found" });
                }

                return StatusCode((int)httpResponse.StatusCode, new { Message = "Failed to locate order" });
            }

            string responseBody = await httpResponse.Content.ReadAsStringAsync();
            JsonElement parsedJson = JsonSerializer.Deserialize<JsonElement>(responseBody);
            return Ok(parsedJson);
        }
        catch (HttpRequestException httpEx)
        {
            _log.LogError(httpEx, "Cannot establish connection to Orders Microservice");
            return StatusCode(503, new { Message = "Orders Microservice unavailable" });
        }
        catch (Exception generalEx)
        {
            _log.LogError(generalEx, "Unexpected error while searching for order");
            return StatusCode(500, new { Message = "Internal server error" });
        }
    }

    [HttpGet("health")]
    public IActionResult ServiceHealth()
    {
        return Ok(new
        {
            State = "Operational",
            Time = DateTime.UtcNow,
            Microservice = "API Gateway",
            ApiVersion = "1.0.0"
        });
    }
}