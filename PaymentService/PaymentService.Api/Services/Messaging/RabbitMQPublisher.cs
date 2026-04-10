using RabbitMQ.Client;
using System.Text;

namespace PaymentService.Api.Services.Messaging;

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

        using var connection = factory.CreateConnection();
        using var channel = connection.CreateModel();

        channel.QueueDeclare(
            queue: _queueName,
            durable: true,
            exclusive: false,
            autoDelete: false,
            arguments: null
        );

        var body = Encoding.UTF8.GetBytes(message);

        channel.BasicPublish(
            exchange: "",
            routingKey: _queueName,
            basicProperties: null,
            body: body
        );
    }
}