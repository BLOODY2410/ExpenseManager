using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Services.DTOs;
using ExpenseManager.Services.Interfaces;

namespace ExpenseManager.UI.ViewModels;

public partial class WalletsViewModel : ObservableObject
{
    private readonly IWalletService _walletService;

    [ObservableProperty]
    private ObservableCollection<WalletListDto> _wallets = new();

    [ObservableProperty]
    private WalletListDto? _selectedWallet;

    public WalletsViewModel(IWalletService walletService)
    {
        _walletService = walletService;
    }

    [RelayCommand]
    public void LoadWallets()
    {
        Wallets.Clear();
        var walletsData = _walletService.GetWallets();
        foreach (var item in walletsData)
        {
            Wallets.Add(item);
        }
    }

    [RelayCommand]
    private async Task WalletSelected(WalletListDto? selectedWallet)
    {
        if (selectedWallet == null) return;
        
        SelectedWallet = null; // Знімаємо виділення візуально
        await Shell.Current.GoToAsync($"WalletDetailsPage?walletId={selectedWallet.Id}");
    }
}