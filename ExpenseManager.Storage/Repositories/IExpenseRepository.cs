using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExpenseManager.Storage.Models;

namespace ExpenseManager.Storage.Repositories
{
    public interface IExpenseRepository
    {
        Task<List<WalletData>> GetAllWalletsAsync();
        Task<WalletData?> GetWalletByGuidAsync(Guid guid);
        Task<WalletData?> GetWalletByIdAsync(int id);
        Task<TransactionData?> GetTransactionByGuidAsync(Guid guid);
        Task<List<TransactionData>> GetTransactionsByWalletGuidAsync(Guid walletGuid);
        Task AddWalletAsync(WalletData wallet);
        Task AddTransactionAsync(TransactionData transaction);
        Task UpdateWalletAsync(WalletData wallet);
        Task UpdateTransactionAsync(TransactionData transaction);
        Task DeleteTransactionAsync(Guid guid);
        Task DeleteWalletAsync(Guid guid);
    }
}