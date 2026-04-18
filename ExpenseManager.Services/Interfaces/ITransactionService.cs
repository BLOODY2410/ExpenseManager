using System;
using ExpenseManager.Services.DTOs;

namespace ExpenseManager.Services.Interfaces
{
    public interface ITransactionService
    {
        TransactionDetailsDto? GetTransactionDetails(Guid transactionId);
    }
}