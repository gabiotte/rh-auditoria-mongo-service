using Microsoft.Extensions.Options;
using MongoDB.Driver;
using RhAuditoriaMongoService.Models;

namespace RhAuditoriaMongoService;

public class MongoContext
{
    public IMongoCollection<AuditoriaEvento> AuditoriaEventos { get; }
    public IMongoCollection<Notificacao> Notificacoes { get; }

    public MongoContext(IOptions<MongoSettings> settings)
    {
        var client = new MongoClient(settings.Value.ConnectionString);
        var database = client.GetDatabase(settings.Value.DatabaseName);

        AuditoriaEventos = database.GetCollection<AuditoriaEvento>(settings.Value.AuditoriaCollectionName);
        Notificacoes = database.GetCollection<Notificacao>(settings.Value.NotificacaoCollectionName);
    }
}
