namespace backend.DTOs.Reports;

public class DailySummaryResponse
{
    public DateOnly Date { get; set; }
    public decimal TotalDeposits { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal TotalTransfersOut { get; set; }
    public decimal TotalTransfersIn { get; set; }
    public int TransactionCount { get; set; }
}
