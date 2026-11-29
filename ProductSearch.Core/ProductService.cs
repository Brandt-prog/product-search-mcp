public static class ProductService
{
    public static List<Product> Search(string query = "", decimal maxPrice = 0, string category = "")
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

    public static Product? GetById(int id)
    {
        var result = ProductStore.Products
        .FirstOrDefault(p => p.Id == id);

        return result;
    }

    public static List<string> ListCategories()
    {
        var result = ProductStore.Products
        .Select(p => p.Category)
        .Distinct()
        .ToList();

        return result;
    }
}