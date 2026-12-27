namespace ArtemisBanking.Core.Application.Dtos
{
    public abstract class BasicDto
    {
        // Optional: base URL of the web app to compose activation links when applicable
        public string? BaseUrl { get; set; }
    }
}
