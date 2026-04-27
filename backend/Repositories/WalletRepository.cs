using Microsoft.EntityFrameworkCore;
using backend.Data;
using backend.Models;
using backend.Repositories.Interfaces;

namespace backend.Repositories;

public class WalletRepository : IWalletRepository
{
    private readonly AppDbContext _db;

    public WalletRepository(AppDbContext db) => _db = db;

    public async Task<Wallet?> GetByStudentIdAsync(string studentId) =>
        await _db.Wallets.FirstOrDefaultAsync(w => w.StudentId == studentId);

    public async Task AddAsync(Wallet wallet) =>
        await _db.Wallets.AddAsync(wallet);

    public Task UpdateAsync(Wallet wallet)
    {
        _db.Wallets.Update(wallet);
        return Task.CompletedTask;
    }

    public async Task SaveChangesAsync() =>
        await _db.SaveChangesAsync();
}
