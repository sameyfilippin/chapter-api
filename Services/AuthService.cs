using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Chapter.API.Data;
using Chapter.API.DTOs;
using Chapter.API.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;

namespace Chapter.API.Services;

public class AuthService
{
    private readonly ChapterContext _context;
    private readonly IConfiguration _configuration;
    private readonly IPasswordHasher<Usuario> _passwordHasher;

    public AuthService(
        ChapterContext context,
        IConfiguration configuration,
        IPasswordHasher<Usuario> passwordHasher)
    {
        _context = context;
        _configuration = configuration;
        _passwordHasher = passwordHasher;
    }

    public async Task<string?> AutenticarAsync(LoginDto dados)
    {
        var usuario = await _context.Usuarios
            .FirstOrDefaultAsync(u => u.Email == dados.Email.Trim());

        if (usuario is null)
            return null;

        PasswordVerificationResult resultado;

        try
        {
            resultado = _passwordHasher.VerifyHashedPassword(
                usuario, usuario.Senha, dados.Senha);
        }
        catch (FormatException)
        {
            return null;
        }

        if (resultado == PasswordVerificationResult.Failed)
            return null;

        var chave = new SymmetricSecurityKey(
            Convert.FromBase64String(
                _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException(
                    "Chave JWT nao configurada.")));

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub,
                usuario.Id.ToString()),
            new Claim(JwtRegisteredClaimNames.Email,
                usuario.Email),
            new Claim("permissao", "livros:excluir")
        };

        var token = new JwtSecurityToken(
            issuer: "Chapter.API",
            audience: "Chapter.Client",
            claims: claims,
            expires: DateTime.UtcNow.AddHours(1),
            signingCredentials: new SigningCredentials(
                chave, SecurityAlgorithms.HmacSha256));

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
