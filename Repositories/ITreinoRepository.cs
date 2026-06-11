using GymAI.Api.Entities;
namespace GymAI.Api.Repositories;
public interface ITreinoRepository
{
    Task<Treino> IncluirAsync(Treino treino);
    Task<List<Treino>> ListarPorUsuarioAsync(int usuarioId);
    Task<Treino?> ObterPorIdAsync(int usuarioId, int treinoId);
    Task DesativarAsync(Treino treino);
}
