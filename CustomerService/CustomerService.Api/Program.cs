using CustomerService.Api.Data;
using Microsoft.EntityFrameworkCore;

// creates the application builder
var builder = WebApplication.CreateBuilder(args);

// dbContext with SQLite database
builder.Services.AddDbContext<CustomerDbContext>(options =>
    options.UseSqlite("Data Source=Data/customers.db"));

// add controller support
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer(); //enable API endpoint discovery for Swagger
builder.Services.AddSwaggerGen();//register Swagger for API documentation

var app = builder.Build();// build application

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CustomerDbContext>();// get the DbContext from the service provider
    db.Database.EnsureCreated(); // check if dp is exist or not
}

app.UseSwagger(); //enable swagger middleware
app.UseSwaggerUI(); // enable swagger UI
app.MapControllers();// map controller routes
app.Run();// start application