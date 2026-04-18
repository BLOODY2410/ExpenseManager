using Microsoft.Extensions.Logging;
using ExpenseManager.Services;
using ExpenseManager.Services.Repositories;
using ExpenseManager.Services.Interfaces; // Додай свої using для інтерфейсів, якщо вони в інших папках
using ExpenseManager.UI.Pages;
using ExpenseManager.UI.ViewModels;

namespace ExpenseManager.UI;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        try
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG 
            builder.Logging.AddDebug();
#endif

           // Реєстрація сервісів для роботи з даними
            builder.Services.AddSingleton<ExpenseManager.Services.IStorageService, ExpenseManager.Services.StorageService>();
            builder.Services.AddSingleton<ExpenseManager.Services.Repositories.IExpenseRepository, ExpenseManager.Services.Repositories.ExpenseRepository>();
            builder.Services.AddSingleton<ExpenseManager.Services.Interfaces.ITransactionService, ExpenseManager.Services.Implementations.TransactionService>();
            builder.Services.AddSingleton<ExpenseManager.Services.Interfaces.IWalletService, ExpenseManager.Services.Implementations.WalletService>();

            // Реєстрація ViewModels
            builder.Services.AddTransient<ExpenseManager.UI.ViewModels.WalletsViewModel>();
            builder.Services.AddTransient<ExpenseManager.UI.ViewModels.WalletDetailsViewModel>();
            builder.Services.AddTransient<ExpenseManager.UI.ViewModels.TransactionDetailsViewModel>();

            // Реєстрація Сторінок
            builder.Services.AddTransient<ExpenseManager.UI.Pages.WalletsPage>();
            builder.Services.AddTransient<ExpenseManager.UI.Pages.WalletDetailsPage>();
            builder.Services.AddTransient<ExpenseManager.UI.Pages.TransactionDetailsPage>();

            return builder.Build();
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"\n\n === ПОМИЛКА MAUI BUILD === \n{ex.ToString()}\n ======================= \n\n");
            throw;
        }
    }
}
