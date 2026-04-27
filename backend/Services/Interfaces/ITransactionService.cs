using backend.DTOs.Transaction;

namespace backend.Services.Interfaces;

public interface ITransactionService
{
    Task<TransactionResponse> DepositAsync(string studentId, DepositRequest request);
    Task<TransactionResponse> PayAsync(string studentId, PaymentRequest request);
    Task<TransactionResponse> TransferAsync(string studentId, TransferRequest request);
}
