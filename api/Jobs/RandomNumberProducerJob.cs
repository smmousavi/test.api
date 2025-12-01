using api.Services;

namespace api.Jobs;

public class RandomNumberProducerJob
{
    private readonly IRabbitMqService _rabbitMqService;
    private readonly ILogger<RandomNumberProducerJob> _logger;
    private const string QueueName = "random-numbers";

    public RandomNumberProducerJob(IRabbitMqService rabbitMqService, ILogger<RandomNumberProducerJob> logger)
    {
        _rabbitMqService = rabbitMqService;
        _logger = logger;
    }

    public void Execute()
    {
        try
        {
            var random = new Random();
            var randomNumbers = new List<int>();

            // Generate 5 random numbers
            for (int i = 0; i < 5; i++)
            {
                randomNumbers.Add(random.Next(1, 101));
            }

            var message = string.Join(", ", randomNumbers);
            
            _rabbitMqService.PublishMessage(QueueName, message);
            
            _logger.LogInformation($"Producer job executed. Generated random numbers: {message}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error executing producer job");
            throw;
        }
    }
}
