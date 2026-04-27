using System.ComponentModel.DataAnnotations;

namespace backend.DTOs.Transaction;

public class TransferRequest
{
    [Required, MaxLength(20)]
    public string ReceiverStudentId { get; set; } = string.Empty;

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }

    [MaxLength(255)]
    public string? Description { get; set; }
}
