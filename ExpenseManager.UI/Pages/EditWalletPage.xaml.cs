using ExpenseManager.UI.ViewModels;

namespace ExpenseManager.UI.Pages;

public partial class EditWalletPage : ContentPage
{
    public EditWalletPage(EditWalletViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}