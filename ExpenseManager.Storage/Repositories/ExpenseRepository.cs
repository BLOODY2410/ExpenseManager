using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using ExpenseManager.Storage.Database;
using ExpenseManager.Storage.Models;

namespace ExpenseManager.Storage.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        private readonly DatabaseContext _context;

        public ExpenseRepository(DatabaseContext context)
        {
            _context = context;
        }

        public async Task<List<WalletData>> GetAllWalletsAsync()
            => await _context.GetAllAsync<WalletData>();

        public async Task<WalletData?> GetWalletByGuidAsync(Guid guid)
            => await _context.GetByGuidAsync<WalletData>(guid);

        public async Task<WalletData?> GetWalletByIdAsync(int id)
            => await _context.GetByIdAsync<WalletData>(id);

        public async Task<TransactionData?> GetTransactionByGuidAsync(Guid guid)
            => await _context.GetByGuidAsync<TransactionData>(guid);

        public async Task<List<TransactionData>> GetTransactionsByWalletGuidAsync(Guid walletGuid)
        {
            var wallet = await GetWalletByGuidAsync(walletGuid);
            if (wallet == null)
                return new List<TransactionData>();

            return await _context.GetTransactionsByWalletIdAsync(wallet.Id);
        }

        public async Task AddWalletAsync(WalletData wallet)
            => await _context.InsertAsync(wallet);

        public async Task AddTransactionAsync(TransactionData transaction)
            => await _context.InsertAsync(transaction);

        public async Task UpdateWalletAsync(WalletData wallet)
            => await _context.UpdateAsync(wallet);

        public async Task UpdateTransactionAsync(TransactionData transaction)
            => await _context.UpdateAsync(transaction);

        public async Task DeleteTransactionAsync(Guid guid)
        {
            var transaction = await GetTransactionByGuidAsync(guid);
            if (transaction != null)
            {
                await _context.DeleteAsync(transaction);
            }
        }

        public async Task DeleteWalletAsync(Guid guid)
        {
            var wallet = await GetWalletByGuidAsync(guid);
            if (wallet != null)
            {
                // Спочатку видаляємо всі транзакції цього гаманця (каскадне видалення)
                var transactions = await GetTransactionsByWalletGuidAsync(guid);
                foreach (var tx in transactions)
                {
                    await _context.DeleteAsync(tx);
                }
                
                // Потім видаляємо сам гаманець
                await _context.DeleteAsync(wallet);
            }
        }
    }
}
