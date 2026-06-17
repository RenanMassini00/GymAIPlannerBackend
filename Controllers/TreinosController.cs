using GymAI.Api.Common;
using GymAI.Api.DTOs;
using GymAI.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymAI.Api.Controllers;
[ApiController]
[Authorize]
[Route("api/treinos")]
public class TreinosController : ControllerBase
{
    private readonly ITreinoService _service;
    public TreinosController(ITreinoService service) => _service = service;
    [HttpPost("gerar-com-ia")]
    public async Task<IActionResult> Gerar(GerarTreinoIaRequest request) { var result = await _service.GerarComIaAsync(User.GetUserId(), request); return result.Success ? Ok(result) : BadRequest(result); }
    [HttpGet]
    public async Task<IActionResult> Listar()
    {
        var result = await _service.ListarAsync(User.GetUserId());
        return result.Success ? Ok(result) : BadRequest(result);
    }
    [HttpGet("{id:int}")]
    public async Task<IActionResult> Obter(int id) { var result = await _service.ObterAsync(User.GetUserId(), id); return result.Success ? Ok(result) : NotFound(result); }
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Excluir(int id) { var result = await _service.ExcluirAsync(User.GetUserId(), id); return result.Success ? Ok(result) : NotFound(result); }
}
