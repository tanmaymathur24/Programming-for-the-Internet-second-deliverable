using Microsoft.EntityFrameworkCore;
using ProductService.Api.Models;

namespace ProductService.Api.Data;
// for product db
public class ProductDbContext : DbContext
{
    // DbContext options via dependency injection
    public ProductDbContext(DbContextOptions<ProductDbContext> options)
        : base(options) { }
        
    //products table in the database
    public DbSet<Product> Products => Set<Product>();
}
