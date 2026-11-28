using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class ProductTools
{
    [McpServerTool, Description("Søger efter produkter, hvor navnet indeholder søgeordet. maxPrice filtrerer på maksimal pris, 0 betyder ingen grænse.")]
    public static List<Product> SearchProducts(string query, decimal maxPrice = 0)
    {
        var result = ProductStore.Products
        .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase)
         || p.Category.Contains(query, StringComparison.OrdinalIgnoreCase));

        if (maxPrice > 0)
        {
            result = result.Where(p => p.Price <= maxPrice);
        }

        return result.ToList();
    }

    [McpServerTool, Description("Henter ét produkt ud fra dets id.")]
    public static Product? GetProduct(int id)
    {
        var result = ProductStore.Products
        .FirstOrDefault(p => p.Id == id);

        return result;
    }

    [McpServerTool, Description("Returnerer navnene på alle produktkategorier, hver kun én gang. Brug den til at se, hvilke kategorier der findes.")]
    public static List<string> ListCategories()
    {
        var result = ProductStore.Products
        .Select(p => p.Category)
        .Distinct()
        .ToList();

        return result;
    }
}