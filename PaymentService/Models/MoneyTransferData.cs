using System.ComponentModel.DataAnnotations;

namespace PaymentService.Models
{
    public class MoneyTransferData
    {
        [Required]
        public Guid ClientIdentifier { get; set; }

        [Required]
        [Range(0.01, double.MaxValue, ErrorMessage = "Transfer amount must be positive")]
        public decimal TransferValue { get; set; }
    }
}