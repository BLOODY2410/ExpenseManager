using System;
using System.Collections.Generic;
using ExpenseManager.Storage;

namespace ExpenseManager.Services
{
    public interface IStorageService
    {
        IReadOnlyList<WalletData> GetWallets();
        WalletData? GetWalletById(Guid id);
        IReadOnlyList<TransactionData> GetTransactionsByWalletId(Guid walletId);
        TransactionData? GetTransactionById(Guid id);
    }
}