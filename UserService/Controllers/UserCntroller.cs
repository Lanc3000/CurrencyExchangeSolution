using Application.DTOs.Requests;
using Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace UserService.Controllers
{
    [ApiController]
    [Route("api/users")]
    public class UserController : ControllerBase
    {
        private readonly IAuthService _authService;

        public UserController(IAuthService authService)
            => _authService = authService;

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterUserRequest request)
            => Ok(await _authService.RegisterAsync(request));

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginUserRequest request)
            => Ok(await _authService.LoginAsync(request));
    }
}
