using backend.DTOs.Reports;
using backend.DTOs.Transaction;

namespace backend.Services.Interfaces;

public interface IReportService
{
    Task<IEnumerable<TransactionResponse>> GetHistoryAsync(string studentId);
    Task<IEnumerable<DailySummaryResponse>> GetDailySummaryAsync(string studentId);
    Task<TotalsResponse> GetTotalsAsync(string studentId);
}
