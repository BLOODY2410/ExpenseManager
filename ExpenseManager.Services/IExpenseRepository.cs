using System;
using System.Collections.Generic;
using ExpenseManager.Storage;

namespace ExpenseManager.Services.Repositories
{
    public interface IExpenseRepository
    {
        IReadOnlyList<WalletData> GetAllWallets();
        WalletData? GetWalletById(Guid id);
        IReadOnlyList<TransactionData> GetTransactionsByWalletId(Guid walletId);
        TransactionData? GetTransactionById(Guid id);
    }
}