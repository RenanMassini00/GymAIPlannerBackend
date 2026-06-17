using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using GymAI.Api.Common;
using GymAI.Api.DTOs;
using GymAI.Api.Entities;
using GymAI.Api.Repositories;
using GymAI.Api.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace GymAI.Api.Services;

public class AuthService : IAuthService
{
    private readonly IUsuarioRepository _repo;
    private readonly JwtSettings _jwt;
    private readonly ILogger<AuthService> _logger;
    private readonly IHostEnvironment _environment;

    public AuthService(IUsuarioRepository repo, IOptions<JwtSettings> jwt, ILogger<AuthService> logger, IHostEnvironment environment)
    {
        _repo = repo; _jwt = jwt.Value; _logger = logger; _environment = environment;
    }

    public async Task<Result<AuthResponse>> RegistrarAsync(RegisterRequest request)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(request.Nome) || string.IsNullOrWhiteSpace(request.Email) || string.IsNullOrWhiteSpace(request.Senha))
                return Result<AuthResponse>.Fail("Preencha nome, e-mail e senha.");
            var email = request.Email.Trim().ToLower();
            if (await _repo.EmailExisteAsync(email))
                return Result<AuthResponse>.Fail("E-mail já cadastrado.");

            var usuario = new Usuario { Nome = request.Nome.Trim(), Email = email, SenhaHash = BCrypt.Net.BCrypt.HashPassword(request.Senha) };
            await _repo.IncluirAsync(usuario);
            return Result<AuthResponse>.Ok(GerarToken(usuario), "Usuário registrado com sucesso.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao registrar usuário");
            return Result<AuthResponse>.Fail("Erro interno ao registrar usuário.", GetDevelopmentError(ex));
        }
    }

    public async Task<Result<AuthResponse>> LoginAsync(LoginRequest request)
    {
        try
        {
            var usuario = await _repo.ObterPorEmailAsync(request.Email.Trim().ToLower());
            if (usuario is null || !BCrypt.Net.BCrypt.Verify(request.Senha, usuario.SenhaHash))
                return Result<AuthResponse>.Fail("E-mail ou senha inválidos.");
            return Result<AuthResponse>.Ok(GerarToken(usuario), "Login realizado com sucesso.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Erro ao efetuar login");
            return Result<AuthResponse>.Fail("Erro interno ao efetuar login.", GetDevelopmentError(ex));
        }
    }

    private string[] GetDevelopmentError(Exception ex)
    {
        return _environment.IsDevelopment()
            ? new[] { ex.GetBaseException().Message }
            : Array.Empty<string>();
    }

    private AuthResponse GerarToken(Usuario usuario)
    {
        var expiraEm = DateTime.UtcNow.AddMinutes(_jwt.ExpirationInMinutes);
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, usuario.Id.ToString()),
            new(ClaimTypes.Name, usuario.Nome),
            new(ClaimTypes.Email, usuario.Email)
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(_jwt.Issuer, _jwt.Audience, claims, expires: expiraEm, signingCredentials: credentials);
        return new AuthResponse(usuario.Id, usuario.Nome, usuario.Email, new JwtSecurityTokenHandler().WriteToken(token), expiraEm);
    }
}
