using System;
using System.Collections.Generic;
using System.Linq;
using ExpenseManager.Storage;

namespace ExpenseManager.Models
{
    public class WalletViewModel
    {
        public WalletData Data { get; }
        
        public List<TransactionViewModel> Transactions { get; }

        public WalletViewModel(WalletData data)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
            Transactions = new List<TransactionViewModel>();
        }

        // Обчислювані поля
        public decimal Balance => Transactions.Sum(t => t.Data.Amount);
        public int TransactionsCount => Transactions.Count;
        public string FormattedBalance => $"{Balance:0.00} {Data.CurrencyCode}";

        /// <summary>
        /// Локалізована назва типу гаманця для відображення в UI.
        /// </summary>
        public string FormattedType => Data.Type switch
        {
            Storage.WalletType.Cash       => "Готівка",
            Storage.WalletType.DebitCard  => "Дебетова картка",
            Storage.WalletType.Savings    => "Накопичувальний",
            Storage.WalletType.Crypto     => "Крипто",
            Storage.WalletType.Business   => "Бізнес",
            _                             => Data.Type.ToString()
        };

        public string ToShortString()
        {
            return $"{Data.Name,-20} | Тип: {Data.Type,-10} | {Balance,10:0.00} {Data.CurrencyCode}";
        }

        public string ToDetailsString()
        {
            return $"--- Деталі гаманця ---\n" +
                   $"ID:          {Data.Id}\n" +
                   $"Назва:       {Data.Name}\n" +
                   $"Тип:         {Data.Type}\n" +
                   $"Створено:    {Data.CreatedAt:dd.MM.yyyy}\n" +
                   $"Транзакцій:  {TransactionsCount}\n" +
                   $"Баланс:      {Balance:0.00} {Data.CurrencyCode}";
        }
    }
}