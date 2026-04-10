using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json.Nodes;
using ProductService.Api.Data;
using ProductService.Api.Models;

namespace ProductService.Api.Services.Messaging;

public class RabbitMQConsumerService : BackgroundService
{
    private readonly RabbitMQPublisher _publisher =
        new RabbitMQPublisher("rabbitmq", "stock-updated-queue");

    private readonly ProductDbContext _db;

    public RabbitMQConsumerService(ProductDbContext db)
    {
        _db = db;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Task.Run(() =>
        {
            Console.WriteLine("ProductService RabbitMQ Consumer Started...");

            var factory = new ConnectionFactory
            {
                HostName = "rabbitmq",
                Port = 5672,
                UserName = "guest",
                Password = "guest"
            };

            var connection = factory.CreateConnection();
            var channel = connection.CreateModel();

            channel.QueueDeclare(
                queue: "processed-orders-queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            Console.WriteLine("Waiting for processed orders...");

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var message = Encoding.UTF8.GetString(ea.Body.ToArray());

                    Console.WriteLine($"OrderProcessed received: {message}");

                    var json = JsonNode.Parse(message);

                    if (json == null)
                    {
                        Console.WriteLine("Invalid JSON");
                        return;
                    }

                    // ✅ Extract data (IMPORTANT: match casing!)
                    int productId = json["ProductId"]!.GetValue<int>();
                    int quantity = json["Quantity"]!.GetValue<int>();

                    Console.WriteLine($"Updating stock for Product {productId}");

                    var product = await _db.Products.FindAsync(productId);

                    if (product == null)
                    {
                        Console.WriteLine("Product not found");
                        return;
                    }

                    // ✅ Reduce stock
                    product.Stock -= quantity;

                    await _db.SaveChangesAsync();

                    Console.WriteLine($"Stock updated: ProductId={productId}");

                    // ✅ publish next event
                    json["EventType"] = "StockUpdated";
                    json["UpdatedAt"] = DateTime.UtcNow.ToString("o");

                    var updatedMessage = json.ToJsonString();

                    _publisher.Publish(updatedMessage);

                    Console.WriteLine("StockUpdated event published.");

                    channel.BasicAck(ea.DeliveryTag, false);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            };

            channel.BasicConsume(
                queue: "processed-orders-queue",
                autoAck: false,
                consumer: consumer
            );

            while (!stoppingToken.IsCancellationRequested)
            {
                Thread.Sleep(1000);
            }

        }, stoppingToken);

        return Task.CompletedTask;
    }
}