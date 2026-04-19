using System;
using System.Threading.Tasks;
using ExpenseManager.Services.DTOs;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Storage.Repositories;

namespace ExpenseManager.Services.Implementations
{
    public class TransactionService : ITransactionService
    {
        private readonly IExpenseRepository _repository;

        public TransactionService(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<TransactionDetailsDto?> GetTransactionDetailsAsync(Guid transactionId)
        {
            var transaction = await _repository.GetTransactionByGuidAsync(transactionId);
            if (transaction == null) return null;

            var wallet = await _repository.GetWalletByIdAsync(transaction.WalletId);
            var isIncome = transaction.Amount > 0;

            return new TransactionDetailsDto(
                transaction.Guid,
                isIncome ? $"+{transaction.Amount:N2} ₴" : $"{transaction.Amount:N2} ₴",
                isIncome ? "▼ Дохід" : "▲ Витрата",
                transaction.OccurredAt.ToString("dd.MM.yyyy HH:mm:ss"),
                transaction.Category.ToString(),
                string.IsNullOrEmpty(transaction.Note) ? "—" : transaction.Note,
                wallet?.Name ?? transaction.WalletId.ToString(),
                isIncome
            );
        }

        public async Task<(decimal Amount, string Category, string Note, bool IsIncome)?> GetTransactionForEditAsync(Guid transactionId)
        {
            var t = await _repository.GetTransactionByGuidAsync(transactionId);
            if (t == null) return null;
            return (Math.Abs(t.Amount), t.Category.ToString(), t.Note ?? string.Empty, t.Amount > 0);
        }

        public async Task AddTransactionAsync(Guid walletGuid, decimal amount, string categoryString, string note, bool isIncome)
        {
            var wallet = await _repository.GetWalletByGuidAsync(walletGuid);
            if (wallet == null) throw new Exception("Гаманець не знайдено");

            var finalAmount = isIncome ? Math.Abs(amount) : -Math.Abs(amount);

            var transaction = new ExpenseManager.Storage.Models.TransactionData
            {
                Guid = Guid.NewGuid(),
                WalletId = wallet.Id,
                Amount = finalAmount,
                Category = Enum.Parse<ExpenseManager.Storage.TransactionCategory>(categoryString),
                OccurredAt = DateTime.UtcNow,
                Note = note
            };
            
            await _repository.AddTransactionAsync(transaction);
        }

        public async Task UpdateTransactionAsync(Guid transactionId, decimal amount, string categoryString, string note, bool isIncome)
        {
            var transaction = await _repository.GetTransactionByGuidAsync(transactionId);
            if (transaction != null)
            {
                transaction.Amount = isIncome ? Math.Abs(amount) : -Math.Abs(amount);
                transaction.Category = Enum.Parse<ExpenseManager.Storage.TransactionCategory>(categoryString);
                transaction.Note = note;
                await _repository.UpdateTransactionAsync(transaction);
            }
        }

        public async Task DeleteTransactionAsync(Guid transactionId)
        {
            await _repository.DeleteTransactionAsync(transactionId);
        }
    }
}