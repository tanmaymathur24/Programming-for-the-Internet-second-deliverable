using Microsoft.EntityFrameworkCore;
using OrderService.Api.Models;

namespace OrderService.Api.Data;

public class OrdersDbContext : DbContext //interact with the database
{
    //DbContext options via dependency injection
    public OrdersDbContext(DbContextOptions<OrdersDbContext> options)
        : base(options) { }

        //represents the orders table in the database
    public DbSet<Order> Orders => Set<Order>();
}
