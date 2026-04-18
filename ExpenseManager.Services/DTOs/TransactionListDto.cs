using System;

namespace ExpenseManager.Services.DTOs
{
    public record TransactionListDto(
        Guid Id,
        string Category,
        string FormattedDate,
        string FormattedAmount,
        bool IsIncome);
}