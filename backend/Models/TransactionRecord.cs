using System.ComponentModel.DataAnnotations;

namespace UpiFraudApi.Models;

public class TransactionRecord
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    public User? User { get; set; }

    [Required]
    public string UpiId { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Note { get; set; } = string.Empty;

    public string City { get; set; } = string.Empty;

    public string DeviceId { get; set; } = string.Empty;

    public bool IsFraud { get; set; }

    public double FraudProbability { get; set; }

    public string Reasons { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
