using CatalogService.Api.Models;
using Microsoft.Extensions.DependencyInjection;

namespace CatalogService.Api.Data
{
    public static class DbInitializer
    {
        public static void Initialize(IServiceProvider services)
        {
            using var scope = services.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<CatalogDbContext>();

            context.Database.EnsureCreated();

            if (context.Products.Any())
                return;

            var cat1 = new Category { Name = "Smartphones" };
            var cat2 = new Category { Name = "Laptops" };

            context.Categories.AddRange(cat1, cat2);
            context.SaveChanges();

            var products = new[]
            {
                new Product { Name = "iPhone 15", Price = 999m, CategoryId = cat1.Id },
                new Product { Name = "Samsung Galaxy S24", Price = 899m, CategoryId = cat1.Id },
                new Product { Name = "Asus VivoBook", Price = 1200m, CategoryId = cat2.Id }
            };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }
}

