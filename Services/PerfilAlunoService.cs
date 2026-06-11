using GymAI.Api.Common;
using GymAI.Api.DTOs;
using GymAI.Api.Entities;
using GymAI.Api.Repositories;
namespace GymAI.Api.Services;
public class PerfilAlunoService : IPerfilAlunoService
{
    private readonly IPerfilAlunoRepository _repo;
    private readonly ILogger<PerfilAlunoService> _logger;
    public PerfilAlunoService(IPerfilAlunoRepository repo, ILogger<PerfilAlunoService> logger) { _repo = repo; _logger = logger; }
    public async Task<Result<PerfilAlunoResponse>> ObterAsync(int usuarioId)
    {
        var perfil = await _repo.ObterPorUsuarioAsync(usuarioId);
        return perfil is null ? Result<PerfilAlunoResponse>.Fail("Perfil ainda não cadastrado.") : Result<PerfilAlunoResponse>.Ok(Map(perfil));
    }
    public async Task<Result<PerfilAlunoResponse>> SalvarAsync(int usuarioId, PerfilAlunoRequest request)
    {
        try
        {
            if (request.FrequenciaSemanal <= 0 || request.TempoPorTreinoMinutos <= 0) return Result<PerfilAlunoResponse>.Fail("Frequência e tempo por treino são obrigatórios.");
            var perfil = await _repo.ObterPorUsuarioAsync(usuarioId) ?? new PerfilAluno { UsuarioId = usuarioId };
            perfil.Objetivo = request.Objetivo;
            perfil.NivelExperiencia = request.NivelExperiencia;
            perfil.PesoAtual = request.PesoAtual;
            perfil.Altura = request.Altura;
            perfil.FrequenciaSemanal = request.FrequenciaSemanal;
            perfil.TempoPorTreinoMinutos = request.TempoPorTreinoMinutos;
            perfil.PossuiLesao = request.PossuiLesao;
            perfil.DescricaoLesao = request.DescricaoLesao;
            perfil.EquipamentosDisponiveis = request.EquipamentosDisponiveis;
            perfil.Observacoes = request.Observacoes;
            await _repo.SalvarAsync(perfil);
            return Result<PerfilAlunoResponse>.Ok(Map(perfil), "Perfil salvo com sucesso.");
        }
        catch(Exception ex) { _logger.LogError(ex, "Erro ao salvar perfil"); return Result<PerfilAlunoResponse>.Fail("Erro interno ao salvar perfil."); }
    }
    private static PerfilAlunoResponse Map(PerfilAluno x) => new()
    {
        Id = x.Id, UsuarioId = x.UsuarioId, Objetivo = x.Objetivo, NivelExperiencia = x.NivelExperiencia,
        PesoAtual = x.PesoAtual, Altura = x.Altura, FrequenciaSemanal = x.FrequenciaSemanal,
        TempoPorTreinoMinutos = x.TempoPorTreinoMinutos, PossuiLesao = x.PossuiLesao,
        DescricaoLesao = x.DescricaoLesao, EquipamentosDisponiveis = x.EquipamentosDisponiveis, Observacoes = x.Observacoes
    };
}
