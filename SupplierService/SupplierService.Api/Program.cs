using SupplierService.Api.Data;
using Microsoft.EntityFrameworkCore;

 //create application builder
var builder = WebApplication.CreateBuilder(args);

//SuppliersDbContext with SQLite database
builder.Services.AddDbContext<SuppliersDbContext>(options =>
    options.UseSqlite("Data Source=Data/Suppliers.db"));

builder.Services.AddControllers();// enable controller
builder.Services.AddEndpointsApiExplorer();//enable endpoints for swagger
builder.Services.AddSwaggerGen();//enable swagger

var app = builder.Build();
//check db is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<SuppliersDbContext>();
    db.Database.EnsureCreated();
}
app.UseSwagger();//enable swagger
app.UseSwaggerUI();// enable UI
app.MapControllers();//map controller
app.Run();// start
