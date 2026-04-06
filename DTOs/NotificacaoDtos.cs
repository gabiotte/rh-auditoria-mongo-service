namespace RhAuditoriaMongoService.DTOs;

public class RegistrarNotificacaoDto
{
    public int FuncionarioId { get; set; }
    public string Titulo { get; set; } = string.Empty;
    public string Mensagem { get; set; } = string.Empty;
}
