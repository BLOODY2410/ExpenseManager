namespace ExpenseManager.UI;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(Pages.WalletDetailsPage), typeof(Pages.WalletDetailsPage));
        Routing.RegisterRoute(nameof(Pages.TransactionDetailsPage), typeof(Pages.TransactionDetailsPage));
    }
}