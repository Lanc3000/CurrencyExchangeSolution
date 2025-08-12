using Application.DTOs.Requests;
using Application.DTOs.Responses;
using Application.Interfaces;
using Domain.Entities;
using Domain.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepository;
        private readonly ITokenService _tokenService;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AuthService(
            IUserRepository userRepository,
            ITokenService tokenService,
            IPasswordHasher<User> passwordHasher)
        {
            _userRepository = userRepository;
            _tokenService = tokenService;
            _passwordHasher = passwordHasher;
        }

        public async Task<LoginResponse> LoginAsync(LoginUserRequest request)
        {
            var user = await _userRepository.GetByNameAsync(request.Name);
            if (user == null || _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password) == PasswordVerificationResult.Failed)
                throw new UnauthorizedAccessException("Invalid credentials");

            var token = _tokenService.GenerateToken(user);
            return new LoginResponse(token, DateTime.UtcNow.AddHours(1));
        }
        public async Task<UserResponse> RegisterAsync(RegisterUserRequest request)
        {
            var existingUser = await _userRepository.GetByNameAsync(request.Name);
            if (existingUser != null)
                throw new ArgumentException("User already exists");

            var tempUser = new User(request.Name, "temporary-password");
            var hashedPassword = _passwordHasher.HashPassword(tempUser, request.Password);

            var user = new User(request.Name, hashedPassword, request.Role);

            await _userRepository.AddAsync(user);
            return new UserResponse(user.Id, user.Name, user.Role, DateTime.UtcNow);
        }
    }
}
