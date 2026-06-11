using GymAI.Api.Entities;
namespace GymAI.Api.Repositories;
public interface IUsuarioRepository
{
    Task<Usuario?> ObterPorEmailAsync(string email);
    Task<Usuario?> ObterPorIdAsync(int id);
    Task IncluirAsync(Usuario usuario);
    Task<bool> EmailExisteAsync(string email);
}
