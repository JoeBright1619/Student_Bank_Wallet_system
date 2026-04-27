using backend.DTOs.Reports;
using backend.DTOs.Transaction;
using backend.Repositories.Interfaces;
using backend.Services.Interfaces;

namespace backend.Services;

public class ReportService : IReportService
{
    private readonly IWalletRepository _wallets;
    private readonly ITransactionRepository _transactions;

    public ReportService(IWalletRepository wallets, ITransactionRepository transactions)
    {
        _wallets = wallets;
        _transactions = transactions;
    }

    public async Task<IEnumerable<TransactionResponse>> GetHistoryAsync(string studentId)
    {
        var wallet = await _wallets.GetByStudentIdAsync(studentId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        var txs = await _transactions.GetByWalletIdAsync(wallet.WalletId);
        return txs.Select(MapToResponse);
    }

    public async Task<IEnumerable<DailySummaryResponse>> GetDailySummaryAsync(string studentId)
    {
        var wallet = await _wallets.GetByStudentIdAsync(studentId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        var txs = await _transactions.GetByWalletIdAsync(wallet.WalletId);

        return txs
            .GroupBy(t => DateOnly.FromDateTime(t.CreatedAt))
            .OrderByDescending(g => g.Key)
            .Select(g => new DailySummaryResponse
            {
                Date = g.Key,
                TotalDeposits = g.Where(t => t.Type == "Deposit").Sum(t => t.Amount),
                TotalPayments = g.Where(t => t.Type == "Payment").Sum(t => t.Amount),
                TotalTransfersOut = g.Where(t => t.Type == "TransferOut").Sum(t => t.Amount),
                TotalTransfersIn = g.Where(t => t.Type == "TransferIn").Sum(t => t.Amount),
                TransactionCount = g.Count()
            });
    }

    public async Task<TotalsResponse> GetTotalsAsync(string studentId)
    {
        var wallet = await _wallets.GetByStudentIdAsync(studentId)
            ?? throw new KeyNotFoundException("Wallet not found.");

        var txs = await _transactions.GetByWalletIdAsync(wallet.WalletId);
        var list = txs.ToList();

        var deposits = list.Where(t => t.Type == "Deposit").Sum(t => t.Amount);
        var payments = list.Where(t => t.Type == "Payment").Sum(t => t.Amount);
        var transfersOut = list.Where(t => t.Type == "TransferOut").Sum(t => t.Amount);
        var transfersIn = list.Where(t => t.Type == "TransferIn").Sum(t => t.Amount);

        return new TotalsResponse
        {
            TotalDeposits = deposits,
            TotalPayments = payments,
            TotalTransfersOut = transfersOut,
            TotalTransfersIn = transfersIn,
            NetBalance = deposits + transfersIn - payments - transfersOut
        };
    }

    private static TransactionResponse MapToResponse(Models.Transaction tx) => new()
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
