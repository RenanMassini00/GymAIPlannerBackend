using GymAI.Api.DTOs;
using GymAI.Api.Services;
using Microsoft.AspNetCore.Mvc;
namespace GymAI.Api.Controllers;
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthService _service;
    public AuthController(IAuthService service) => _service = service;
    [HttpPost("register")]
    public async Task<IActionResult> Register(RegisterRequest request)
    {
        var result = await _service.RegistrarAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        var result = await _service.LoginAsync(request);
        return result.Success ? Ok(result) : BadRequest(result);
    }
}
