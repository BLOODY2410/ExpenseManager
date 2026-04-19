using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Storage;

namespace ExpenseManager.UI.ViewModels;

public partial class AddWalletViewModel : ObservableObject
{
    private readonly IWalletService _walletService;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _selectedType = WalletType.Cash.ToString();

    public ObservableCollection<string> WalletTypes { get; }

    public AddWalletViewModel(IWalletService walletService)
    {
        _walletService = walletService;
        WalletTypes = new ObservableCollection<string>(Enum.GetNames(typeof(WalletType)));
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert("Помилка", "Введіть назву гаманця", "OK");
            return;
        }

        await _walletService.AddWalletAsync(Name, SelectedType);
        
        // Повертаємось на головний екран
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}