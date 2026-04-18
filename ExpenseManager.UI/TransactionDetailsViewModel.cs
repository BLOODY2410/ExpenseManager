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

    public TransactionDetailsViewModel(ITransactionService transactionService)
    {
        _transactionService = transactionService;
    }

    partial void OnTransactionIdChanged(string value)
    {
        if (Guid.TryParse(value, out var id))
        {
            Transaction = _transactionService.GetTransactionDetails(id);
        }
    }

    [RelayCommand]
    private async Task GoBack()
    {
        await Shell.Current.GoToAsync("..");
    }
}