namespace ExpenseManager.UI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(Pages.WalletDetailsPage), typeof(Pages.WalletDetailsPage));
        Routing.RegisterRoute(nameof(Pages.TransactionDetailsPage), typeof(Pages.TransactionDetailsPage));
        Routing.RegisterRoute(nameof(Pages.AddWalletPage), typeof(Pages.AddWalletPage));
        Routing.RegisterRoute(nameof(Pages.AddTransactionPage), typeof(Pages.AddTransactionPage));
        Routing.RegisterRoute(nameof(Pages.EditWalletPage), typeof(Pages.EditWalletPage));
        Routing.RegisterRoute(nameof(Pages.EditTransactionPage), typeof(Pages.EditTransactionPage));

    }
}