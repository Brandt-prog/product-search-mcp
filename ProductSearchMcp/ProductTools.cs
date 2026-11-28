using ModelContextProtocol.Server;
using System.ComponentModel;

[McpServerToolType]
public static class ProductTools
{
    [McpServerTool, Description("Søger efter produkter, hvor navnet indeholder søgeordet. maxPrice filtrerer på maksimal pris, 0 betyder ingen grænse.")]
    public static List<Product> SearchProducts(string query, decimal maxPrice = 0)
    {
        var result = ProductStore.Products
        .Where(p => p.Name.Contains(query, StringComparison.OrdinalIgnoreCase));

        if (maxPrice > 0)
        {
            result = result.Where(p => p.Price <= maxPrice);
        }

        return result.ToList();
    }

    [McpServerTool, Description("Tager et Id og returnerer det ene produkt")]
    public static Product? GetProduct(int id)
    {
        var result = ProductStore.Products
        .FirstOrDefault(p => p.Id == id);

        return result;
    }
}