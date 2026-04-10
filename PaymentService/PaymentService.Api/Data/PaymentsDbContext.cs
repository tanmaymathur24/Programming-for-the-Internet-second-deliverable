using Microsoft.EntityFrameworkCore;
using PaymentService.Api.Models;

namespace PaymentService.Api.Data;

// interact with the database
public class PaymentsDbContext : DbContext
{
    // options through Dependency Injection
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options)
        : base(options) { }
    
    //payment db
    public DbSet<Payment> Payments => Set<Payment>();
}
