# healthCheckCSharp

API mínima de diagnóstico em ASP.NET Core com foco em qualidade de código, separação de responsabilidades e observabilidade básica.

## Requisitos

- .NET SDK 10.0+

## Executar localmente

```bash
dotnet restore
dotnet run
```

## Endpoints

- `GET /`: diagnóstico consolidado da aplicação
- `GET /diagnostics`: mesma resposta detalhada de diagnóstico
- `GET /health/live`: liveness check
- `GET /health/ready`: readiness check

## Health checks incluídos

- `self`: confirma que a API está acessível
- `process`: valida o processo atual e expõe métricas básicas
- `memory`: aplica thresholds configuráveis para heap gerenciado

## Configuração

As opções de diagnóstico ficam em `appsettings.json`, na seção `Diagnostics`:

- `ServiceName`
- `ServiceVersion`
- `MemoryThresholdMb`
- `DegradedMemoryThresholdMb`

## Estrutura

- `Program.cs`: composition root
- `Bootstrap/`: registro de serviços e mapeamento dos endpoints
- `Diagnostics/HealthChecks/`: health checks modulares
- `Diagnostics/Services/`: orquestração do diagnóstico consolidado
- `Diagnostics/Contracts/`: contratos de resposta da API
- `Diagnostics/Writers/`: formatação padronizada da saída dos health checks
