using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace api.Services;

public class RabbitMqService : IRabbitMqService, IDisposable
{
    private IConnection? _connection;
    private IChannel? _channel;
    private readonly IConfiguration _configuration;
    private readonly ILogger<RabbitMqService> _logger;
    private readonly ConnectionFactory _factory;

    public RabbitMqService(IConfiguration configuration, ILogger<RabbitMqService> logger)
    {
        _configuration = configuration;
        _logger = logger;
        
        _factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest"
        };
    }

    private async Task EnsureConnectionAsync()
    {
        if (_connection == null || !_connection.IsOpen)
        {
            try
            {
                _connection = await _factory.CreateConnectionAsync();
                _channel = await _connection.CreateChannelAsync();
                _logger.LogInformation("RabbitMQ connection established");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to establish RabbitMQ connection");
                throw;
            }
        }
    }

    public void PublishMessage(string queueName, string message)
    {
        try
        {
            EnsureConnectionAsync().GetAwaiter().GetResult();
            
            if (_channel == null)
            {
                throw new InvalidOperationException("RabbitMQ channel is not initialized");
            }

            _channel.QueueDeclareAsync(
                queue: queueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null).GetAwaiter().GetResult();

            var body = Encoding.UTF8.GetBytes(message);

            _channel.BasicPublishAsync(
                exchange: string.Empty,
                routingKey: queueName,
                body: body).GetAwaiter().GetResult();

            _logger.LogInformation($"Published message to queue '{queueName}': {message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error publishing message to queue '{queueName}'");
            throw;
        }
    }

    public string? ConsumeMessage(string queueName)
    {
        try
        {
            EnsureConnectionAsync().GetAwaiter().GetResult();
            
            if (_channel == null)
            {
                throw new InvalidOperationException("RabbitMQ channel is not initialized");
            }

            _channel.QueueDeclareAsync(
                queue: queueName,
                durable: false,
                exclusive: false,
                autoDelete: false,
                arguments: null).GetAwaiter().GetResult();

            var result = _channel.BasicGetAsync(queueName, autoAck: true).GetAwaiter().GetResult();

            if (result == null)
            {
                return null;
            }

            var message = Encoding.UTF8.GetString(result.Body.ToArray());
            _logger.LogInformation($"Consumed message from queue '{queueName}': {message}");
            
            return message;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, $"Error consuming message from queue '{queueName}'");
            throw;
        }
    }

    public void Dispose()
    {
        _channel?.Dispose();
        _connection?.Dispose();
    }
}
