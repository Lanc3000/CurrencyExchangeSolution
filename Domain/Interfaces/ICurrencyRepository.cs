using Domain.Entities;

namespace Domain.Interfaces
{
    public interface ICurrencyRepository : IRepository<Currency>
    {
        Task<Currency?> GetByNameAsync(string name);
        Task UpdateRatesAsync(Dictionary<string, decimal> currencyRates);
    }
}
