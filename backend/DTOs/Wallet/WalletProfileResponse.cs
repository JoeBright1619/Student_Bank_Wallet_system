namespace backend.DTOs.Wallet;

public class WalletProfileResponse
{
    public string StudentId { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public Guid WalletId { get; set; }
    public decimal Balance { get; set; }
    public DateTime CreatedAt { get; set; }
}
