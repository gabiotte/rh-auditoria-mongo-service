using RhAuditoriaMongoService.DTOs;
using RhAuditoriaMongoService.Models;
using RhAuditoriaMongoService.Repositories;

namespace RhAuditoriaMongoService.Services;

public class NotificacaoService
{
    private readonly NotificacaoRepository _repository;
    public NotificacaoService(NotificacaoRepository repository) => _repository = repository;

    public Task RegistrarAsync(RegistrarNotificacaoDto dto) =>
        _repository.RegistrarAsync(new Notificacao
        {
            FuncionarioId = dto.FuncionarioId,
            Titulo = dto.Titulo,
            Mensagem = dto.Mensagem
        });

    public Task<List<Notificacao>> ListarPorFuncionarioAsync(int funcionarioId) =>
        _repository.ListarPorFuncionarioAsync(funcionarioId);
}
