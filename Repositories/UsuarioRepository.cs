using GymAI.Api.Data;
using GymAI.Api.Entities;
using Microsoft.EntityFrameworkCore;
namespace GymAI.Api.Repositories;
public class UsuarioRepository : IUsuarioRepository
{
    private readonly AppDbContext _context;
    public UsuarioRepository(AppDbContext context) => _context = context;
    public Task<Usuario?> ObterPorEmailAsync(string email) => _context.Usuarios.FirstOrDefaultAsync(x => x.Email == email && x.Ativo);
    public Task<Usuario?> ObterPorIdAsync(int id) => _context.Usuarios.FirstOrDefaultAsync(x => x.Id == id && x.Ativo);
    public async Task IncluirAsync(Usuario usuario) { _context.Usuarios.Add(usuario); await _context.SaveChangesAsync(); }
    public Task<bool> EmailExisteAsync(string email) => _context.Usuarios.AnyAsync(x => x.Email == email);
}
