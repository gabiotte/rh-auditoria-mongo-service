namespace RhAuditoriaMongoService.DTOs;

public class RegistrarAuditoriaDto
{
    public int FuncionarioId { get; set; }
    public string Acao { get; set; } = string.Empty;
    public string Origem { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
}
