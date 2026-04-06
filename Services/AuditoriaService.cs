using RhAuditoriaMongoService.DTOs;
using RhAuditoriaMongoService.Models;
using RhAuditoriaMongoService.Repositories;

namespace RhAuditoriaMongoService.Services;

public class AuditoriaService
{
    private readonly AuditoriaRepository _repository;
    public AuditoriaService(AuditoriaRepository repository) => _repository = repository;

    public Task RegistrarAsync(RegistrarAuditoriaDto dto) =>
        _repository.RegistrarAsync(new AuditoriaEvento
        {
            FuncionarioId = dto.FuncionarioId,
            Acao = dto.Acao,
            Origem = dto.Origem,
            Descricao = dto.Descricao
        });

    public Task<List<AuditoriaEvento>> ListarPorFuncionarioAsync(int funcionarioId) =>
        _repository.ListarPorFuncionarioAsync(funcionarioId);
}
