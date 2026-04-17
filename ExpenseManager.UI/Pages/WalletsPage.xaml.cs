using System.Collections.ObjectModel;
using ExpenseManager.Models;
using ExpenseManager.Services;
using ExpenseManager.Storage;

namespace ExpenseManager.UI.Pages;


public partial class WalletsPage : ContentPage
{
    private readonly IStorageService _storageService;

    
    public ObservableCollection<WalletViewModel> Wallets { get; } = new();

    public WalletsPage(IStorageService storageService)
    {
        InitializeComponent();
        _storageService = storageService;
        BindingContext = this;
    }

   
    protected override void OnAppearing()
    {
        base.OnAppearing();
        LoadWallets();
    }

    
    private void LoadWallets()
    {
        Wallets.Clear();

        var wallets = _storageService.GetWallets();
        foreach (var walletData in wallets)
        {
            var walletVm = new WalletViewModel(walletData);

            // Завантажуємо транзакції для обчислення балансу
            var transactions = _storageService.GetTransactionsByWalletId(walletData.Id);
            foreach (var transaction in transactions)
            {
                walletVm.Transactions.Add(new TransactionViewModel(transaction));
            }

            Wallets.Add(walletVm);
        }

        
    }

  
    private async void OnWalletSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is WalletViewModel selectedWallet)
        {
            
            WalletsCollectionView.SelectedItem = null;
            
            
            await Shell.Current.GoToAsync($"{nameof(WalletDetailsPage)}?walletId={selectedWallet.Data.Id}");
        }
    }
}
