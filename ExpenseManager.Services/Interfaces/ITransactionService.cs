using System;
using System.Threading.Tasks;
using ExpenseManager.Services.DTOs;

namespace ExpenseManager.Services.Interfaces
{
    public interface ITransactionService
    {
        Task<TransactionDetailsDto?> GetTransactionDetailsAsync(Guid transactionId);
        Task<(decimal Amount, string Category, string Note, bool IsIncome)?> GetTransactionForEditAsync(Guid transactionId);
        Task AddTransactionAsync(Guid walletGuid, decimal amount, string categoryString, string note, bool isIncome);
        Task UpdateTransactionAsync(Guid transactionId, decimal amount, string categoryString, string note, bool isIncome);
        Task DeleteTransactionAsync(Guid transactionId);
    }
}