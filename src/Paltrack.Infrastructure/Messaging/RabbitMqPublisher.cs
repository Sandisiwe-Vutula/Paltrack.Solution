using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Paltrack.Core.Interfaces;
using RabbitMQ.Client;
using System.Text;
using System.Text.Json;

namespace Paltrack.Infrastructure.Messaging;

public class RabbitMqPublisher : IMessagePublisher, IDisposable
{
    private readonly IConnection _connection;
    private readonly IModel _channel;
    private readonly ILogger<RabbitMqPublisher> _logger;
    private readonly string _exchangeName;
    private readonly string _queueName;

    public RabbitMqPublisher(IConfiguration configuration, ILogger<RabbitMqPublisher> logger)
    {
        _logger = logger;
        
        var rabbitMqConfig = configuration.GetSection("RabbitMQ");
        _exchangeName = rabbitMqConfig["ExchangeName"] ?? "paltrack.exchange";
        _queueName = rabbitMqConfig["QueueName"] ?? "paltrack.queue";

        var factory = new ConnectionFactory()
        {
            HostName = rabbitMqConfig["HostName"] ?? "localhost",
            Port = int.Parse(rabbitMqConfig["Port"] ?? "5672"),
            UserName = rabbitMqConfig["UserName"] ?? "guest",
            Password = rabbitMqConfig["Password"] ?? "guest",
            VirtualHost = rabbitMqConfig["VirtualHost"] ?? "/"
        };

        try
        {
            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Direct, durable: true);
            _channel.QueueDeclare(queue: _queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
            _channel.QueueBind(queue: _queueName, exchange: _exchangeName, routingKey: "");

            _logger.LogInformation("RabbitMQ connection established successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to establish RabbitMQ connection");
            throw;
        }
    }

    public async Task PublishAsync<T>(T message, string routingKey = "") where T : class
    {
        await PublishAsync(message, _exchangeName, routingKey);
    }

    public async Task PublishAsync<T>(T message, string exchange, string routingKey = "") where T : class
    {
        try
        {
            var messageBody = JsonSerializer.Serialize(message);
            var body = Encoding.UTF8.GetBytes(messageBody);

            var properties = _channel.CreateBasicProperties();
            properties.Persistent = true;
            properties.MessageId = Guid.NewGuid().ToString();
            properties.Timestamp = new AmqpTimestamp(DateTimeOffset.UtcNow.ToUnixTimeSeconds());
            properties.Type = typeof(T).Name;

            _channel.BasicPublish(
                exchange: exchange,
                routingKey: routingKey,
                basicProperties: properties,
                body: body);

            _logger.LogInformation("Message published: {MessageType} to exchange: {Exchange} with routing key: {RoutingKey}",
                typeof(T).Name, exchange, routingKey);

            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to publish message: {MessageType}", typeof(T).Name);
            throw;
        }
    }

    public void Dispose()
    {
        try
        {
            _channel?.Close();
            _channel?.Dispose();
            _connection?.Close();
            _connection?.Dispose();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disposing RabbitMQ connection");
        }
    }
}

