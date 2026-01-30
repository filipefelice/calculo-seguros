# API Cálculo de Seguros

API de cálculo de seguro de veículos conforme documentação do exame prático .NET. Arquitetura limpa (Clean Architecture), .NET 8, PostgreSQL e Docker.

## Requisitos

- .NET 8 SDK
- Docker e Docker Compose (para execução em containers)
- PostgreSQL 16 (se rodar a API fora do Docker)

## Execução com Docker Compose

Na raiz do repositório:

```bash
docker-compose up --build
```

- API: http://localhost:8080
- **Front-end (tela de relatório com médias aritméticas):** http://localhost:8080 ou http://localhost:8080/index.html
- Swagger: http://localhost:8080/swagger
- PostgreSQL: localhost:5432 (usuário/senha: postgres/postgres, database: calculoseguros)

A API aplica as migrações do EF Core na subida.

## Execução local (sem Docker)

1. Subir um PostgreSQL com database `calculoseguros` e connection string em `appsettings.Development.json`.
2. Na raiz:

```bash
dotnet run --project src/CalculoSeguros.WebApi
```

3. Acessar http://localhost:5149 (ou a porta em launchSettings).

## Testes

```bash
dotnet test
```

## Endpoints

| Método | Endpoint | Descrição |
|--------|----------|-----------|
| POST | /api/seguros | Cadastra seguro (veículo + segurado) e calcula valor |
| GET | /api/seguros/{id} | Busca seguro por ID |
| GET | /api/seguros/search?cpf=&marcaModelo= | Pesquisa seguros |
| GET | /api/seguros/calcular?valorVeiculo= | Apenas calcula valor do seguro (sem persistir) |
| GET | /api/seguros/relatorio/medias | Relatório em JSON com médias aritméticas dos seguros |

## Fórmulas do cálculo (didático)

- MARGEM_SEGURANÇA = 3%, LUCRO = 5%
- Taxa de Risco = (Valor do Veículo × 5) / (2 × Valor do Veículo) → 2,5%
- Prêmio de Risco = Taxa de Risco × Valor do Veículo
- Prêmio Puro = Prêmio de Risco × (1 + MARGEM_SEGURANÇA)
- Prêmio Comercial = Prêmio Puro × (1 + LUCRO) = Valor do Seguro
