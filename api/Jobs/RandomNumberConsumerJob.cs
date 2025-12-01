using api.Services;

namespace api.Jobs;

public class RandomNumberConsumerJob
{
    private readonly IRabbitMqService _rabbitMqService;
    private readonly ILogger<RandomNumberConsumerJob> _logger;
    private const string QueueName = "random-numbers";

    public RandomNumberConsumerJob(IRabbitMqService rabbitMqService, ILogger<RandomNumberConsumerJob> logger)
    {
        _rabbitMqService = rabbitMqService;
        _logger = logger;
    }

    public void Execute()
    {
        try
        {
            var message = _rabbitMqService.ConsumeMessage(QueueName);
            
            if (message != null)
            {
                _logger.LogInformation($"Consumer job executed. Received random numbers: {message}");
                
                // Process the numbers (example: calculate sum)
                var numbers = message.Split(", ").Select(int.Parse).ToArray();
                var sum = numbers.Sum();
                var average = numbers.Average();
                
                _logger.LogInformation($"Processing complete - Count: {numbers.Length}, Sum: {sum}, Average: {average:F2}");
            }
            else
            {
                _logger.LogInformation("Consumer job executed. No messages in queue.");
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing consumer job");
            throw;
        }
    }
}
