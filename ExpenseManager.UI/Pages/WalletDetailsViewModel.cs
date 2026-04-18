using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Services.DTOs;
using ExpenseManager.Services.Interfaces;

namespace ExpenseManager.UI.ViewModels;

[QueryProperty(nameof(WalletId), "walletId")]
public partial class WalletDetailsViewModel : ObservableObject
{
    private readonly IWalletService _walletService;
    
    [ObservableProperty]
    private string _walletId = string.Empty;

    [ObservableProperty]
    private WalletDetailsDto? _wallet;

    [ObservableProperty]
    private ObservableCollection<TransactionListDto> _transactions = new();
    
    [ObservableProperty]
    private TransactionListDto? _selectedTransaction;

    public WalletDetailsViewModel(IWalletService walletService)
    {
        _walletService = walletService;
    }

    partial void OnWalletIdChanged(string value)
    {
        if (Guid.TryParse(value, out var id))
        {
            LoadWalletDetails(id);
        }
    }

    private void LoadWalletDetails(Guid walletId)
    {
        var walletDetails = _walletService.GetWalletDetails(walletId);
        if (walletDetails != null)
        {
            Wallet = walletDetails;
            Transactions.Clear();
            foreach (var tx in walletDetails.Transactions)
            {
                Transactions.Add(tx);
            }
        }
    }

    [RelayCommand]
    private async Task TransactionSelected(TransactionListDto? selectedTransaction)
    {
        if (selectedTransaction == null) return;

        SelectedTransaction = null;
        await Shell.Current.GoToAsync($"TransactionDetailsPage?transactionId={selectedTransaction.Id}");
    }
}