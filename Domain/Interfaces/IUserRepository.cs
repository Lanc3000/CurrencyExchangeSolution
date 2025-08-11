using Domain.Entities;

namespace Domain.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByNameAsync(string name);
        Task<bool> IsCurrencyFavoriteAsync(int userId, int currencyId);
    }
}
