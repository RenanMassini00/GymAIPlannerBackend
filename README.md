# GymAI.Api

API .NET para sistema de treinos com IA.

## Rodar local

1. Crie o banco usando `GymAI.Database/gymai_database.sql`.
2. Ajuste a connection string em `appsettings.json`.
3. Execute:

```bash
dotnet restore
dotnet run
```

Swagger: `https://localhost:xxxx/swagger` ou `http://localhost:xxxx/swagger`.

## IA

A classe `AiWorkoutService` está preparada para integração real, mas por padrão gera um treino mockado para o projeto funcionar sem chave.
