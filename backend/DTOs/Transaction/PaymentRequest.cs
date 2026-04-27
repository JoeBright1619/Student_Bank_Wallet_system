using System.ComponentModel.DataAnnotations;

namespace backend.DTOs.Transaction;

public class PaymentRequest
{
    [Required, MaxLength(100)]
    public string ServiceName { get; set; } = string.Empty;

    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }
}
