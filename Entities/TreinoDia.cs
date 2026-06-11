namespace GymAI.Api.Entities;

public class TreinoDia : BaseEntity
{
    public int TreinoId { get; set; }
    public Treino? Treino { get; set; }
    public string DiaSemana { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string FocoMuscular { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public List<TreinoExercicio> Exercicios { get; set; } = new();
}
