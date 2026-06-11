using GymAI.Api.Common;
using GymAI.Api.DTOs;
using GymAI.Api.Entities;
using GymAI.Api.Repositories;
namespace GymAI.Api.Services;
public class TreinoService : ITreinoService
{
    private readonly IAiWorkoutService _ai;
    private readonly ITreinoRepository _repo;
    private readonly ILogger<TreinoService> _logger;
    public TreinoService(IAiWorkoutService ai, ITreinoRepository repo, ILogger<TreinoService> logger) { _ai = ai; _repo = repo; _logger = logger; }
    public async Task<Result<TreinoResponse>> GerarComIaAsync(int usuarioId, GerarTreinoIaRequest request)
    {
        try
        {
            if (request.DiasPorSemana <= 0 || string.IsNullOrWhiteSpace(request.Objetivo)) return Result<TreinoResponse>.Fail("Informe objetivo e dias por semana.");
            var treino = await _ai.GerarTreinoAsync(usuarioId, request);
            await _repo.IncluirAsync(treino);
            return Result<TreinoResponse>.Ok(Map(treino), "Treino gerado com sucesso.");
        }
        catch(Exception ex) { _logger.LogError(ex, "Erro ao gerar treino"); return Result<TreinoResponse>.Fail("Erro interno ao gerar treino."); }
    }
    public async Task<Result<List<TreinoResponse>>> ListarAsync(int usuarioId)
    {
        var treinos = await _repo.ListarPorUsuarioAsync(usuarioId);
        return Result<List<TreinoResponse>>.Ok(treinos.Select(MapResumo).ToList());
    }
    public async Task<Result<TreinoResponse>> ObterAsync(int usuarioId, int treinoId)
    {
        var treino = await _repo.ObterPorIdAsync(usuarioId, treinoId);
        return treino is null ? Result<TreinoResponse>.Fail("Treino não encontrado.") : Result<TreinoResponse>.Ok(Map(treino));
    }
    public async Task<Result<bool>> ExcluirAsync(int usuarioId, int treinoId)
    {
        var treino = await _repo.ObterPorIdAsync(usuarioId, treinoId);
        if (treino is null) return Result<bool>.Fail("Treino não encontrado.");
        await _repo.DesativarAsync(treino);
        return Result<bool>.Ok(true, "Treino excluído com sucesso.");
    }
    private static TreinoResponse MapResumo(Treino x) => new() { Id = x.Id, Nome = x.Nome, Objetivo = x.Objetivo, Descricao = x.Descricao, CriadoEm = x.CriadoEm };
    private static TreinoResponse Map(Treino x) => new()
    {
        Id = x.Id, Nome = x.Nome, Objetivo = x.Objetivo, Descricao = x.Descricao, CriadoEm = x.CriadoEm,
        Dias = x.Dias.OrderBy(d => d.Id).Select(d => new TreinoDiaResponse
        {
            Id = d.Id, DiaSemana = d.DiaSemana, Nome = d.Nome, FocoMuscular = d.FocoMuscular, Observacao = d.Observacao,
            Exercicios = d.Exercicios.OrderBy(e => e.Ordem).Select(e => new TreinoExercicioResponse
            {
                Id = e.Id, NomeExercicio = e.NomeExercicio, Series = e.Series, Repeticoes = e.Repeticoes,
                CargaSugerida = e.CargaSugerida, TempoDescanso = e.TempoDescanso, Observacao = e.Observacao, Ordem = e.Ordem
            }).ToList()
        }).ToList()
    };
}
