using GymAI.Api.DTOs;
using GymAI.Api.Entities;
namespace GymAI.Api.Services;
public interface IAiWorkoutService
{
    Task<Treino> GerarTreinoAsync(int usuarioId, GerarTreinoIaRequest request);
}
