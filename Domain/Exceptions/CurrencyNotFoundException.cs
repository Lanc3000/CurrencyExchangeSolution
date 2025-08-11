namespace Domain.Exceptions
{
    public class CurrencyNotFoundException : DomainException
    {
        public CurrencyNotFoundException(int currencyId) : base($"Currency with ID {currencyId} not found") { }
    }
}
