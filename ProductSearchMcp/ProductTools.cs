using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class ProductTools
{
    [McpServerTool, Description("Søger efter produkter. query søger i produktnavnet (tom = alle produkter). maxPrice filtrerer på maksimal pris, 0 betyder ingen grænse. category filtrerer på præcis kategorinavn, fx 'Have', tom betyder alle kategorier. Brug list_categories for at se de mulige kategorier.")]
    public static List<Product> SearchProducts(string query = "", decimal maxPrice = 0, string category = "")
    {
        return ProductService.Search(query, maxPrice, category);
    }

    [McpServerTool, Description("Henter ét produkt ud fra dets id.")]
    public static Product? GetProduct(int id)
    {
        return ProductService.GetById(id);
    }

    [McpServerTool, Description("Returnerer navnene på alle produktkategorier, hver kun én gang. Brug den til at se, hvilke kategorier der findes.")]
    public static List<string> ListCategories()
    {
        return ProductService.ListCategories();
    }
}