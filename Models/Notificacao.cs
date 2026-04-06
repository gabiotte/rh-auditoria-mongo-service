using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace RhAuditoriaMongoService.Models;

public class Notificacao
{
    [BsonId]
    [BsonRepresentation(BsonType.ObjectId)]
    public string? Id { get; set; }

    public int FuncionarioId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
    public bool Lida { get; set; } = false;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
