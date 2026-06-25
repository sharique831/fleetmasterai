# Backend

The backend is organized as independent .NET 8 microservices. Each service follows Clean Architecture:

```text
src/
  Service.Domain/
  Service.Application/
  Service.Infrastructure/
  Service.Api/
tests/
  Service.UnitTests/
  Service.IntegrationTests/
```
