var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/products", (string? query, decimal? maxPrice, string? category) =>
{
    return ProductService.Search(query ?? "", maxPrice ?? 0, category ?? "");
});

app.MapGet("/categories", () =>
{
    return ProductService.ListCategories();
});

app.MapGet("/products/{id}", (int id) =>
{
    var product = ProductService.GetById(id);

    if (product == null)
    {
        return Results.NotFound();
    }

    return Results.Ok(product);
});

app.Run();