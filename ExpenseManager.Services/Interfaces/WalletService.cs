using System.Collections.Generic;
using System;
using System.Linq;
using ExpenseManager.Services.DTOs;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Services.Repositories;

namespace ExpenseManager.Services.Implementations
{
    public class WalletService : IWalletService
    {
        private readonly IExpenseRepository _repository;

        public WalletService(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public IReadOnlyList<WalletListDto> GetWallets()
        {
            var wallets = _repository.GetAllWallets();
            return wallets.Select(w =>
            {
                var txs = _repository.GetTransactionsByWalletId(w.Id);
                var balance = txs.Sum(t => t.Amount);
                
                return new WalletListDto(w.Id, w.Name, w.Type.ToString(), $"{balance} ₴");
            }).ToList();
        }

        public WalletDetailsDto? GetWalletDetails(Guid walletId)
        {
            var wallet = _repository.GetWalletById(walletId);
            if (wallet == null)
            {
                return null;
            }

            var transactions = _repository.GetTransactionsByWalletId(walletId)
                .OrderByDescending(t => t.OccurredAt)
                .ToList();

            var balance = transactions.Sum(t => t.Amount);

            var transactionDtos = transactions.Select(t => new TransactionListDto(
                t.Id,
                t.Category.ToString(),
                t.OccurredAt.ToString("dd.MM.yyyy HH:mm"),
                t.Amount > 0 ? $"+{t.Amount:N2} ₴" : $"{t.Amount:N2} ₴",
                t.Amount > 0
            )).ToList();

            return new WalletDetailsDto(wallet.Id, wallet.Name, $"Тип: {wallet.Type}",
                $"Баланс: {balance:N2} ₴", $"Створено: {wallet.CreatedAt:dd.MM.yyyy}",
                transactions.Count,
                transactionDtos);
        }
    }
}