using Domain.Enums;

namespace Domain.Entities
{
    public class User
    {
        public int Id { get; private set; }
        public string Name { get; private set; } = null!;
        public UserRole Role { get; private set; }
        public string PasswordHash { get; private set; } = null!;
        public ICollection<Currency> FavoriteCurrencies { get; private set; } = new List<Currency>();

        public User(string name, string passwordHash, UserRole role = UserRole.User)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            PasswordHash = passwordHash ?? throw new ArgumentNullException(nameof(passwordHash));
            Role = role;
        }

        public void AddFavoriteCurrency(Currency currency)
        {
            if (currency == null)
                throw new ArgumentNullException(nameof(currency));

            if (FavoriteCurrencies.Any(c => c.Id == currency.Id))
                throw new InvalidOperationException("Currency already in favorites");

            FavoriteCurrencies.Add(currency);
        }

        public void RemoveFavoriteCurrency(int currencyId)
        {
            var currency = FavoriteCurrencies.FirstOrDefault(c => c.Id == currencyId);
            if (currency == null)
                throw new InvalidOperationException("Currency not found in favorites");

            FavoriteCurrencies.Remove(currency);
        }
    }
}
