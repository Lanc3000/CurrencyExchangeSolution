namespace Application.Interfaces
{
    public interface ICurrencyRateProvider
    {
        Task<Dictionary<string, decimal>> GetCurrentRatesAsync();
    }
}
