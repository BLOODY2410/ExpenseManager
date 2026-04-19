using ExpenseManager.UI.ViewModels;

namespace ExpenseManager.UI.Pages;

public partial class AddWalletPage : ContentPage
{
    public AddWalletPage(AddWalletViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}