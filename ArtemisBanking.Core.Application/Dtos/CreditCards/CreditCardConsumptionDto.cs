using System;
using ArtemisBanking.Core.Domain.Common.Enums;

namespace ArtemisBanking.Core.Application.Dtos
{
    public record CreditCardConsumptionDto(DateTime Fecha, decimal Monto, string ComercioNombreOAvance, ConsumptionState Estado);
}
