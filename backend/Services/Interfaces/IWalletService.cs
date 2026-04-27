using backend.DTOs.Wallet;

namespace backend.Services.Interfaces;

public interface IWalletService
{
    Task<WalletBalanceResponse> GetBalanceAsync(string studentId);
    Task<WalletProfileResponse> GetProfileAsync(string studentId);
}
