using System.Collections.Generic;
using System.Linq;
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

    [ObservableProperty]
    private bool _isBusy;

    private List<WalletListDto> _allWallets = new();

    [ObservableProperty]
    private string _searchQuery = string.Empty;

    [ObservableProperty]
    private string _selectedSort = "За алфавітом (А-Я)";

    public List<string> SortOptions { get; } = new() { "За алфавітом (А-Я)", "За алфавітом (Я-А)" };

    public WalletsViewModel(IWalletService walletService)
    {
        _walletService = walletService;
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilters();
    partial void OnSelectedSortChanged(string value) => ApplyFilters();

    [RelayCommand]
    public async Task LoadWalletsAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;

            _allWallets = (await _walletService.GetWalletsAsync()).ToList();
            ApplyFilters();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void ApplyFilters()
    {
        var filtered = _allWallets.AsEnumerable();

        // Пошук
        if (!string.IsNullOrWhiteSpace(SearchQuery))
        {
            filtered = filtered.Where(w => w.Name.Contains(SearchQuery, System.StringComparison.OrdinalIgnoreCase));
        }

        // Сортування
        if (SelectedSort == "За алфавітом (А-Я)")
        {
            filtered = filtered.OrderBy(w => w.Name);
        }
        else if (SelectedSort == "За алфавітом (Я-А)")
        {
            filtered = filtered.OrderByDescending(w => w.Name);
        }

        Wallets.Clear();
        foreach (var item in filtered)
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

    [RelayCommand]
    private async Task GoToAddWalletAsync()
    {
        await Shell.Current.GoToAsync("AddWalletPage");
    }
}