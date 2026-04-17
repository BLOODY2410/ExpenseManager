using ExpenseManager.Models;
using ExpenseManager.Services;
using ExpenseManager.Storage;

namespace ExpenseManager.UI.Pages;

/// <summary>
/// Сторінка деталей транзакції - відображає повну інформацію про транзакцію.
/// Отримує transactionId через Shell QueryProperty навігацію.
/// </summary>
[QueryProperty(nameof(TransactionIdString), "transactionId")]
public partial class TransactionDetailsPage : ContentPage
{
    private readonly IStorageService _storageService;

    // Рядковий ID — зберігається із QueryProperty, парситься в OnAppearing
    private string _transactionIdString = string.Empty;

    public TransactionDetailsPage(IStorageService storageService)
    {
        InitializeComponent();
        _storageService = storageService;
        BindingContext = this;
    }

    /// <summary>
    /// Приймає рядковий transactionId із навігаційного URL.
    /// </summary>
    public string TransactionIdString
    {
        get => _transactionIdString;
        set => _transactionIdString = Uri.UnescapeDataString(value ?? string.Empty);
    }

    /// <summary>
    /// Завантаження даних при переході на сторінку.
    /// OnNavigatedTo гарантовано викликається ПІСЛЯ встановлення QueryProperties.
    /// </summary>
    protected override void OnNavigatedTo(NavigatedToEventArgs args)
    {
        base.OnNavigatedTo(args);

        if (!string.IsNullOrWhiteSpace(_transactionIdString) &&
            Guid.TryParse(_transactionIdString, out var transactionId))
        {
            LoadTransactionDetails(transactionId);
        }
    }

    /// <summary>
    /// Завантажує деталі транзакції та відображає в UI.
    /// </summary>
    private void LoadTransactionDetails(Guid transactionId)
    {
        var transaction = _storageService.GetTransactionById(transactionId);
        if (transaction == null)
        {
            DisplayAlert("Помилка", "Транзакцію не знайдено", "OK");
            return;
        }

        var transactionVm = new TransactionViewModel(transaction);

        // Отримуємо назву гаманця
        var wallet = _storageService.GetWalletById(transaction.WalletId);

        // Оновлюємо UI
        UpdateTransactionInfo(transactionVm, wallet);
    }

    /// <summary>
    /// Оновлює елементи UI інформацією про транзакцію.
    /// </summary>
    private void UpdateTransactionInfo(TransactionViewModel transaction, WalletData? wallet)
    {
        AmountLabel.Text = transaction.FormattedAmount;
        AmountFrame.BackgroundColor = Colors.Transparent;

        // Колір залежно від типу операції (дохід / витрата)
        if (transaction.IsIncome)
        {
            AmountFrame.BorderColor     = Color.FromArgb("#4CAF50");
            AmountLabel.TextColor       = Color.FromArgb("#4CAF50");
            TypeLabel.Text              = "▼ Дохід";
            TypeLabel.TextColor         = Color.FromArgb("#4CAF50");
        }
        else
        {
            AmountFrame.BorderColor     = Color.FromArgb("#F44336");
            AmountLabel.TextColor       = Color.FromArgb("#F44336");
            TypeLabel.Text              = "▲ Витрата";
            TypeLabel.TextColor         = Color.FromArgb("#F44336");
        }

        DateLabel.Text     = transaction.Data.OccurredAt.ToString("dd.MM.yyyy HH:mm:ss");
        CategoryLabel.Text = transaction.Data.Category.ToString();
        NoteLabel.Text     = string.IsNullOrEmpty(transaction.Data.Note) ? "—" : transaction.Data.Note;
        IdLabel.Text       = transaction.Data.Id.ToString();
        WalletLabel.Text   = wallet?.Name ?? transaction.Data.WalletId.ToString();
    }

    /// <summary>
    /// Обробка натискання кнопки "Назад".
    /// </summary>
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}
