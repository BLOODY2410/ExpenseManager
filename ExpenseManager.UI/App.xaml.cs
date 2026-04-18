namespace ExpenseManager.UI;

public partial class App : Application
{
    public App()
    {
        try
        {
            // Глобальний відловлювач усіх можливих "тихих" помилок
            AppDomain.CurrentDomain.UnhandledException += (sender, e) =>
            {
                System.Diagnostics.Debug.WriteLine($"\n\n === ГЛОБАЛЬНА ПОМИЛКА === \n{e.ExceptionObject}\n ======================= \n\n");
            };

            InitializeComponent();
            MainPage = new AppShell();
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"\n\n === КРИТИЧНА ПОМИЛКА === \n{ex.ToString()}\n ======================= \n\n");
            throw;
        }
    }
}