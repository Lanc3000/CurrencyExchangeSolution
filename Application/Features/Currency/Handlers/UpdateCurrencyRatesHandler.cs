using Application.Features.Currency.Commands;
using Domain.Interfaces;
using MediatR;

namespace Application.Features.Currency.Handlers
{
    public class UpdateCurrencyRatesHandler : IRequestHandler<UpdateCurrencyRatesCommand, Unit>
    {
        private readonly ICurrencyRepository _currencyRepository;

        public UpdateCurrencyRatesHandler(ICurrencyRepository currencyRepository)
        {
            _currencyRepository = currencyRepository;
        }

        public async Task<Unit> Handle(UpdateCurrencyRatesCommand request, CancellationToken cancellationToken)
        {
            await _currencyRepository.UpdateRatesAsync(request.NewRates);
            return Unit.Value;
        }
    }
}
