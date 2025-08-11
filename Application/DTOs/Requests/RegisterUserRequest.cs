using Domain.Enums;

namespace Application.DTOs.Requests
{
    public record RegisterUserRequest(string Name, string Password, UserRole Role = UserRole.User);
}
