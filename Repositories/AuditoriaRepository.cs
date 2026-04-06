using MongoDB.Driver;
using RhAuditoriaMongoService.Models;

namespace RhAuditoriaMongoService.Repositories;

public class AuditoriaRepository
{
    private readonly MongoContext _context;
    public AuditoriaRepository(MongoContext context) => _context = context;

    public Task RegistrarAsync(AuditoriaEvento evento) =>
        _context.AuditoriaEventos.InsertOneAsync(evento);

    public async Task<List<AuditoriaEvento>> ListarPorFuncionarioAsync(int funcionarioId) =>
        await _context.AuditoriaEventos.Find(x => x.FuncionarioId == funcionarioId)
            .SortByDescending(x => x.CriadoEm)
            .ToListAsync();
}
