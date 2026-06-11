namespace GymAI.Api.DTOs;

public class GerarTreinoIaRequest
{
    public string Objetivo { get; set; } = string.Empty;
    public string NivelExperiencia { get; set; } = string.Empty;
    public int DiasPorSemana { get; set; }
    public int TempoPorTreinoMinutos { get; set; }
    public string? Equipamentos { get; set; }
    public string? Restricoes { get; set; }
    public string? Observacoes { get; set; }
}

public class TreinoResponse
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Objetivo { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; }
    public List<TreinoDiaResponse> Dias { get; set; } = new();
}

public class TreinoDiaResponse
{
    public int Id { get; set; }
    public string DiaSemana { get; set; } = string.Empty;
    public string Nome { get; set; } = string.Empty;
    public string FocoMuscular { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public List<TreinoExercicioResponse> Exercicios { get; set; } = new();
}

public class TreinoExercicioResponse
{
    public int Id { get; set; }
    public string NomeExercicio { get; set; } = string.Empty;
    public string Series { get; set; } = string.Empty;
    public string Repeticoes { get; set; } = string.Empty;
    public string? CargaSugerida { get; set; }
    public string TempoDescanso { get; set; } = string.Empty;
    public string? Observacao { get; set; }
    public int Ordem { get; set; }
}
