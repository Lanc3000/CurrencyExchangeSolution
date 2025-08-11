using Application.DTOs.Responses;
using MediatR;

namespace Application.Features.User.Queries
{
    public record GetUserFavoriteCurrenciesQuery(int UserId) : IRequest<IEnumerable<CurrencyResponse>>;
}
