using backend.DTOs.Transaction;
using backend.Models;
using backend.Repositories.Interfaces;
using backend.Services.Interfaces;

namespace backend.Services;

public class TransactionService : ITransactionService
{
    private readonly IWalletRepository _wallets;
    private readonly ITransactionRepository _transactions;
    private readonly IStudentRepository _students;

    public TransactionService(
        IWalletRepository wallets,
        ITransactionRepository transactions,
        IStudentRepository students)
    {
        _wallets = wallets;
        _transactions = transactions;
        _students = students;
    }

    public async Task<TransactionResponse> DepositAsync(string studentId, DepositRequest request)
    {
        var wallet = await _wallets.GetByStudentIdAsync(studentId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        wallet.Balance += request.Amount;
        wallet.UpdatedAt = DateTime.UtcNow;

        var tx = new Transaction
        {
            WalletId = wallet.WalletId,
            Type = "Deposit",
            Amount = request.Amount,
            Description = "Wallet top-up",
            BalanceAfter = wallet.Balance
        };

        await _wallets.UpdateAsync(wallet);
        await _transactions.AddAsync(tx);
        await _transactions.SaveChangesAsync();

        return MapToResponse(tx);
    }

    public async Task<TransactionResponse> PayAsync(string studentId, PaymentRequest request)
    {
        var wallet = await _wallets.GetByStudentIdAsync(studentId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        if (wallet.Balance < request.Amount)
            throw new InvalidOperationException("Insufficient funds.");

        wallet.Balance -= request.Amount;
        wallet.UpdatedAt = DateTime.UtcNow;

        var tx = new Transaction
        {
            WalletId = wallet.WalletId,
            Type = "Payment",
            Amount = request.Amount,
            Description = request.ServiceName,
            BalanceAfter = wallet.Balance
        };

        await _wallets.UpdateAsync(wallet);
        await _transactions.AddAsync(tx);
        await _transactions.SaveChangesAsync();

        return MapToResponse(tx);
    }

    public async Task<TransactionResponse> TransferAsync(string studentId, TransferRequest request)
    {
        if (studentId == request.ReceiverStudentId)
            throw new InvalidOperationException("Cannot transfer money to yourself.");

        if (!await _students.ExistsAsync(request.ReceiverStudentId))
            throw new KeyNotFoundException("Receiver student not found.");

        var senderWallet = await _wallets.GetByStudentIdAsync(studentId)
            ?? throw new KeyNotFoundException("Sender wallet not found.");

        var receiverWallet = await _wallets.GetByStudentIdAsync(request.ReceiverStudentId)
            ?? throw new KeyNotFoundException("Receiver wallet not found.");

        if (senderWallet.Balance < request.Amount)
            throw new InvalidOperationException("Insufficient funds.");

        senderWallet.Balance -= request.Amount;
        senderWallet.UpdatedAt = DateTime.UtcNow;

        receiverWallet.Balance += request.Amount;
        receiverWallet.UpdatedAt = DateTime.UtcNow;

        var senderTx = new Transaction
        {
            WalletId = senderWallet.WalletId,
            Type = "TransferOut",
            Amount = request.Amount,
            Description = request.Description,
            RelatedStudentId = request.ReceiverStudentId,
            BalanceAfter = senderWallet.Balance
        };

        var receiverTx = new Transaction
        {
            WalletId = receiverWallet.WalletId,
            Type = "TransferIn",
            Amount = request.Amount,
            Description = request.Description,
            RelatedStudentId = studentId,
            BalanceAfter = receiverWallet.Balance
        };

        await _wallets.UpdateAsync(senderWallet);
        await _wallets.UpdateAsync(receiverWallet);
        await _transactions.AddAsync(senderTx);
        await _transactions.AddAsync(receiverTx);
        await _transactions.SaveChangesAsync(); // single atomic commit

        return MapToResponse(senderTx);
    }

    private static TransactionResponse MapToResponse(Transaction tx) => new()
    {
        TransactionId = tx.TransactionId,
        Type = tx.Type,
        Amount = tx.Amount,
        Description = tx.Description,
        RelatedStudentId = tx.RelatedStudentId,
        BalanceAfter = tx.BalanceAfter,
        CreatedAt = tx.CreatedAt
    };
}
