public class ProductToolsTests
{
    [Fact]
    public void SearchProducts_FindsProductByName()
    {
        var result = ProductTools.SearchProducts("hammer");

        Assert.Single(result);
        Assert.Equal("Hammer", result[0].Name);
    }

    [Fact]
    public void SearchProducts_FiltersByCategory()
    {
        var result = ProductTools.SearchProducts(category: "have");

        Assert.Equal(3, result.Count);
        Assert.All(result, p => Assert.Equal("Have", p.Category));
    }

    [Fact]
    public void GetProduct_ReturnsNull_WhenIdDoesNotExist()
    {
        var result = ProductTools.GetProduct(99);

        Assert.Null(result);
    }

    [Fact]
    public void ListCategories_ReturnsFourUniqueCategories()
    {
        var result = ProductTools.ListCategories();

        Assert.Equal(4, result.Count);
    }
}