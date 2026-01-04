using Microsoft.AspNetCore.Mvc;
using MISA.Core.DTOs;
using MISA.Core.Interfaces.Service;

namespace MISA.WebAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IUserService _userService;

    public AuthController(IUserService userService)
    {
        _userService = userService;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        var result = await _userService.LoginAsync(loginDto);
        return Ok(result);
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] UserCreateDto createDto)
    {
        var result = await _userService.RegisterAsync(createDto);
        return CreatedAtAction(nameof(Register), new { id = result.Id }, result);
    }
}
