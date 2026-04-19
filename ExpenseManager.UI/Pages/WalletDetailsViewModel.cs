using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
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
    private object? _selectedTransaction;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private ObservableCollection<TransactionListDto> _transactions = new();

    private List<TransactionListDto> _allTransactions = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private string _selectedFilter = "Всі";

    public List<string> FilterOptions { get; } = new() { "Всі", "Тільки доходи", "Тільки витрати" };

    public WalletDetailsViewModel(IWalletService walletService)
    {
        _walletService = walletService;
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilters();
    partial void OnSelectedFilterChanged(string value) => ApplyFilters();

    [RelayCommand]
    public async Task LoadWalletDataAsync()
    {
        if (IsBusy || string.IsNullOrEmpty(WalletId) || !Guid.TryParse(WalletId, out var id)) return;
        
        IsBusy = true;
        try
        {
            Wallet = await _walletService.GetWalletDetailsAsync(id);
            if (Wallet != null)
            {
                _allTransactions = Wallet.Transactions.ToList();
                ApplyFilters();
            }
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilters()
    {
        var filtered = _allTransactions.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            filtered = filtered.Where(t => t.Category.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedFilter == "Тільки доходи")
        {
            filtered = filtered.Where(t => t.IsIncome);
        }
        else if (SelectedFilter == "Тільки витрати")
        {
            filtered = filtered.Where(t => !t.IsIncome);
        }

        Transactions.Clear();
        foreach (var item in filtered)
        {
            Transactions.Add(item);
        }
    }

    [RelayCommand]
    private async Task GoToAddTransactionAsync()
    {
        await Shell.Current.GoToAsync($"AddTransactionPage?walletId={WalletId}");
    }

    [RelayCommand]
    private async Task TransactionSelected(object? selectedItem)
    {
        if (selectedItem == null) return;
        
        SelectedTransaction = null; // Знімаємо візуальне виділення у списку
        
        var idProp = selectedItem.GetType().GetProperty("Id") ?? selectedItem.GetType().GetProperty("Guid");
        if (idProp != null)
        {
            var id = idProp.GetValue(selectedItem)?.ToString();
            await Shell.Current.GoToAsync($"TransactionDetailsPage?transactionId={id}");
        }
    }

    [RelayCommand]
    private async Task DeleteWalletAsync()
    {
        bool confirm = await Shell.Current.DisplayAlert("Підтвердження", "Ви впевнені, що хочете видалити цей гаманець? Усі пов'язані транзакції також будуть безповоротно видалені.", "Так", "Ні");
        if (!confirm) return;

        if (Guid.TryParse(WalletId, out var id))
        {
            await _walletService.DeleteWalletAsync(id);
            await Shell.Current.GoToAsync("..");
        }
    }

    [RelayCommand]
    private async Task EditWalletAsync()
    {
        await Shell.Current.GoToAsync($"EditWalletPage?walletId={WalletId}");
    }
}