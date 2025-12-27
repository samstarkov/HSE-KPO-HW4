using OrdersService.Models;
using System.Text.Json;

namespace OrdersService.Services;

public class PaymentServiceClient : IPaymentServiceClient
{
    private readonly HttpClient _client;
    private readonly ILogger<PaymentServiceClient> _log;

    public PaymentServiceClient(HttpClient httpClient, ILogger<PaymentServiceClient> logger)
    {
        _client = httpClient;
        _log = logger;
    }

    public async Task<AccountDetails?> RetrieveAccount(Guid id)
    {
        try
        {
            HttpResponseMessage response = await _client.GetAsync($"http://localhost:8001/api/account/{id}");
            if (!response.IsSuccessStatusCode)
            {
                if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                {
                    _log.LogWarning($"Account with id: {id} not found");
                    return null;
                }
                _log.LogError("Failed to retrieve account");
                return null;
            }
            string responseContent = await response.Content.ReadAsStringAsync();
            var jsonOptions = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<AccountDetails>(responseContent, jsonOptions);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Error fetching account");
            throw;
        }
    }
}