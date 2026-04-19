using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Storage;

namespace ExpenseManager.UI.ViewModels;

[QueryProperty(nameof(WalletId), "walletId")]
public partial class AddTransactionViewModel : ObservableObject
{
    private readonly ITransactionService _transactionService;

    [ObservableProperty]
    private string _walletId = string.Empty;

    [ObservableProperty]
    private string _amount = string.Empty;

    [ObservableProperty]
    private string _note = string.Empty;

    [ObservableProperty]
    private bool _isIncome;

    [ObservableProperty]
    private string _selectedCategory = TransactionCategory.Groceries.ToString();

    public ObservableCollection<string> Categories { get; }

    public AddTransactionViewModel(ITransactionService transactionService)
    {
        _transactionService = transactionService;
        Categories = new ObservableCollection<string>(Enum.GetNames(typeof(TransactionCategory)));
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // Змінюємо кому на крапку, щоб парсинг пройшов успішно незалежно від мови клавіатури
        var amountStr = Amount.Replace(',', '.');
        
        if (!decimal.TryParse(amountStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var parsedAmount) || parsedAmount <= 0)
        {
            await Shell.Current.DisplayAlert("Помилка", "Введіть коректну суму більше нуля", "OK");
            return;
        }

        if (Guid.TryParse(WalletId, out var id))
        {
            await _transactionService.AddTransactionAsync(id, parsedAmount, SelectedCategory, Note, IsIncome);
            
            // Повертаємося назад після збереження
            await Shell.Current.GoToAsync("..");
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}