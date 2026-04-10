using Microsoft.EntityFrameworkCore;
using SupplierService.Api.Models;

namespace SupplierService.Api.Data;
// DbContext for supplier database access
public class SuppliersDbContext : DbContext
{
    //constructor DbContext 
    public SuppliersDbContext(DbContextOptions<SuppliersDbContext> options)
        : base(options) { }
    //suppliers table
    public DbSet<Supplier> Suppliers => Set<Supplier>();
}
