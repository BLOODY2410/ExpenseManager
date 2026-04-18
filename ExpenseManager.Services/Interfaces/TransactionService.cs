using System;
using ExpenseManager.Services.DTOs;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Services.Repositories;

namespace ExpenseManager.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly IExpenseRepository _repository;

        public TransactionService(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public TransactionDetailsDto? GetTransactionDetails(Guid transactionId)
        {
            var transaction = _repository.GetTransactionById(transactionId);
            if (transaction == null) return null;

            var wallet = _repository.GetWalletById(transaction.WalletId);
            var isIncome = transaction.Amount > 0;

            return new TransactionDetailsDto(
                transaction.Id,
                isIncome ? $"+{transaction.Amount:N2} ₴" : $"{transaction.Amount:N2} ₴",
                isIncome ? "▼ Дохід" : "▲ Витрата",
                transaction.OccurredAt.ToString("dd.MM.yyyy HH:mm:ss"),
                transaction.Category.ToString(),
                string.IsNullOrEmpty(transaction.Note) ? "—" : transaction.Note,
                wallet?.Name ?? transaction.WalletId.ToString(),
                isIncome
            );
        }
    }
}