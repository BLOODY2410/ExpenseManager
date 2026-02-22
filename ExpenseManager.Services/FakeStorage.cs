using System;
using System.Collections.Generic;
using ExpenseManager.Storage;

namespace ExpenseManager.Services
{
    internal static class FakeStorage
    {
        private static readonly List<WalletData> _wallets;
        private static readonly List<TransactionData> _transactions;

        public static IReadOnlyList<WalletData> Wallets => _wallets;
        public static IReadOnlyList<TransactionData> Transactions => _transactions;

        static FakeStorage()
        {
            var monoBank = new WalletData("Карта Monobank", WalletType.DebitCard, "UAH");
            var cash = new WalletData("Готівка", WalletType.Cash, "UAH");
            var crypto = new WalletData("Крипто-гаманець", WalletType.Crypto, "USDT");

            _wallets = new List<WalletData> { monoBank, cash, crypto };
            _transactions = new List<TransactionData>();
            
            _transactions.Add(new TransactionData(monoBank.Id, 35000m, TransactionCategory.Salary, "Аванс за жовтень"));
            _transactions.Add(new TransactionData(monoBank.Id, -1250.50m, TransactionCategory.Groceries, "Сільпо"));
            _transactions.Add(new TransactionData(monoBank.Id, -800m, TransactionCategory.Utilities, "Оплата інтернету"));
            _transactions.Add(new TransactionData(monoBank.Id, -450m, TransactionCategory.Transport, "Таксі Uklon"));
            _transactions.Add(new TransactionData(monoBank.Id, -2300m, TransactionCategory.Entertainment, "Кіно та попкорн"));
            _transactions.Add(new TransactionData(monoBank.Id, 1500m, TransactionCategory.Transfer, "Повернення боргу від Олега"));
            _transactions.Add(new TransactionData(monoBank.Id, -350.25m, TransactionCategory.Health, "Аптека"));
            _transactions.Add(new TransactionData(monoBank.Id, -5000m, TransactionCategory.Education, "Курси англійської"));
            _transactions.Add(new TransactionData(monoBank.Id, -150m, TransactionCategory.Other, "Кава"));
            _transactions.Add(new TransactionData(monoBank.Id, -3200m, TransactionCategory.Groceries, "АТБ - велика закупівля"));
            
            _transactions.Add(new TransactionData(cash.Id, 5000m, TransactionCategory.Salary, "Зняв з банкомату"));
            _transactions.Add(new TransactionData(cash.Id, -120m, TransactionCategory.Transport, "Маршрутка на тиждень"));
            
        }
    }
}