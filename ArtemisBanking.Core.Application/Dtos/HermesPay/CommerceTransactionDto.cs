using System;

namespace ArtemisBanking.Core.Application.Dtos
{
    public record CommerceTransactionDto(DateTime Fecha, decimal Monto, string Tipo, string Beneficiario, string Origen, string Estado);
}
