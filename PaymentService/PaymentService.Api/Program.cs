using Microsoft.EntityFrameworkCore;
using PaymentService.Api.Data;
using PaymentService.Api.Services.Messaging;


//app builder
var builder = WebApplication.CreateBuilder(args);


//DbContext with SQLite database
builder.Services.AddDbContext<PaymentsDbContext>(options =>
    options.UseSqlite("Data Source=Data/Payments.db"));

builder.Services.AddControllers();//adding controller
builder.Services.AddEndpointsApiExplorer();//endpoint swagger
builder.Services.AddSwaggerGen();//add swagger
builder.Services.AddHttpClient<IOrderClient, OrderClient>(client =>
{
    client.BaseAddress = new Uri("http://orderservice:8080/");
});
builder.Services.AddHostedService<RabbitMQConsumerService>();
var app = builder.Build();

// check db is created
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<PaymentsDbContext>();
    db.Database.EnsureCreated();
}
app.UseSwagger();// enable swagger
app.UseSwaggerUI();//enable swagger ui

app.MapControllers();//map controller routes
app.Run();//start

