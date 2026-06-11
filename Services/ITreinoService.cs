using GymAI.Api.Common;
using GymAI.Api.DTOs;
namespace GymAI.Api.Services;
public interface ITreinoService
{
    Task<Result<TreinoResponse>> GerarComIaAsync(int usuarioId, GerarTreinoIaRequest request);
    Task<Result<List<TreinoResponse>>> ListarAsync(int usuarioId);
    Task<Result<TreinoResponse>> ObterAsync(int usuarioId, int treinoId);
    Task<Result<bool>> ExcluirAsync(int usuarioId, int treinoId);
}
