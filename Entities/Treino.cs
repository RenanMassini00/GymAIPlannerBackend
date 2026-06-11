namespace GymAI.Api.Entities;

public class Treino : BaseEntity
{
    public int UsuarioId { get; set; }
    public Usuario? Usuario { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Objetivo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public bool GeradoPorIa { get; set; } = true;
    public string? PromptUtilizado { get; set; }
    public List<TreinoDia> Dias { get; set; } = new();
}
