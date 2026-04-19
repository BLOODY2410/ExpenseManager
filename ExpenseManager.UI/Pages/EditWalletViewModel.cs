using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Storage;

namespace ExpenseManager.UI.ViewModels;

[QueryProperty(nameof(WalletId), "walletId")]
public partial class EditWalletViewModel : ObservableObject
{
    private readonly IWalletService _walletService;

    [ObservableProperty]
    private string _walletId = string.Empty;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _selectedType = WalletType.Cash.ToString();

    public ObservableCollection<string> WalletTypes { get; }

    public EditWalletViewModel(IWalletService walletService)
    {
        _walletService = walletService;
        WalletTypes = new ObservableCollection<string>(Enum.GetNames(typeof(WalletType)));
    }

    partial void OnWalletIdChanged(string value)
    {
        if (Guid.TryParse(value, out var id))
        {
            _ = LoadWalletDataAsync(id);
        }
    }

    private async Task LoadWalletDataAsync(Guid id)
    {
        var wallets = await _walletService.GetWalletsAsync();
        var wallet = wallets.FirstOrDefault(w => w.Id == id);
        if (wallet != null)
        {
            Name = wallet.Name;
            SelectedType = wallet.Type;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name)) return;

        if (Guid.TryParse(WalletId, out var id))
        {
            await _walletService.UpdateWalletAsync(id, Name, SelectedType);
            await Shell.Current.GoToAsync("..");
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}