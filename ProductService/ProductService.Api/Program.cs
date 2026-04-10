using ProductService.Api.Data;
using Microsoft.EntityFrameworkCore;
using ProductService.Api.Services.Messaging;

// Create app
var builder = WebApplication.CreateBuilder(args);
// set up ProductDbContext with SQLite database
builder.Services.AddDbContext<ProductDbContext>(options =>
    options.UseSqlite("Data Source=Data/Products.db"));

builder.Services.AddControllers();//add controllers
//add endpoint Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();//add swagger

//add HttpClient to communicate with Supplier Service
builder.Services.AddHttpClient<ISupplierClient, SupplierClient>(client =>
{
    client.BaseAddress = new Uri("http://supplierservice:8080/");
});


builder.Services.AddHostedService<RabbitMQConsumerService>();

var app = builder.Build();// build app
// add database to startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ProductDbContext>();
    db.Database.EnsureCreated();
}
app.UseSwagger();// add midileware 
app.UseSwaggerUI(); //add swagger UI
app.MapControllers();// Map controller routes
app.Run();//start app
