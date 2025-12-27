namespace PaymentService.Models;

public class OrderCreatedEvent
{
    public Guid OrderId { get; set; }
    public Guid ClientAccountId { get; set; }
    public decimal Cost { get; set; }
    public string ItemDescription { get; set; } = string.Empty;
}