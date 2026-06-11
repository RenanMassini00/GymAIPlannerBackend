using GymAI.Api.Common;
using GymAI.Api.DTOs;
namespace GymAI.Api.Services;
public interface IAuthService
{
    Task<Result<AuthResponse>> RegistrarAsync(RegisterRequest request);
    Task<Result<AuthResponse>> LoginAsync(LoginRequest request);
}
