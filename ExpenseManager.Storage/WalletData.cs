﻿﻿﻿using System;
using SQLite;

namespace ExpenseManager.Storage.Models
{
    [Table("wallets")]
    public class WalletData
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }

        [Indexed, NotNull]
        public Guid Guid { get; set; }

        [NotNull]
        public string Name { get; set; } = string.Empty;
        [NotNull]
        public WalletType Type { get; set; }
        [NotNull]
        public DateTime CreatedAt { get; set; }
    }
}