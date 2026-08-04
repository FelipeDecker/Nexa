# Nexa.Catalog.Api

API responsável pelo catálogo de eventos da plataforma **Nexa**. É responsável por gerenciar os locais (`Venue`), os shows/eventos (`Show`) e os tipos de ingresso (`TicketType`) disponíveis para venda.

## Tecnologias

- .NET 10 / ASP.NET Core Web API
- Entity Framework Core
- Npgsql (PostgreSQL)
- NSwag (geração de documentação/cliente OpenAPI)

## Entidades

| Entidade     | Descrição                                                                 |
|--------------|----------------------------------------------------------------------------|
| `Venue`      | Local onde os shows acontecem (nome, endereço, capacidade máxima).         |
| `Show`       | Evento/show cadastrado, vinculado a um `Venue` (`LocalId`).                |
| `TicketType` | Tipo de ingresso de um `Show` (preço, quantidade total/disponível).        |

O acesso a dados é feito através do `CatalogDbContext` (`Data/CatalogDbContext.cs`), que expõe os `DbSet`s `Shows`, `TicketTypes` e `Venues`.

## Configuração da conexão com o banco

A connection string é lida de `ConnectionStrings:CatalogDb` (`appsettings.json`):

```json
"ConnectionStrings": {
  "CatalogDb": "Host=localhost;Port=5432;Database=nexa_catalog;Username=postgres;Password=postgres"
}
```

Ajuste esses valores conforme o ambiente (local, container, etc.).

## Executando com Docker

O projeto possui um `Dockerfile` (`Nexa.Catalog.Api/Dockerfile`) e um `docker-compose.yml` na raiz do repositório, que sobe o PostgreSQL e a própria API.

> Os comandos abaixo devem ser executados a partir da raiz do repositório (`Nexa/`), onde está o `docker-compose.yml`.

### 1. Subir apenas o PostgreSQL

Útil para rodar a API localmente via `dotnet run` ou pela IDE, usando o banco em container:

```powershell
docker compose up postgres
```

O banco ficará disponível em `localhost:5432` (usuário `postgres`, senha `postgres`, database `nexa_catalog`).

### 2. Subir tudo (PostgreSQL + Catalog.Api)

Builda a imagem da API a partir do `Dockerfile` e sobe os dois serviços já conectados entre si:

```powershell
docker compose up --build
```

A API ficará disponível em `http://localhost:8080` (e `https://localhost:8081`), e o PostgreSQL em `localhost:5432`.

Para derrubar os containers:

```powershell
docker compose down
```

Para remover também o volume de dados do PostgreSQL:

```powershell
docker compose down -v
```

## Executando localmente (sem Docker)

1. Suba um PostgreSQL (ex.: `docker compose up postgres`) ou aponte a connection string para uma instância já existente.
2. Rode a API pela IDE ou via CLI:

```powershell
dotnet run --project Nexa.Catalog.Api
```
