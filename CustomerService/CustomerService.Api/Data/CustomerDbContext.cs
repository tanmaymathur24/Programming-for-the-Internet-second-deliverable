using Microsoft.EntityFrameworkCore;
using CustomerService.Api.Models;

namespace CustomerService.Api.Data;

//for accessing the database
public class CustomerDbContext : DbContext
{
    // DbContext options via Dependency Injection
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options)
        : base(options) { }

    // show customers table in the database
    public DbSet<Customer> Customers => Set<Customer>();
}
