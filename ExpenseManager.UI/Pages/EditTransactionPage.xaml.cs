using ExpenseManager.UI.ViewModels;

namespace ExpenseManager.UI.Pages;

public partial class EditTransactionPage : ContentPage
{
    public EditTransactionPage(EditTransactionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}