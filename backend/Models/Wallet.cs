using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace backend.Models;

public class Wallet
{
    [Key]
    public Guid WalletId { get; set; } = Guid.NewGuid();

    [Required]
    public string StudentId { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    public decimal Balance { get; set; } = 0.00m;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Student? Student { get; set; }
    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
