using GymAI.Api.Common;
using GymAI.Api.DTOs;
namespace GymAI.Api.Services;
public interface IPerfilAlunoService
{
    Task<Result<PerfilAlunoResponse>> ObterAsync(int usuarioId);
    Task<Result<PerfilAlunoResponse>> SalvarAsync(int usuarioId, PerfilAlunoRequest request);
}
