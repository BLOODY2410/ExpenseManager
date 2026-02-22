using System;

namespace ExpenseManager.Storage
{
    public class TransactionData
    {
        public Guid Id { get; init; }
        public Guid WalletId { get; set; } 
        public DateTime OccurredAt { get; set; }
        public decimal Amount { get; set; }
        public TransactionCategory Category { get; set; }
        public string Note { get; set; }
        
        public TransactionData()
        {
            Id = Guid.NewGuid();
            OccurredAt = DateTime.Now;
            Note = string.Empty;
        }

        public TransactionData(Guid walletId, decimal amount, TransactionCategory category, string note) : this()
        {
            WalletId = walletId;
            Amount = amount;
            Category = category;
            Note = note;
        }
    }
}