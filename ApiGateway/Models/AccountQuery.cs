using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Models
{
    public class AccountQuery
    {
        [Required]
        public Guid ClientIdentifier { get; set; }
    }
}