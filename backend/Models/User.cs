using System.ComponentModel.DataAnnotations;

namespace UpiFraudApi.Models;

public class User
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = "User";

    public ICollection<TransactionRecord> Transactions { get; set; } = new List<TransactionRecord>();
}
