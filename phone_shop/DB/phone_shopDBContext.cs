using Microsoft.EntityFrameworkCore;
using phone_shop.Models;

namespace phone_shop.DB;

public class phone_shopDBContext : DbContext
{
    public phone_shopDBContext(DbContextOptions<phone_shopDBContext> options) : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Order> Orders => Set<Order>();
    public DbSet<OrderItem> OrderItems => Set<OrderItem>();
}
