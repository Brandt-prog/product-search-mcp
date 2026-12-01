# Product Search

![Tests](https://github.com/Brandt-prog/product-search-mcp/actions/workflows/test.yml/badge.svg)

Et C#/.NET-projekt med produktsøgning i en lille webshop. Den samme søgelogik bruges to steder:

- **En MCP-server**, som lader en AI, fx Claude, søge i produkterne.
- **Et REST API** i ASP.NET Core, som kan kaldes over HTTP.

Projektet har xUnit-tests, en Dockerfile til API'et og CI med GitHub Actions.

## Struktur

| Projekt | Indhold |
|---|---|
| `ProductSearch.Core` | Produktmodellen, produktdata og søgelogikken (`ProductService`) |
| `ProductSearchMcp` | MCP-serveren. Tynde værktøjer, der kalder `ProductService` |
| `ProductSearchApi` | ASP.NET Core minimal API, der kalder `ProductService` |
| `ProductSearchMcp.Tests` | xUnit-tests af søgelogikken |

Søgelogikken ligger kun ét sted, i `ProductSearch.Core`. Både MCP-serveren og API'et bruger den, så en rettelse gælder begge steder.

## Krav

- .NET 10 SDK
- Node.js (kun til MCP Inspector)
- Docker (kun hvis API'et skal køre i en container)

## MCP-server

MCP-serveren bruger det officielle C# SDK (`ModelContextProtocol`) og kommunikerer over stdio. Logning sendes til stderr, så den ikke blander sig med MCP-beskederne på stdout.

Værktøjer:

| Værktøj | Beskrivelse |
|---|---|
| `search_products` | Søg på navn, med valgfri maksimal pris og kategori |
| `get_product` | Hent ét produkt ud fra id |
| `list_categories` | List alle kategorier |

Test serveren med MCP Inspector fra roden af repoet:

```
npx @modelcontextprotocol/inspector dotnet run --project ProductSearchMcp
```

Projektet har en `.mcp.json`, så Claude Code automatisk kan finde serveren.

![Claude bruger værktøjerne](docs/claude-category.png)

## REST API

| Endpoint | Beskrivelse |
|---|---|
| `GET /products?query=&maxPrice=&category=` | Søg efter produkter. Alle parametre er valgfrie |
| `GET /products/{id}` | Hent ét produkt. Giver 404, hvis det ikke findes |
| `GET /categories` | List alle kategorier |
| `GET /health` | Health check |

API'et logger søgninger og forespørgsler på produkter, der ikke findes, med struktureret logging.

Kør lokalt:

```
dotnet run --project ProductSearchApi
```

Kør i Docker:

```
docker build -t product-search-api .
docker run -p 8080:8080 product-search-api
```

Åbn derefter http://localhost:8080/products

Dockerfilen er multi-stage: første stage bygger med .NET SDK'et, og anden stage kører med det mindre ASP.NET runtime-image.

## Tests

```
dotnet test ProductSearchMcp.Tests
```

## CI

GitHub Actions kører ved hver pull request og ved push til `main`:

- `test`: bygger projektet og kører xUnit-testene
- `docker`: bygger Docker-imaget for at tjekke, at Dockerfilen virker
