using System.Collections.Generic;
using System;
using System.Linq;
using System.Threading.Tasks;
using ExpenseManager.Services.DTOs;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Storage.Repositories;

namespace ExpenseManager.Services.Implementations
{
    public class WalletService : IWalletService
    {
        private readonly IExpenseRepository _repository;

        public WalletService(IExpenseRepository repository)
        {
            _repository = repository;
        }

        public async Task<IReadOnlyList<WalletListDto>> GetWalletsAsync()
        {
            await Task.Delay(500); // Імітація затримки мережі/БД
            var wallets = await _repository.GetAllWalletsAsync();

            var walletDtos = new List<WalletListDto>();
            foreach (var w in wallets)
            {
                var txs = await _repository.GetTransactionsByWalletGuidAsync(w.Guid);
                var balance = txs.Sum(t => t.Amount);
                walletDtos.Add(new WalletListDto(w.Guid, w.Name, $"{balance:N2} ₴", w.Type.ToString()));
            }
            return walletDtos;
        }

        public async Task<WalletDetailsDto?> GetWalletDetailsAsync(Guid walletGuid)
        {
            await Task.Delay(500); // Імітація затримки мережі/БД
            var wallet = await _repository.GetWalletByGuidAsync(walletGuid);
            if (wallet == null)
            {
                return null;
            }

            var transactions = (await _repository.GetTransactionsByWalletGuidAsync(walletGuid))
                .OrderByDescending(t => t.OccurredAt)
                .ToList();

            var balance = transactions.Sum(t => t.Amount);

            var transactionDtos = transactions.Select(t => new TransactionListDto(
                t.Guid,
                t.Category.ToString(),
                t.OccurredAt.ToString("dd.MM.yyyy HH:mm"),
                t.Amount > 0 ? $"+{t.Amount:N2} ₴" : $"{t.Amount:N2} ₴",
                t.Amount > 0
            )).ToList();

            return new WalletDetailsDto(wallet.Guid, wallet.Name, $"Тип: {wallet.Type}",
                $"Баланс: {balance:N2} ₴", $"Створено: {wallet.CreatedAt:dd.MM.yyyy}",
                transactions.Count,
                transactionDtos);
        }

        public async Task AddWalletAsync(string name, string typeString)
        {
            var wallet = new ExpenseManager.Storage.Models.WalletData
            {
                Guid = Guid.NewGuid(),
                Name = name,
                Type = Enum.Parse<ExpenseManager.Storage.WalletType>(typeString),
                CreatedAt = DateTime.UtcNow
            };
            await _repository.AddWalletAsync(wallet);
        }

        public async Task UpdateWalletAsync(Guid walletId, string name, string typeString)
        {
            var wallet = await _repository.GetWalletByGuidAsync(walletId);
            if (wallet != null)
            {
                wallet.Name = name;
                wallet.Type = Enum.Parse<ExpenseManager.Storage.WalletType>(typeString);
                await _repository.UpdateWalletAsync(wallet);
            }
        }

        public async Task DeleteWalletAsync(Guid walletId)
        {
            await _repository.DeleteWalletAsync(walletId);
        }
    }
}