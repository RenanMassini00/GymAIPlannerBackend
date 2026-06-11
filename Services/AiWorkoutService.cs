using System.Text.Json;
using GymAI.Api.DTOs;
using GymAI.Api.Entities;
using GymAI.Api.Settings;
using Microsoft.Extensions.Options;

namespace GymAI.Api.Services;

public class AiWorkoutService : IAiWorkoutService
{
    private readonly AiSettings _settings;
    private readonly ILogger<AiWorkoutService> _logger;
    public AiWorkoutService(IOptions<AiSettings> settings, ILogger<AiWorkoutService> logger) { _settings = settings.Value; _logger = logger; }

    public Task<Treino> GerarTreinoAsync(int usuarioId, GerarTreinoIaRequest request)
    {
        // Ponto preparado para integrar com OpenAI, Azure OpenAI ou DeepSeek.
        // Por segurança e para o projeto rodar localmente, esta versão gera um treino mockado estruturado.
        var prompt = MontarPrompt(request);
        var treino = new Treino
        {
            UsuarioId = usuarioId,
            Nome = $"Treino IA - {request.Objetivo}",
            Objetivo = request.Objetivo,
            Descricao = "Treino gerado com base no objetivo, nível, tempo disponível e restrições informadas. Não substitui avaliação profissional.",
            GeradoPorIa = true,
            PromptUtilizado = prompt,
            Dias = GerarDias(request)
        };
        return Task.FromResult(treino);
    }

    private static string MontarPrompt(GerarTreinoIaRequest request) => JsonSerializer.Serialize(new
    {
        regra = "Crie um treino seguro em JSON. Não prescreva tratamento médico. Recomende acompanhamento profissional em caso de lesão.",
        request.Objetivo,
        request.NivelExperiencia,
        request.DiasPorSemana,
        request.TempoPorTreinoMinutos,
        request.Equipamentos,
        request.Restricoes,
        request.Observacoes
    });

    private static List<TreinoDia> GerarDias(GerarTreinoIaRequest request)
    {
        var dias = Math.Clamp(request.DiasPorSemana, 1, 6);
        var nomes = new[] { "Segunda", "Terça", "Quarta", "Quinta", "Sexta", "Sábado" };
        var focos = new[] { "Peito, ombro e tríceps", "Costas e bíceps", "Pernas controlado", "Cardio e core", "Full body", "Mobilidade e condicionamento" };
        var list = new List<TreinoDia>();
        for (var i = 0; i < dias; i++)
        {
            list.Add(new TreinoDia
            {
                DiaSemana = nomes[i],
                Nome = $"Treino {nomes[i]}",
                FocoMuscular = focos[i],
                Observacao = i == 2 && !string.IsNullOrWhiteSpace(request.Restricoes) ? "Evitar dor e reduzir amplitude se necessário." : "Aquecimento de 5 a 10 minutos antes do treino.",
                Exercicios = GerarExercicios(i)
            });
        }
        return list;
    }

    private static List<TreinoExercicio> GerarExercicios(int index)
    {
        string[][] baseEx =
        {
            new[] { "Supino máquina", "Desenvolvimento com halteres", "Tríceps corda", "Esteira moderada" },
            new[] { "Puxada frontal", "Remada baixa", "Rosca direta", "Bicicleta ergométrica" },
            new[] { "Leg press leve", "Cadeira extensora controlada", "Mesa flexora", "Panturrilha em pé" },
            new[] { "Esteira intervalada", "Prancha", "Abdominal máquina", "Elíptico" },
            new[] { "Agachamento goblet", "Remada unilateral", "Flexão inclinada", "Farmer walk" },
            new[] { "Mobilidade quadril", "Mobilidade torácica", "Caminhada inclinada", "Alongamento leve" }
        };
        return baseEx[index].Select((nome, i) => new TreinoExercicio
        {
            NomeExercicio = nome,
            Series = i == 3 ? "1" : "3",
            Repeticoes = i == 3 ? "10 a 20 minutos" : "10 a 12",
            TempoDescanso = i == 3 ? "Livre" : "60 segundos",
            Observacao = "Executar com técnica controlada.",
            Ordem = i + 1
        }).ToList();
    }
}
