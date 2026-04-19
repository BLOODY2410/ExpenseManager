using ExpenseManager.UI.ViewModels;

namespace ExpenseManager.UI.Pages;

public partial class WalletDetailsPage : ContentPage
{
    public WalletDetailsPage(WalletDetailsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    // Перевизначаємо OnAppearing, щоб дані оновлювались, коли ми повертаємось на цю сторінку
    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        if (BindingContext is WalletDetailsViewModel vm)
        {
            vm.LoadWalletDataCommand.Execute(null);
        }
    }
}