namespace GymAI.Api.Entities;

public class PerfilAluno : BaseEntity
{
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public string Objetivo { get; set; } = string.Empty;
    public string NivelExperiencia { get; set; } = string.Empty;
    public decimal PesoAtual { get; set; }
    public decimal Altura { get; set; }
    public int FrequenciaSemanal { get; set; }
    public int TempoPorTreinoMinutos { get; set; }
    public bool PossuiLesao { get; set; }
    public string? DescricaoLesao { get; set; }
    public string? EquipamentosDisponiveis { get; set; }
    public string? Observacoes { get; set; }
}
