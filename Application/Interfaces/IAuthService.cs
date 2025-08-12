using Application.DTOs.Requests;
using Application.DTOs.Responses;

namespace Application.Interfaces
{
    public interface IAuthService
    {
        Task<LoginResponse> LoginAsync(LoginUserRequest request);
        Task<UserResponse> RegisterAsync(RegisterUserRequest request);
    }
}
