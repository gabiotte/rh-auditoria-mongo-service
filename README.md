# RH Auditoria Mongo Service

Serviço em **.NET 8 + MongoDB Atlas** para armazenar auditoria e notificações.

## Responsabilidade
- registrar eventos de auditoria
- listar histórico por funcionário
- registrar notificações
- listar notificações por funcionário

## Endpoints principais (PT-BR)
- `POST /api/auditoria-eventos/registrar`
- `GET /api/auditoria-eventos/funcionario/{funcionarioId}`
- `POST /api/notificacoes/registrar`
- `GET /api/notificacoes/funcionario/{funcionarioId}`

## Executar local
```bash
cp appsettings.example.json appsettings.json
dotnet restore
dotnet run
```
