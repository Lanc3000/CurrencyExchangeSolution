namespace Application.DTOs.Responses
{
    public record LoginResponse(string Token, DateTime ExpiresAt);
}
