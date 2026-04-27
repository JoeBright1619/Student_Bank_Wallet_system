using backend.Models;

namespace backend.Repositories.Interfaces;

public interface ITransactionRepository
{
    Task AddAsync(Transaction transaction);
    Task<IEnumerable<Transaction>> GetByWalletIdAsync(Guid walletId);
    Task SaveChangesAsync();
}
