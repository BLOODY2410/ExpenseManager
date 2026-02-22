using System;
using System.Collections.Generic;
using System.Linq;
using ExpenseManager.Models;
using ExpenseManager.Services;
using ExpenseManager.Storage;

namespace ExpenseManager.ConsoleApp
{
    class Program
    {
        static readonly IStorageService _storageService = new StorageService();

        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            RunMainMenu();
        }

        static void RunMainMenu()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("=== МЕНЕДЖЕР ВИТРАТ ===");
                
                var walletsData = _storageService.GetWallets();
                var walletViewModels = new List<WalletViewModel>();
                
                for (int i = 0; i < walletsData.Count; i++)
                {
                    var vm = new WalletViewModel(walletsData[i]);
                    var transactions = _storageService.GetTransactionsByWalletId(vm.Data.Id);
                    foreach (var t in transactions)
                    {
                        vm.Transactions.Add(new TransactionViewModel(t));
                    }
                    walletViewModels.Add(vm);

                    Console.WriteLine($"{i + 1}. {vm.ToShortString()}");
                }

                Console.WriteLine("\nКоманди:");
                Console.WriteLine("[1..N] - Вибрати гаманець");
                Console.WriteLine("[r] - Оновити список");
                Console.WriteLine("[q] - Вийти");
                Console.Write("Ваш вибір: ");

                var input = Console.ReadLine()?.Trim().ToLower();

                if (input == "q")
                {
                    Console.WriteLine("До побачення!");
                    return;
                }
                
                if (input == "r")
                {
                    continue;
                }

                if (int.TryParse(input, out int index) && index > 0 && index <= walletViewModels.Count)
                {
                    RunWalletMenu(walletViewModels[index - 1]);
                }
                else
                {
                    ShowError("Некоректний ввід. Спробуйте ще раз.");
                }
            }
        }

        static void RunWalletMenu(WalletViewModel wallet)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine(wallet.ToDetailsString());
                Console.WriteLine("\n--- Останні транзакції ---");

                if (wallet.TransactionsCount == 0)
                {
                    Console.WriteLine("Транзакцій поки немає.");
                }
                else
                {
                    // Сортуємо від найновіших
                    var sortedTransactions = wallet.Transactions
                        .OrderByDescending(t => t.Data.OccurredAt)
                        .ToList();

                    for (int i = 0; i < sortedTransactions.Count; i++)
                    {
                        Console.WriteLine($"{i + 1}. {sortedTransactions[i].ToShortString()}");
                    }

                    Console.WriteLine("\nКоманди:");
                    Console.WriteLine("[1..N] - Деталі транзакції");
                }
                
                Console.WriteLine("[b] - Повернутися до гаманців");
                Console.Write("Ваш вибір: ");

                var input = Console.ReadLine()?.Trim().ToLower();

                if (input == "b")
                {
                    return;
                }

                if (wallet.TransactionsCount > 0 && int.TryParse(input, out int index) && index > 0 && index <= wallet.TransactionsCount)
                {
                    var selectedTx = wallet.Transactions.OrderByDescending(t => t.Data.OccurredAt).ElementAt(index - 1);
                    RunTransactionDetails(selectedTx);
                }
                else
                {
                    ShowError("Некоректний ввід. Спробуйте ще раз.");
                }
            }
        }

        static void RunTransactionDetails(TransactionViewModel transaction)
        {
            Console.Clear();
            Console.WriteLine(transaction.ToDetailsString());
            Console.WriteLine("\nКоманди:");
            Console.WriteLine("[b] - Назад до списку транзакцій");
            
            while (true)
            {
                Console.Write("Ваш вибір: ");
                var input = Console.ReadLine()?.Trim().ToLower();
                
                if (input == "b") return;
                
                ShowError("Невідома команда. Натисніть 'b' для повернення.");
            }
        }

        static void ShowError(string message)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine(message);
            Console.ResetColor();
            System.Threading.Thread.Sleep(1500);
        }
    }
}