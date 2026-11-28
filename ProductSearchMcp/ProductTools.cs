using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class ProductTools
{
    [McpServerTool, Description("Søger efter produkter. query søger i produktnavnet (tom = alle produkter). maxPrice filtrerer på maksimal pris, 0 betyder ingen grænse. category filtrerer på præcis kategorinavn, fx 'Have', tom betyder alle kategorier. Brug list_categories for at se de mulige kategorier.")]
    public static List<Product> SearchProducts(string query = "", decimal maxPrice = 0, string category = "")
    {
        var result = ProductStore.Products
        .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

        if (maxPrice > 0)
        {
            result = result.Where(p => p.Price <= maxPrice);
        }

        if (category != "")
        {
            result = result.Where(p => p.Category.Equals(category, StringComparison.OrdinalIgnoreCase));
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