using System.ComponentModel.DataAnnotations;

namespace ApiGateway.Models;

public class NewOrderData
{
    [Required]
    public Guid ClientAccountId { get; set; }

    public string ItemDescription { get; set; } = string.Empty;

    public decimal Cost { get; set; }
}