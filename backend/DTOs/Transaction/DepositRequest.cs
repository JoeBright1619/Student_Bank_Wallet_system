using System.ComponentModel.DataAnnotations;

namespace backend.DTOs.Transaction;

public class DepositRequest
{
    [Required, Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than 0.")]
    public decimal Amount { get; set; }
}
