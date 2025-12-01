namespace api.Services;

public interface IRabbitMqService
{
    void PublishMessage(string queueName, string message);
    string? ConsumeMessage(string queueName);
}
