using RabbitMQ.Client;
using System.Text;

namespace OrderService.Api.Services.Messaging;

public class RabbitMQPublisher
{
    private readonly string _hostName;
    private readonly string _queueName;

    public RabbitMQPublisher(string hostName, string queueName)
    {
        _hostName = hostName;
        _queueName = queueName;
    }

    public void Publish(string message)
    {
        var factory = new ConnectionFactory
        {
            HostName = _hostName,
            Port = 5672,
            UserName = "guest",
            Password = "guest"
        };

        Console.WriteLine($"Connecting to RabbitMQ host: {_hostName}");
        using var connection = factory.CreateConnection();
        Console.WriteLine($"Publishing to queue: {_queueName}");
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var body = Encoding.UTF8.GetBytes(message);

        var properties = channel.CreateBasicProperties();
        properties.Persistent = true;

        channel.BasicPublish(
            exchange: "",
            routingKey: _queueName,
            basicProperties: properties,
            body: body
        );

        Console.WriteLine($"Message published to queue: {_queueName}");
    }
}