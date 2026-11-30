var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHealthChecks();
var app = builder.Build();

app.MapHealthChecks("/health");

app.MapGet("/products", (string? query, decimal? maxPrice, string? category, ILogger<Program> logger) =>
{
    var result = ProductService.Search(query ?? "", maxPrice ?? 0, category ?? "");
    logger.LogInformation("Søgning query={Query} maxPrice={MaxPrice} category={Category} gav {Count} resultater",
        query, maxPrice, category, result.Count);
    return result;
});

app.MapGet("/categories", () =>
{
    return ProductService.ListCategories();
});

app.MapGet("/products/{id}", (int id, ILogger<Program> logger) =>
{
    var product = ProductService.GetById(id);
    if (product == null)
    {
        logger.LogWarning("Produkt med id {Id} blev ikke fundet", id);
        return Results.NotFound();
    }

    return Results.Ok(product);
});

app.Run();