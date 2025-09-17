using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Paltrack.Core.Messages;
using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;
using System.Text.Json;

namespace Paltrack.Infrastructure.Messaging;

public class RabbitMqConsumerHostedService : BackgroundService
{
    private readonly ILogger<RabbitMqConsumerHostedService> _logger;
    private readonly IConfiguration _configuration;
    private IConnection? _connection;
    private IModel? _channel;
    private readonly string _exchangeName;
    private readonly string _queueName;

    public RabbitMqConsumerHostedService(
        ILogger<RabbitMqConsumerHostedService> logger,
        IConfiguration configuration)
    {
        _logger = logger;
        _configuration = configuration;
        
        var rabbitMqConfig = configuration.GetSection("RabbitMQ");
        _exchangeName = rabbitMqConfig["ExchangeName"] ?? "paltrack.exchange";
        _queueName = rabbitMqConfig["QueueName"] ?? "paltrack.queue";
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        try
        {
            await InitializeRabbitMqAsync();
            
            if (_channel == null)
            {
                _logger.LogError("Failed to initialize RabbitMQ channel");
                return;
            }

            var consumer = new EventingBasicConsumer(_channel);
            consumer.Received += async (model, ea) =>
            {
                try
                {
                    var body = ea.Body.ToArray();
                    var message = Encoding.UTF8.GetString(body);
                    var messageType = ea.BasicProperties?.Type;

                    _logger.LogInformation("Received message of type: {MessageType}", messageType);

                    await ProcessMessageAsync(message, messageType);

                    _channel.BasicAck(deliveryTag: ea.DeliveryTag, multiple: false);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing message");
                    _channel.BasicNack(deliveryTag: ea.DeliveryTag, multiple: false, requeue: false);
                }
            };

            _channel.BasicConsume(queue: _queueName, autoAck: false, consumer: consumer);

            _logger.LogInformation("RabbitMQ consumer started successfully");

            while (!stoppingToken.IsCancellationRequested)
            {
                await Task.Delay(1000, stoppingToken);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in RabbitMQ consumer service");
        }
    }

    private async Task InitializeRabbitMqAsync()
    {
        try
        {
            var rabbitMqConfig = _configuration.GetSection("RabbitMQ");
            var factory = new ConnectionFactory()
            {
                HostName = rabbitMqConfig["HostName"] ?? "localhost",
                Port = int.Parse(rabbitMqConfig["Port"] ?? "5672"),
                UserName = rabbitMqConfig["UserName"] ?? "guest",
                Password = rabbitMqConfig["Password"] ?? "guest",
                VirtualHost = rabbitMqConfig["VirtualHost"] ?? "/"
            };

            _connection = factory.CreateConnection();
            _channel = _connection.CreateModel();

            _channel.ExchangeDeclare(exchange: _exchangeName, type: ExchangeType.Direct, durable: true);
            _channel.QueueDeclare(queue: _queueName, durable: true, exclusive: false, autoDelete: false, arguments: null);
            _channel.QueueBind(queue: _queueName, exchange: _exchangeName, routingKey: "");

            _channel.BasicQos(prefetchSize: 0, prefetchCount: 1, global: false);

            _logger.LogInformation("RabbitMQ consumer connection established successfully");
            await Task.CompletedTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to establish RabbitMQ consumer connection");
            throw;
        }
    }

    private async Task ProcessMessageAsync(string message, string? messageType)
    {
        try
        {
            switch (messageType)
            {
                case nameof(UserLoginMessage):
                    var loginMessage = JsonSerializer.Deserialize<UserLoginMessage>(message);
                    if (loginMessage != null)
                    {
                        await ProcessUserLoginMessageAsync(loginMessage);
                    }
                    break;

                default:
                    _logger.LogWarning("Unknown message type: {MessageType}", messageType);
                    break;
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message of type: {MessageType}", messageType);
            throw;
        }
    }

    private async Task ProcessUserLoginMessageAsync(UserLoginMessage message)
    {
        try
        {
            _logger.LogInformation("Processing user login message for user: {UserId} at {LoginTime}",
                message.UserId, message.LoginTime);

            // TODO: implement business logic for handling user login events

            await Task.Delay(100);

            _logger.LogInformation("User login message processed successfully for user: {UserId}", message.UserId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing user login message for user: {UserId}", message.UserId);
            throw;
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        _logger.LogInformation("RabbitMQ consumer service is stopping");
        
        try
        {
            _channel?.Close();
            _connection?.Close();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error stopping RabbitMQ consumer service");
        }

        await base.StopAsync(cancellationToken);
    }

    public override void Dispose()
    {
        try
        {
            _channel?.Dispose();
            _connection?.Dispose();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error disposing RabbitMQ consumer service");
        }

        base.Dispose();
    }
}

