# Product Search MCP

En MCP-server skrevet i C# og .NET, der lader en AI søge i produkterne i en webshop.

Serveren bruger [Model Context Protocol (MCP)](https://modelcontextprotocol.io) og det officielle MCP C# SDK. En AI-klient, fx Claude, kan se serverens værktøjer og bruge dem til at svare på spørgsmål som *"Find noget i kategorien Have under 200 kr."*

![Claude bruger product-search](docs/claude-category.png)

## Værktøjer

| Værktøj | Parametre | Beskrivelse |
|---|---|---|
| `search_products` | `query`, `maxPrice`, `category` (alle valgfri) | Søger i produktnavne og kan filtrere på maksimal pris og kategori |
| `get_product` | `id` | Henter ét produkt ud fra dets id |
| `list_categories` | ingen | Returnerer alle kategorier, hver kun én gang |

## Kom i gang

**Krav:** [.NET 10 SDK](https://dotnet.microsoft.com/download)

```
git clone https://github.com/Brandt-prog/product-search-mcp.git
cd product-search-mcp
dotnet build ProductSearchMcp
```

### Test med MCP Inspector

Kræver [Node.js](https://nodejs.org).

```
npx @modelcontextprotocol/inspector dotnet run --project ProductSearchMcp
```

### Brug med Claude Code

Projektet indeholder en `.mcp.json`, så Claude Code automatisk finder serveren, når projektmappen åbnes. Godkend serveren, når Claude spørger.

### Kør tests

```
dotnet test ProductSearchMcp.Tests
```

## Projektstruktur

```
product-search-mcp/
├── .mcp.json                  Konfiguration til Claude Code
├── ProductSearchMcp/
│   ├── Program.cs             Opsætning af MCP-serveren (stdio-transport)
│   ├── Product.cs             Produktmodellen
│   ├── ProductStore.cs        Produktdata (liste i hukommelsen)
│   └── ProductTools.cs        De tre MCP-værktøjer
└── ProductSearchMcp.Tests/
    └── ProductToolsTests.cs   xUnit-tests af værktøjerne
```

## Designvalg

- **Kategorifilter ud fra rigtig brug.** Den første version kunne kun søge i produktnavne. Da jeg testede med Claude, hentede den alle produkter og sorterede selv for at finde en kategori. Jeg tilføjede derfor en `category`-parameter, så Claude nu kan finde svaret med ét værktøjskald.
- **Værktøjsbeskrivelser til AI'en.** Beskrivelserne fortæller AI'en, hvornår værktøjet skal bruges, og hvad parametrene betyder. `search_products` henviser fx til `list_categories`, så AI'en kan slå de gyldige kategorier op først.
- **Portabelt schema.** `maxPrice` var oprindeligt `decimal?`, hvilket giver typen "number eller null". MCP Inspector advarede om, at nogle klienter ikke understøtter det, så den er nu `decimal` med `0` som "ingen grænse".
- **Logs til stderr.** Serveren kommunikerer via stdin/stdout, så alle logbeskeder sendes til stderr for ikke at blande sig med MCP-beskederne.

## Næste skridt

- Gem produkterne i en database med SQLite og Entity Framework Core
- Brug Elasticsearch til søgningen
- Tilføj HTTP-transport, så serveren kan køre på en anden maskine