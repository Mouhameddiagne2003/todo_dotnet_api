using Microsoft.AspNetCore.Mvc;
using todo.DTOs;
using todo.Services;

namespace todo.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly UserService _userService;

    public AuthController(UserService userService)
    {
        _userService = userService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var existing = await _userService.GetByUsernameAsync(dto.Username);
        if (existing is not null)
            return Conflict(new { message = "Ce nom d'utilisateur est déjà pris." });

        var user = await _userService.RegisterAsync(dto.Username, dto.Password, dto.Role);
        return Ok(new { id = user.Id, username = user.Username, role = user.Role });
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login(LoginDto dto)
    {
        var user = await _userService.GetByUsernameAsync(dto.Username);
        if (user is null || !_userService.VerifyPassword(user, dto.Password))
            return Unauthorized(new { message = "Identifiants incorrects." });

        var token = _userService.GenerateJwt(user);
        return Ok(new AuthResponseDto(token, user.Username, user.Role));
    }
}