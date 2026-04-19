﻿using System;
using SQLite;

namespace ExpenseManager.Storage.Models
{
    [Table("transactions")]
    public class TransactionData
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed, NotNull]
        public Guid Guid { get; set; }

        [Indexed, NotNull]
        public int WalletId { get; set; } // Foreign Key to WalletData.Id

        [NotNull]
        public DateTime OccurredAt { get; set; }
        [NotNull]
        public decimal Amount { get; set; }
        [NotNull]
        public TransactionCategory Category { get; set; }
        public string? Note { get; set; }
    }
}