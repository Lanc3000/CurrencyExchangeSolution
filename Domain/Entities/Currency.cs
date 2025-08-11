namespace Domain.Entities
{
    public class Currency
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public decimal Rate { get; private set; }
        public DateTime LastUpdated { get; private set; }
        public ICollection<User> Users { get; private set; } = new List<User>();

        private Currency() { }

        public Currency(string name, decimal rate)
        {
            Name = name ?? throw new ArgumentNullException(nameof(name));
            Rate = rate > 0 ? rate : throw new ArgumentException("Rate must be positive");
            LastUpdated = DateTime.UtcNow;
        }

        public void UpdateRate(decimal newRate)
        {
            if (newRate <= 0)
                throw new ArgumentException("Rate must be positive");

            Rate = newRate;
            LastUpdated = DateTime.UtcNow;
        }
    }
}
