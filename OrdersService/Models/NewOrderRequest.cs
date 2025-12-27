namespace OrdersService.Models;

public class NewOrderRequest
{
    public Guid ClientAccountId { get; set; }

    public string ItemDescription { get; set; } = string.Empty;

    public decimal Cost { get; set; }
}