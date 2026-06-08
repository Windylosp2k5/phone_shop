using Microsoft.EntityFrameworkCore;
using phone_shop.Models;

namespace phone_shop.Data;

public static class DbInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        await using var scope = services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<phone_shop.DB.phone_shopDBContext>();
        await db.Database.MigrateAsync();

        if (await db.Categories.AnyAsync())
        {
            return;
        }

        var categories = new[]
        {
            new Category { Name = "Apple", Description = "iPhone and Apple accessories" },
            new Category { Name = "Samsung", Description = "Samsung Galaxy phones" },
            new Category { Name = "Xiaomi", Description = "Xiaomi and Redmi phones" }
        };
        db.Categories.AddRange(categories);
        await db.SaveChangesAsync();

        db.Products.AddRange(
            new Product
            {
                Name = "iPhone 15 Pro Max",
                Slug = "iphone-15-pro-max",
                Description = "Titanium design, powerful A17 Pro chip and professional camera system.",
                Price = 34990000,
                PriceSale = 31990000,
                Photo = "/img/products/product-1-1.png",
                CategoryId = categories[0].Id,
                Featured = true
            },
            new Product
            {
                Name = "Samsung Galaxy S24 Ultra",
                Slug = "samsung-galaxy-s24-ultra",
                Description = "Premium Galaxy phone with S Pen and high-resolution camera.",
                Price = 33990000,
                PriceSale = 29990000,
                Photo = "/img/products/product-2-1.png",
                CategoryId = categories[1].Id,
                Featured = true
            },
            new Product
            {
                Name = "Xiaomi 14",
                Slug = "xiaomi-14",
                Description = "Compact flagship phone with Leica camera and fast charging.",
                Price = 22990000,
                PriceSale = 19990000,
                Photo = "/img/products/product-3-1.png",
                CategoryId = categories[2].Id,
                Featured = true
            },
            new Product
            {
                Name = "iPhone 14",
                Slug = "iphone-14",
                Description = "Reliable performance, excellent camera and long software support.",
                Price = 19990000,
                PriceSale = 16990000,
                Photo = "/img/products/product-4-1.png",
                CategoryId = categories[0].Id,
                Featured = true
            },
            new Product
            {
                Name = "Samsung Galaxy A55",
                Slug = "samsung-galaxy-a55",
                Description = "Balanced mid-range phone with AMOLED display and durable design.",
                Price = 10990000,
                PriceSale = 9490000,
                Photo = "/img/products/product-5-1.png",
                CategoryId = categories[1].Id,
                Featured = true
            },
            new Product
            {
                Name = "Redmi Note 13 Pro",
                Slug = "redmi-note-13-pro",
                Description = "High-resolution camera, smooth display and strong battery life.",
                Price = 8990000,
                PriceSale = 7490000,
                Photo = "/img/products/product-6-1.png",
                CategoryId = categories[2].Id,
                Featured = true
            });

        await db.SaveChangesAsync();
    }
}
