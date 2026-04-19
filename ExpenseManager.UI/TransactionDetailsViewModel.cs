using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ExpenseManager.Services.DTOs;
using ExpenseManager.Services.Interfaces;

namespace ExpenseManager.UI.ViewModels;

[QueryProperty(nameof(TransactionId), "transactionId")]
public partial class TransactionDetailsViewModel : ObservableObject
{
    private readonly ITransactionService _transactionService;

    [ObservableProperty]
    private string _transactionId = string.Empty;

    [ObservableProperty]
    private TransactionDetailsDto? _transaction;

    [ObservableProperty]
    private bool _isBusy;

    public TransactionDetailsViewModel(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    partial void OnTransactionIdChanged(string value)
    {
        if (Guid.TryParse(value, out var id))
        {
            _ = LoadTransactionDetailsAsync(id);
        }
    }

    private async Task LoadTransactionDetailsAsync(Guid transactionId)
    {
        if (IsBusy)
            return;
        
        try
        {
            IsBusy = true;
            Transaction = await _transactionService.GetTransactionDetailsAsync(transactionId);
        }
        finally
        {
            IsBusy = false;
        }
    }

    [RelayCommand]
    private async Task GoBack()
    {
        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task EditTransactionAsync()
    {
        await Shell.Current.GoToAsync($"EditTransactionPage?transactionId={TransactionId}");
    }

    [RelayCommand]
    private async Task DeleteTransactionAsync()
    {
        bool confirm = await Shell.Current.DisplayAlert("Підтвердження", "Ви впевнені, що хочете видалити цю транзакцію?", "Так", "Ні");
        if (!confirm) return;

        if (Guid.TryParse(TransactionId, out var id))
        {
            await _transactionService.DeleteTransactionAsync(id);
            await Shell.Current.GoToAsync("..");
        }
    }
}