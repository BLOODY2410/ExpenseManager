using System;

namespace ExpenseManager.Services.DTOs
{
    public record WalletListDto(Guid Id, string Name, string Type, string FormattedBalance);
}