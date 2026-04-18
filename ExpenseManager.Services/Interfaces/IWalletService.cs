using System;
using System.Collections.Generic;
using ExpenseManager.Services.DTOs;

namespace ExpenseManager.Services.Interfaces
{
    public interface IWalletService
    {
        IReadOnlyList<WalletListDto> GetWallets();
        WalletDetailsDto? GetWalletDetails(Guid walletId);
    }
}
