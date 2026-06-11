namespace GymAI.Api.Entities;

public abstract class BaseEntity
{
    public int Id { get; set; }
    public bool Ativo { get; set; } = true;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
    public DateTime? AlteradoEm { get; set; }
}
