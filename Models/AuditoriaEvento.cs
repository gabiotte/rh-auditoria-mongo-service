using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RhAuditoriaMongoService.Models;

public class AuditoriaEvento
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int FuncionarioId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
