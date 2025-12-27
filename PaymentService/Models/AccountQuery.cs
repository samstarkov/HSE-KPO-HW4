using System.ComponentModel.DataAnnotations;

namespace PaymentService.Models
{
    public class AccountQuery
    {
        [Required]
        public Guid ClientIdentifier { get; set; }
    }
}