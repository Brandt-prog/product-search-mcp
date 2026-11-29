public static class ProductStore
{
    public static List<Product> Products = new List<Product>
    {
        new Product { Id = 1,  Name = "Hammer",            Category = "Værktøj", Price = 89.95m,  InStock = true },
        new Product { Id = 2,  Name = "Skruetrækkersæt",   Category = "Værktøj", Price = 149.00m, InStock = true },
        new Product { Id = 3,  Name = "Boremaskine",       Category = "Værktøj", Price = 499.00m, InStock = false },
        new Product { Id = 4,  Name = "Haveslange 25 m",   Category = "Have",    Price = 199.00m, InStock = true },
        new Product { Id = 5,  Name = "Grensaks",          Category = "Have",    Price = 129.95m, InStock = true },
        new Product { Id = 6,  Name = "Plæneklipper",      Category = "Have",    Price = 1999.00m, InStock = false },
        new Product { Id = 7,  Name = "LED-pære 9W",       Category = "Belysning", Price = 29.95m, InStock = true },
        new Product { Id = 8,  Name = "Arbejdslampe",      Category = "Belysning", Price = 249.00m, InStock = true },
        new Product { Id = 9,  Name = "Bilvoks",           Category = "Bil",     Price = 79.95m,  InStock = true },
        new Product { Id = 10, Name = "Startkabler",       Category = "Bil",     Price = 159.00m, InStock = false }
    };
}