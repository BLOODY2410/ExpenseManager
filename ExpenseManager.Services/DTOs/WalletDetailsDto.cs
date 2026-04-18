using System;
using System.Collections.Generic;

namespace ExpenseManager.Services.DTOs
{
    public record WalletDetailsDto(
        Guid Id,
        string Name,
        string FormattedType,
        string FormattedBalance,
        string FormattedCreationDate,
        int TransactionsCount,
        IEnumerable<TransactionListDto> Transactions
    );
}