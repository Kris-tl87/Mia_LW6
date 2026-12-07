# Event Ticketing API — LW6 (Deployment)

ASP.NET Core 10 REST API (MongoDB + JWT) для лабораторної роботи LW6.

## Розгортання (Railway)

- **Публічна адреса:** https://api-production-1167e702.up.railway.app
- **Swagger UI:** https://api-production-1167e702.up.railway.app/swagger
- **OpenAPI JSON:** https://api-production-1167e702.up.railway.app/swagger/v1/swagger.json

Проєкт розгортається з цього репозиторію (гілка `main`) — кожен `push` у `main`
автоматично запускає новий білд і деплой (Railway Auto Deploy). Railway збирає образ за
`Dockerfile` (SDK .NET 10 → ASP.NET runtime .NET 10) і запускає застосунок на порту
зі змінної середовища `PORT`.

### Змінні середовища сервісу

| Змінна | Значення |
| --- | --- |
| `JwtSettings__SecretKey` | секретний ключ JWT (≥ 32 символів) |
| `JwtSettings__Issuer` | `EventTicketingApi` |
| `JwtSettings__Audience` | `EventTicketingClient` |
| `JwtSettings__AccessTokenExpirationMinutes` | `60` |
| `JwtSettings__RefreshTokenExpirationDays` | `7` |
| `MongoDb__ConnectionString` | рядок підключення MongoDB Atlas |
| `MongoDb__DatabaseName` | `tickets` |
| `AllowedHosts` | `*` |

### Перевірка

```powershell
curl https://api-production-1167e702.up.railway.app/swagger/index.html
curl https://api-production-1167e702.up.railway.app/api/events
```
