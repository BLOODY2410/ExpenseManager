using Microsoft.UI.Xaml;

namespace ExpenseManager.UI.WinUI;

public partial class App : MauiWinUIApplication
{
    public App()
    {
        this.InitializeComponent();
    }

    protected override MauiApp CreateMauiApp() => ExpenseManager.UI.MauiProgram.CreateMauiApp();
}