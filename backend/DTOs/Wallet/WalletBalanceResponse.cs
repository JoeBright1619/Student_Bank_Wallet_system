namespace backend.DTOs.Wallet;

public class WalletBalanceResponse
{
    public Guid WalletId { get; set; }
    public decimal Balance { get; set; }
    public DateTime UpdatedAt { get; set; }
}
