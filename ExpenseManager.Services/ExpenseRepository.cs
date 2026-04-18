using System;
using System.Collections.Generic;
using System.Linq;
using ExpenseManager.Storage;

namespace ExpenseManager.Services.Repositories
{
    public class ExpenseRepository : IExpenseRepository
    {
        public IReadOnlyList<WalletData> GetAllWallets()
        {
            return FakeStorage.Wallets;
        }

        public WalletData? GetWalletById(Guid id)
        {
            return FakeStorage.Wallets.FirstOrDefault(w => w.Id == id);
        }

        public IReadOnlyList<TransactionData> GetTransactionsByWalletId(Guid walletId)
        {
            return FakeStorage.Transactions.Where(t => t.WalletId == walletId).ToList();
        }

        public TransactionData? GetTransactionById(Guid id)
        {
            return FakeStorage.Transactions.FirstOrDefault(t => t.Id == id);
        }
    }
}