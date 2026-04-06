using Microsoft.AspNetCore.Mvc;
using RhAuditoriaMongoService.DTOs;
using RhAuditoriaMongoService.Services;

namespace RhAuditoriaMongoService.Controllers;

[ApiController]
[Route("api/notificacoes")]
public class NotificacoesController : ControllerBase
{
    private readonly NotificacaoService _service;
    public NotificacoesController(NotificacaoService service) => _service = service;

    [HttpPost("registrar")]
    public async Task<IActionResult> Registrar([FromBody] RegistrarNotificacaoDto dto)
    {
        await _service.RegistrarAsync(dto);
        return Ok(new { mensagem = "Notificacao registrada com sucesso." });
    }

    [HttpGet("funcionario/{funcionarioId:int}")]
    public async Task<IActionResult> ListarPorFuncionario(int funcionarioId)
    {
        var itens = await _service.ListarPorFuncionarioAsync(funcionarioId);
        return Ok(itens);
    }
}
