using GymAI.Api.Common;
using GymAI.Api.DTOs;
using GymAI.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace GymAI.Api.Controllers;
[ApiController]
[Authorize]
[Route("api/perfil")]
public class PerfilAlunoController : ControllerBase
{
    private readonly IPerfilAlunoService _service;
    public PerfilAlunoController(IPerfilAlunoService service) => _service = service;
    [HttpGet("meu-perfil")]
    public async Task<IActionResult> Obter() { var result = await _service.ObterAsync(User.GetUserId()); return result.Success ? Ok(result) : NotFound(result); }
    [HttpPost]
    public async Task<IActionResult> Salvar(PerfilAlunoRequest request) { var result = await _service.SalvarAsync(User.GetUserId(), request); return result.Success ? Ok(result) : BadRequest(result); }
    [HttpPut]
    public async Task<IActionResult> Alterar(PerfilAlunoRequest request) { var result = await _service.SalvarAsync(User.GetUserId(), request); return result.Success ? Ok(result) : BadRequest(result); }
}
