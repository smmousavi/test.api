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

            var randomNumber = random.Next(1, 1000);

            string message = randomNumber.ToString();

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
