namespace backend.DTOs.Reports;

public class TotalsResponse
{
    public decimal TotalDeposits { get; set; }
    public decimal TotalPayments { get; set; }
    public decimal TotalTransfersOut { get; set; }
    public decimal TotalTransfersIn { get; set; }
    public decimal NetBalance { get; set; }
}
