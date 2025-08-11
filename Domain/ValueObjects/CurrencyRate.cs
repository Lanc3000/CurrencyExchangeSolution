namespace Domain.ValueObjects
{
    public record CurrencyRate(string CurrencyCode, decimal Rate)
    {
        public bool IsValid() => !string.IsNullOrEmpty(CurrencyCode) && Rate > 0;
    }
}
