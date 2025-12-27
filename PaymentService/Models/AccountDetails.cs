namespace PaymentService.Models
{
    public class AccountDetails
    {
        public Guid ClientIdentifier { get; set; }
        public decimal Balance { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}