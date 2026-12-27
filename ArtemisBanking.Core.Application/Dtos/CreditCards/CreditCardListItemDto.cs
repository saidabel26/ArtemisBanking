namespace ArtemisBanking.Core.Application.Dtos
{
    public class CreditCardListItemDto
    {
        public string Numero { get; set; } = string.Empty;
        public string Cliente { get; set; } = string.Empty;
        public decimal Limite { get; set; }
        public string FechaExpiracion { get; set; } = string.Empty;
        public decimal MontoAdeudado { get; set; }
        public string Estado { get; set; } = string.Empty;
    }
}
