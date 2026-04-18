using ExpenseManager.UI.ViewModels;

namespace ExpenseManager.UI.Pages;

public partial class WalletsPage : ContentPage
{
    public WalletsPage(WalletsViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        if (BindingContext is WalletsViewModel vm)
        {
            vm.LoadWalletsCommand.Execute(null);
        }
    }
}
