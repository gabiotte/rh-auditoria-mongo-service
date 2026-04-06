using RhAuditoriaMongoService.Repositories;
using RhAuditoriaMongoService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.Configure<MongoSettings>(builder.Configuration.GetSection("MongoSettings"));
builder.Services.AddSingleton<MongoContext>();
builder.Services.AddScoped<AuditoriaRepository>();
builder.Services.AddScoped<NotificacaoRepository>();
builder.Services.AddScoped<AuditoriaService>();
builder.Services.AddScoped<NotificacaoService>();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.MapGet("/", () => Results.Ok(new
{
    servico = "RH Auditoria Mongo Service",
    descricao = "Servico responsavel por auditoria e notificacoes usando MongoDB Atlas."
}));

app.MapControllers();
app.Run();

public class MongoSettings
{
    public string ConnectionString { get; set; } = string.Empty;
    public string DatabaseName { get; set; } = "gestao_rh";
    public string AuditoriaCollectionName { get; set; } = "auditoria_eventos";
    public string NotificacaoCollectionName { get; set; } = "notificacoes";
}
