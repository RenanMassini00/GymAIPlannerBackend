using GymAI.Api.Entities;
namespace GymAI.Api.Repositories;
public interface IPerfilAlunoRepository
{
    Task<PerfilAluno?> ObterPorUsuarioAsync(int usuarioId);
    Task SalvarAsync(PerfilAluno perfil);
}
