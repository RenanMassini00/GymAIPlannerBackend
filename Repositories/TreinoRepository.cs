using GymAI.Api.Data;
using GymAI.Api.Entities;
using Microsoft.EntityFrameworkCore;
namespace GymAI.Api.Repositories;
public class TreinoRepository : ITreinoRepository
{
    private readonly AppDbContext _context;
    public TreinoRepository(AppDbContext context) => _context = context;
    public async Task<Treino> IncluirAsync(Treino treino) { _context.Treinos.Add(treino); await _context.SaveChangesAsync(); return treino; }
    public Task<List<Treino>> ListarPorUsuarioAsync(int usuarioId) => _context.Treinos.AsNoTracking().Where(x => x.UsuarioId == usuarioId && x.Ativo).OrderByDescending(x => x.CriadoEm).ToListAsync();
    public Task<Treino?> ObterPorIdAsync(int usuarioId, int treinoId) => _context.Treinos.Include(x => x.Dias).ThenInclude(x => x.Exercicios).FirstOrDefaultAsync(x => x.UsuarioId == usuarioId && x.Id == treinoId && x.Ativo);
    public async Task DesativarAsync(Treino treino) { treino.Ativo = false; treino.AlteradoEm = DateTime.UtcNow; await _context.SaveChangesAsync(); }
}
