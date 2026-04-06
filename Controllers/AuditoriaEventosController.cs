using Microsoft.AspNetCore.Mvc;
using RhAuditoriaMongoService.DTOs;
using RhAuditoriaMongoService.Services;

namespace RhAuditoriaMongoService.Controllers;

[ApiController]
[Route("api/auditoria-eventos")]
public class AuditoriaEventosController : ControllerBase
{
    private readonly AuditoriaService _service;
    public AuditoriaEventosController(AuditoriaService service) => _service = service;

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistrarAuditoriaDto dto)
    {
        await _service.RegistrarAsync(dto);
        return Ok(new { mensagem = "Evento de auditoria registrado com sucesso." });
    }

    [HttpGet("funcionario/{funcionarioId:int}")]
    public async Task<IActionResult> ListarPorFuncionario(int funcionarioId)
    {
        var itens = await _service.ListarPorFuncionarioAsync(funcionarioId);
        return Ok(itens);
    }
}
