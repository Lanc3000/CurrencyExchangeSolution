using MediatR;

namespace Application.Features.Currency.Commands
{
    public record UpdateCurrencyRatesCommand(Dictionary<string, decimal> NewRates) : IRequest<Unit>;
}
