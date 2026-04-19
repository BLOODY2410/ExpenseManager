using ExpenseManager.UI.ViewModels;

namespace ExpenseManager.UI.Pages;

public partial class AddTransactionPage : ContentPage
{
    public AddTransactionPage(AddTransactionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}