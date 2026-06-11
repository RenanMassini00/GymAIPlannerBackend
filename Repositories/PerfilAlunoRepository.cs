using GymAI.Api.Data;
using GymAI.Api.Entities;
using Microsoft.EntityFrameworkCore;
namespace GymAI.Api.Repositories;
public class PerfilAlunoRepository : IPerfilAlunoRepository
{
    private readonly AppDbContext _context;
    public PerfilAlunoRepository(AppDbContext context) => _context = context;
    public Task<PerfilAluno?> ObterPorUsuarioAsync(int usuarioId) => _context.PerfisAlunos.FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.Ativo);
    public async Task SalvarAsync(PerfilAluno perfil)
    {
        if (perfil.Id == 0) _context.PerfisAlunos.Add(perfil);
        else { perfil.AlteradoEm = DateTime.UtcNow; _context.PerfisAlunos.Update(perfil); }
        await _context.SaveChangesAsync();
    }
}
