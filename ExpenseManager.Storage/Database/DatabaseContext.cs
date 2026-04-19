using SQLite;
using ExpenseManager.Storage.Models;

namespace ExpenseManager.Storage.Database
{
    public class DatabaseContext
    {
        private const string DbName = "ExpenseManager.db3";
        private static readonly string DbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), DbName);

        private SQLiteAsyncConnection? _connection;
        private SQLiteAsyncConnection Connection => _connection ??= new SQLiteAsyncConnection(DbPath,
            SQLiteOpenFlags.Create | SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.SharedCache);

        private bool _isInitialized = false;

        private async Task EnsureInitializedAsync()
        {
            if (_isInitialized) return;

            await Connection.CreateTableAsync<WalletData>();
            await Connection.CreateTableAsync<TransactionData>();

            if (await Connection.Table<WalletData>().CountAsync() == 0)
            {
                await SeedData();
            }
            
            _isInitialized = true;
        }

        public async Task<List<T>> GetAllAsync<T>() where T : new() 
        {
            await EnsureInitializedAsync();
            return await Connection.Table<T>().ToListAsync();
        }

        public async Task<T?> GetByGuidAsync<T>(Guid guid) where T : class, new()
        {
            await EnsureInitializedAsync();
            var allItems = await GetAllAsync<T>();
            return allItems.FirstOrDefault(i => (Guid)i.GetType().GetProperty("Guid")!.GetValue(i)! == guid);
        }
        
        public async Task<T?> GetByIdAsync<T>(int id) where T : class, new()
        {
            await EnsureInitializedAsync();
            var allItems = await GetAllAsync<T>();
            return allItems.FirstOrDefault(i => (int)i.GetType().GetProperty("Id")!.GetValue(i)! == id);
        }
        
        public async Task<List<TransactionData>> GetTransactionsByWalletIdAsync(int walletId)
        {
            await EnsureInitializedAsync();
            return await Connection.Table<TransactionData>().Where(t => t.WalletId == walletId).ToListAsync();
        }
        
        public async Task InsertAsync<T>(T item) where T : new()
        {
            await EnsureInitializedAsync();
            await Connection.InsertAsync(item);
        }

        public async Task<int> UpdateAsync<T>(T item) where T : new()
        {
            await EnsureInitializedAsync();
            return await Connection.UpdateAsync(item);
        }

        public async Task<int> DeleteAsync<T>(T item) where T : new()
        {
            await EnsureInitializedAsync();
            return await Connection.DeleteAsync(item);
        }

        private async Task SeedData()
        {
            var monoWallet = new WalletData { Guid = Guid.NewGuid(), Name = "Monobank", Type = WalletType.DebitCard, CreatedAt = DateTime.UtcNow };
            var cashWallet = new WalletData { Guid = Guid.NewGuid(), Name = "Готівка", Type = WalletType.Cash, CreatedAt = DateTime.UtcNow };
            
            await Connection.InsertAsync(monoWallet);
            await Connection.InsertAsync(cashWallet);

            var transactions = new List<TransactionData>
            {
                new() { WalletId = monoWallet.Id, Guid = Guid.NewGuid(), Amount = -150.00m, Category = TransactionCategory.Groceries, OccurredAt = DateTime.UtcNow.AddDays(-1), Note = "Сільпо" },
                new() { WalletId = monoWallet.Id, Guid = Guid.NewGuid(), Amount = 5000.00m, Category = TransactionCategory.Salary, OccurredAt = DateTime.UtcNow.AddDays(-2), Note = "Зарплата" },
                new() { WalletId = cashWallet.Id, Guid = Guid.NewGuid(), Amount = -50.00m, Category = TransactionCategory.Transport, OccurredAt = DateTime.UtcNow.AddHours(-5), Note = "Проїзд" },
            };
            await Connection.InsertAllAsync(transactions);
        }
    }
}