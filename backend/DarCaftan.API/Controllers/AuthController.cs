
using DarCaftan.API.DTOs.Auth;
using DarCaftan.API.Services.Auth;
using Microsoft.AspNetCore.Mvc;

namespace DarCaftan.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _authService;

    public AuthController(AuthService authService)
    {
        _authService = authService;
    }

    [HttpPost("login")]
    public async Task<ActionResult<AdminLoginResponseDto>> Login(
        [FromBody] AdminLoginDto dto,
        CancellationToken cancellationToken)
    {
        var result = await _authService.LoginAsync(
            dto,
            cancellationToken
        );

        if (result is null)
        {
            return Unauthorized(new
            {
                message = "Adresse e-mail ou mot de passe incorrect."
            });
        }

        return Ok(result);
    }
}
