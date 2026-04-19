using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using ExpenseManager.Services.DTOs;

namespace ExpenseManager.Services.Interfaces
{
    public interface IWalletService
    {
        Task<IReadOnlyList<WalletListDto>> GetWalletsAsync();
        Task<WalletDetailsDto?> GetWalletDetailsAsync(Guid walletId);
        Task AddWalletAsync(string name, string typeString);
        Task UpdateWalletAsync(Guid walletId, string name, string typeString);
        Task DeleteWalletAsync(Guid walletId);
    }
}
