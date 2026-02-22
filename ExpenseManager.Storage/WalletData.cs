using System;

namespace ExpenseManager.Storage
{
    public class WalletData
    {
        public Guid Id { get; init; }
        public string Name { get; set; }
        public WalletType Type { get; set; }
        public string CurrencyCode { get; set; }
        public DateTime CreatedAt { get; set; }
        
        public WalletData()
        {
            Id = Guid.NewGuid();
            CreatedAt = DateTime.Now;
            Name = string.Empty;
            CurrencyCode = "UAH";
        }

        public WalletData(string name, WalletType type, string currencyCode) : this()
        {
            Name = name;
            Type = type;
            CurrencyCode = currencyCode;
        }
    }
}