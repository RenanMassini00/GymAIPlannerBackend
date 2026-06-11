namespace GymAI.Api.Entities;

public class TreinoExercicio : BaseEntity
{
    public int TreinoDiaId { get; set; }
    public TreinoDia? TreinoDia { get; set; }
    public string NomeExercicio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Repeticoes { get; set; } = string.Empty;
    public string? CargaSugerida { get; set; }
    public string TempoDescanso { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public int Ordem { get; set; }
}
