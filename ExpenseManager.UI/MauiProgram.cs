using Microsoft.Extensions.Logging;
using ExpenseManager.Storage.Database;
using ExpenseManager.Storage.Repositories;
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
            
            // Реєстрація сховища та репозиторію
            builder.Services.AddSingleton<DatabaseContext>();
            builder.Services.AddSingleton<IExpenseRepository, ExpenseRepository>();
            builder.Services.AddSingleton<ExpenseManager.Services.Interfaces.ITransactionService, ExpenseManager.Services.Implementations.TransactionService>();
            builder.Services.AddSingleton<ExpenseManager.Services.Interfaces.IWalletService, ExpenseManager.Services.Implementations.WalletService>();

            // Реєстрація ViewModels
            builder.Services.AddTransient<ExpenseManager.UI.ViewModels.WalletsViewModel>();
            builder.Services.AddTransient<ExpenseManager.UI.ViewModels.WalletDetailsViewModel>();
            builder.Services.AddTransient<ExpenseManager.UI.ViewModels.TransactionDetailsViewModel>();
            builder.Services.AddTransient<ExpenseManager.UI.ViewModels.AddWalletViewModel>();
            builder.Services.AddTransient<AddTransactionViewModel>();
            builder.Services.AddTransient<EditWalletViewModel>();
            builder.Services.AddTransient<EditTransactionViewModel>();

            // Реєстрація Сторінок
            builder.Services.AddTransient<ExpenseManager.UI.Pages.WalletsPage>();
            builder.Services.AddTransient<ExpenseManager.UI.Pages.WalletDetailsPage>();
            builder.Services.AddTransient<ExpenseManager.UI.Pages.TransactionDetailsPage>();
            builder.Services.AddTransient<ExpenseManager.UI.Pages.AddWalletPage>();
            builder.Services.AddTransient<AddTransactionPage>();
            builder.Services.AddTransient<EditWalletPage>();
            builder.Services.AddTransient<EditTransactionPage>();


            var app = builder.Build();

            return app;
        }
        catch (System.Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"\n\n === ПОМИЛКА MAUI BUILD === \n{ex.ToString()}\n ======================= \n\n");
            throw;
        }
    }
}
