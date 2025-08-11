using Domain.Enums;

namespace Application.DTOs.Responses
{
    public record UserResponse(int Id, string Name, UserRole Role, DateTime CreatedAt);
}
