namespace GymAI.Api.Entities;

public class Usuario : BaseEntity
{
    public string Nome { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string SenhaHash { get; set; } = string.Empty;
    public PerfilAluno? PerfilAluno { get; set; }
    public List<Treino> Treinos { get; set; } = new();
}
