namespace OrdersService.Models;

public class PaymentResultEvent
{
    public Guid OrderId { get; set; }
    public Guid ClientAccountId { get; set; }
    public decimal Cost { get; set; }
    public bool Success { get; set; }
    public string? FailureReason { get; set; }
}