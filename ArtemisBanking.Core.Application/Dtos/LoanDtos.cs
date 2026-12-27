using System;
using System.Collections.Generic;

namespace ArtemisBanking.Core.Application.Dtos
{
    public record LoanResponseDto(string Id, string Number, decimal Capital, double AnnualInterest, int TermMonths, string Status, string ClientId, string AdminId, IEnumerable<LoanInstallmentDto> Installments);
    public record LoanInstallmentDto(int Number, DateTime ScheduledDate, decimal AmountDue, bool Paid, bool Late, DateTime? PaidDate, decimal PaidAccumulated);
}
