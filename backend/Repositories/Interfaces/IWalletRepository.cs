using backend.Models;

namespace backend.Repositories.Interfaces;

public interface IWalletRepository
{
    Task<Wallet?> GetByStudentIdAsync(string studentId);
    Task AddAsync(Wallet wallet);
    Task UpdateAsync(Wallet wallet);
    Task SaveChangesAsync();
}
