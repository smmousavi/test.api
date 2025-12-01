using RabbitMQ.Client;
using RabbitMQ.Client.Events;
using System.Text;

namespace api.Services;

public class RabbitMqService : IRabbitMqService, IDisposable
{
    private readonly IConnection _connection;
    private readonly IChannel _channel;
    private readonly ILogger<RabbitMqService> _logger;

    public RabbitMqService(IConfiguration configuration, ILogger<RabbitMqService> logger)
    {
        _logger = logger;
        
        var factory = new ConnectionFactory
        {
            HostName = configuration["RabbitMQ:HostName"] ?? "localhost",
            Port = int.Parse(configuration["RabbitMQ:Port"] ?? "5672"),
            UserName = configuration["RabbitMQ:UserName"] ?? "guest",
            Password = configuration["RabbitMQ:Password"] ?? "guest"
        };

        _connection = factory.CreateConnectionAsync().GetAwaiter().GetResult();
        _channel = _connection.CreateChannelAsync().GetAwaiter().GetResult();
        
        _logger.LogInformation("RabbitMQ connection established");
    }

    public void PublishMessage(string queueName, string message)
    {
        try
        {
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
