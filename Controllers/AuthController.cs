using Chapter.API.DTOs;
using Chapter.API.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Chapter.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly AuthService _service;

    public AuthController(AuthService service)
    {
        _service = service;
    }

    [AllowAnonymous]
    [HttpPost("login")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login(LoginDto dados)
    {
        var token = await _service.AutenticarAsync(dados);

        if (token is null)
            return Unauthorized(new
            {
                mensagem = "Email ou senha invalidos."
            });

        return Ok(new
        {
            token,
            tipo = "Bearer",
            validadeSegundos = 3600
        });
    }
}
