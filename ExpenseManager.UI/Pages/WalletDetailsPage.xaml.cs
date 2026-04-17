using System.Collections.ObjectModel;
using ExpenseManager.Models;
using ExpenseManager.Services;
using ExpenseManager.Storage;

namespace ExpenseManager.UI.Pages;


[QueryProperty(nameof(WalletIdString), "walletId")]
public partial class WalletDetailsPage : ContentPage
{
    private readonly IStorageService _storageService;

    private string _walletIdString = string.Empty;

  
    public ObservableCollection<TransactionViewModel> Transactions { get; } = new();

 
    public WalletViewModel? CurrentWallet { get; private set; }

    public WalletDetailsPage(IStorageService storageService)
    {
        InitializeComponent();
        _storageService = storageService;
        BindingContext = this;
    }

  
    public string WalletIdString
    {
        get => _walletIdString;
        set => _walletIdString = Uri.UnescapeDataString(value ?? string.Empty);
    }


    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        if (!string.IsNullOrWhiteSpace(_walletIdString) &&
            Guid.TryParse(_walletIdString, out var walletId))
        {
            LoadWalletDetails(walletId);
        }
    }

   
    private void LoadWalletDetails(Guid walletId)
    {
        var walletData = _storageService.GetWalletById(walletId);
        if (walletData == null)
        {
            DisplayAlert("Помилка", "Гаманець не знайдено", "OK");
            return;
        }

        // Створюємо ViewModel для гаманця
        CurrentWallet = new WalletViewModel(walletData);

        // Завантажуємо та сортуємо транзакції (новіші зверху)
        var transactions = _storageService.GetTransactionsByWalletId(walletId);
        Transactions.Clear();
        foreach (var tx in transactions.OrderByDescending(t => t.OccurredAt))
        {
            var txVm = new TransactionViewModel(tx);
            Transactions.Add(txVm);
            CurrentWallet.Transactions.Add(txVm); // для обчислення балансу
        }

        // Оновлюємо поля інформації про гаманець
        WalletNameLabel.Text    = CurrentWallet.Data.Name;
        WalletTypeLabel.Text    = $"Тип: {CurrentWallet.FormattedType}";
        WalletBalanceLabel.Text = $"Баланс: {CurrentWallet.FormattedBalance}";
        WalletCreatedLabel.Text = $"Створено: {CurrentWallet.Data.CreatedAt:dd.MM.yyyy}";
        WalletCountLabel.Text   = $"Транзакцій: {CurrentWallet.TransactionsCount}";

        // Оновлюємо список транзакцій
    }

   
    private async void OnTransactionSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is TransactionViewModel selected)
        {
            TransactionsCollectionView.SelectedItem = null;
            await Shell.Current.GoToAsync(
                $"{nameof(TransactionDetailsPage)}?transactionId={selected.Data.Id}");
        }
    }
}
