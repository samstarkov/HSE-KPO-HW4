namespace PaymentService.Models
{
    public class BalanceDetails
    {
        public Guid ClientIdentifier { get; set; }
        public decimal Balance { get; set; }
    }
}