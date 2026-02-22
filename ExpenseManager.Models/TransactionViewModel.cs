using System;
using ExpenseManager.Storage;

namespace ExpenseManager.Models
{
    public class TransactionViewModel
    {
        public TransactionData Data { get; }

        public TransactionViewModel(TransactionData data)
        {
            Data = data ?? throw new ArgumentNullException(nameof(data));
        }

        // Обчислюване поле
        public bool IsIncome => Data.Amount > 0;
        
        public string FormattedAmount => $"{(IsIncome ? "+" : "")}{Data.Amount:0.00}";

        public string ToShortString()
        {
            return $"[{Data.OccurredAt:dd.MM.yyyy HH:mm}] {Data.Category,-15} | {FormattedAmount,10} | {Data.Note}";
        }

        public string ToDetailsString()
        {
            return $"--- Деталі транзакції ---\n" +
                   $"ID:         {Data.Id}\n" +
                   $"Дата:       {Data.OccurredAt:dd.MM.yyyy HH:mm:ss}\n" +
                   $"Сума:       {FormattedAmount}\n" +
                   $"Тип:        {(IsIncome ? "Дохід" : "Витрата")}\n" +
                   $"Категорія:  {Data.Category}\n" +
                   $"Коментар:   {Data.Note}\n" +
                   $"Гаманець:   {Data.WalletId}";
        }
    }
}