using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Services.Interfaces;
using ExpenseManager.Storage;

namespace ExpenseManager.UI.ViewModels;

[QueryProperty("TransactionId", "transactionId")]
public partial class EditTransactionViewModel : ObservableObject
{
    private readonly ITransactionService _transactionService;

    [ObservableProperty]
    private string _transactionId = string.Empty;

    [ObservableProperty]
    private string _amount = string.Empty;

    [ObservableProperty]
    private string _note = string.Empty;

    [ObservableProperty]
    private bool _isIncome;

    [ObservableProperty]
    private string _selectedCategory = string.Empty;

    public ObservableCollection<string> Categories { get; }

    public EditTransactionViewModel(ITransactionService transactionService)
    {
        _transactionService = transactionService;
        Categories = new ObservableCollection<string>(Enum.GetNames(typeof(TransactionCategory)));
    }

    partial void OnTransactionIdChanged(string value)
    {
        if (Guid.TryParse(value, out var id))
        {
            _ = LoadDataAsync(id);
        }
    }

    private async Task LoadDataAsync(Guid id)
    {
        var data = await _transactionService.GetTransactionForEditAsync(id);
        if (data != null)
        {
            Amount = data.Value.Amount.ToString("F2");
            SelectedCategory = data.Value.Category;
            Note = data.Value.Note;
            IsIncome = data.Value.IsIncome;
        }
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var amountStr = Amount.Replace(',', '.');
        if (!decimal.TryParse(amountStr, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var parsedAmount) || parsedAmount <= 0) return;

        if (Guid.TryParse(TransactionId, out var id))
        {
            await _transactionService.UpdateTransactionAsync(id, parsedAmount, SelectedCategory, Note, IsIncome);
            await Shell.Current.GoToAsync("..");
        }
    }

    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }
}