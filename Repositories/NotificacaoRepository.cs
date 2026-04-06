using MongoDB.Driver;
using RhAuditoriaMongoService.Models;

namespace RhAuditoriaMongoService.Repositories;

public class NotificacaoRepository
{
    private readonly MongoContext _context;
    public NotificacaoRepository(MongoContext context) => _context = context;

    public Task RegistrarAsync(Notificacao notificacao) =>
        _context.Notificacoes.InsertOneAsync(notificacao);

    public async Task<List<Notificacao>> ListarPorFuncionarioAsync(int funcionarioId) =>
        await _context.Notificacoes.Find(x => x.FuncionarioId == funcionarioId)
            .SortByDescending(x => x.CriadoEm)
            .ToListAsync();
}
