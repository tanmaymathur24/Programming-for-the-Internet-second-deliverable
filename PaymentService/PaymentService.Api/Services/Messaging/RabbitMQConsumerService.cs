using Microsoft.Extensions.Hosting;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using PaymentService.Api.Data;
using PaymentService.Api.Models;

namespace PaymentService.Api.Services.Messaging;

public class RabbitMQConsumerService : BackgroundService
{
    private readonly RabbitMQPublisher _publisher =
        new RabbitMQPublisher("rabbitmq", "processed-orders-queue");

    private readonly PaymentsDbContext _db; // ✅ MATCH YOUR NAME

    public RabbitMQConsumerService(PaymentsDbContext db) // ✅ MATCH YOUR NAME
    {
        _db = db;
    }

    protected override Task ExecuteAsync(CancellationToken stoppingToken)
    {
        Task.Run(() =>
        {
            Console.WriteLine("PaymentService RabbitMQ Consumer Started...");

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
                queue: "orders-queue",
                durable: true,
                exclusive: false,
                autoDelete: false,
                arguments: null
            );

            Console.WriteLine("Waiting for order messages...");

            var consumer = new EventingBasicConsumer(channel);

            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);

                    Console.WriteLine($"Order Received: {message}");

                    var json = JsonNode.Parse(message);

                    if (json == null)
                    {
                        Console.WriteLine("Invalid JSON message");
                        return;
                    }

                    // ✅ Extract values
                    int orderId = json["Id"]!.GetValue<int>();
                    decimal amount = json["Total"]!.GetValue<decimal>();

                    Console.WriteLine($"Processing payment for Order {orderId}");

                    // ✅ Save to DB
                    var payment = new Payment
                    {
                        OrderId = orderId,
                        Amount = amount,
                        PaymentMethod = "CreditCard",
                        Status = "Success"
                    };

                    _db.Payments.Add(payment);
                    await _db.SaveChangesAsync();

                    Console.WriteLine($"Payment saved: OrderId={orderId}");

                    // ✅ Update message
                    json["Status"] = "Processed";
                    json["PaymentStatus"] = payment.Status;
                    json["EventType"] = "OrderProcessed";
                    json["ProcessedAt"] = DateTime.UtcNow.ToString("o");

                    var processedMessage = json.ToJsonString();

                    _publisher.Publish(processedMessage);

                    Console.WriteLine("OrderProcessed event published.");

                    channel.BasicAck(
                        deliveryTag: ea.DeliveryTag,
                        multiple: false
                    );
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error processing message: {ex.Message}");
                }
            };

            channel.BasicConsume(
                queue: "orders-queue",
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