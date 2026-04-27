using backend.DTOs.Wallet;
using backend.Repositories.Interfaces;
using backend.Services.Interfaces;

namespace backend.Services;

public class WalletService : IWalletService
{
    private readonly IStudentRepository _students;
    private readonly IWalletRepository _wallets;

    public WalletService(IStudentRepository students, IWalletRepository wallets)
    {
        _students = students;
        _wallets = wallets;
    }

    public async Task<WalletBalanceResponse> GetBalanceAsync(string studentId)
    {
        var wallet = await _wallets.GetByStudentIdAsync(studentId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        return new WalletBalanceResponse
        {
            WalletId = wallet.WalletId,
            Balance = wallet.Balance,
            UpdatedAt = wallet.UpdatedAt
        };
    }

    public async Task<WalletProfileResponse> GetProfileAsync(string studentId)
    {
        var student = await _students.GetByIdAsync(studentId)
            ?? throw new KeyNotFoundException("Student not found.");

        var wallet = student.Wallet
            ?? throw new KeyNotFoundException("Wallet not found.");

        return new WalletProfileResponse
        {
            StudentId = student.StudentId,
            Name = student.Name,
            Email = student.Email,
            WalletId = wallet.WalletId,
            Balance = wallet.Balance,
            CreatedAt = student.CreatedAt
        };
    }
}
