namespace Application.DTOs.Responses
{
    public record CurrencyResponse(int Id, string Name, decimal Rate, DateTime LastUpdated);
}
