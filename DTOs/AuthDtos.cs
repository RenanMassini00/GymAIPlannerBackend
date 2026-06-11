namespace GymAI.Api.DTOs;

public record RegisterRequest(string Nome, string Email, string Senha);
public record LoginRequest(string Email, string Senha);
public record AuthResponse(int UsuarioId, string Nome, string Email, string Token, DateTime ExpiraEm);
