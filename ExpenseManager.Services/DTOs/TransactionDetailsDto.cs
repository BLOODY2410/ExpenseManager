using System;

namespace ExpenseManager.Services.DTOs
{
    public record TransactionDetailsDto(
        Guid Id,
        string FormattedAmount,
        string FormattedType,
        string FormattedDate,
        string Category,
        string Note,
        string WalletName,
        bool IsIncome
    );
}