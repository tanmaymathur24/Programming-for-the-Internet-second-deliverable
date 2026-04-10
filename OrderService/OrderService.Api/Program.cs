using Microsoft.EntityFrameworkCore;
using OrderService.Api.Data;

var builder = WebApplication.CreateBuilder(args);//create application builder

builder.Services.AddControllers();//register controller
//assigin OrdersDbContext with SQLite database
builder.Services.AddDbContext<OrdersDbContext>(options =>
    options.UseSqlite("Data Source=Data/orders.db"));
//assigin Httpclient to communicate with customer
builder.Services.AddHttpClient<ICustomerClient, CustomerClient>(client =>
{
client.BaseAddress = new Uri("http://customerservice:8080/");
});

//assigin Httpcient to communicate with product
builder.Services.AddHttpClient<IProductClient, ProductClient>(client =>
{
    client.BaseAddress = new Uri("http://productservice:8080/");
});
// enable swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();//swagger api

var app = builder.Build();
using (var scope = app.Services.CreateScope())// Create a scope
{
    // get di container
    var db = scope.ServiceProvider.GetRequiredService<OrdersDbContext>();
    db.Database.EnsureCreated();//create db 
}
app.UseSwagger(); //enable swagger
app.UseSwaggerUI();// enable ui swagger
app.MapControllers(); //map controller
app.Run();//runn app

