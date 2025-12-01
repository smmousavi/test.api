using api.Jobs;

namespace api.Services;

public class ConsumerBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<ConsumerBackgroundService> _logger;
    private readonly TimeSpan _interval = TimeSpan.FromSeconds(2);

    public ConsumerBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<ConsumerBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Consumer Background Service is starting. Will execute every {Interval} seconds.", _interval.TotalSeconds);

        // Wait a bit for the application to fully start
        await Task.Delay(TimeSpan.FromSeconds(1), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using (var scope = _serviceProvider.CreateScope())
                {
                    var consumerJob = scope.ServiceProvider.GetRequiredService<RandomNumberConsumerJob>();
                    consumerJob.Execute();
                }
            }
            catch (OperationCanceledException)
            {
                // Expected when the service is stopping
                _logger.LogInformation("Consumer Background Service is stopping due to cancellation.");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred executing consumer job in background service. Will retry in {Interval} seconds.", _interval.TotalSeconds);
                // Continue running even if there's an error
            }

            try
            {
                await Task.Delay(_interval, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Consumer Background Service is stopping during delay.");
                break;
            }
        }

        _logger.LogInformation("Consumer Background Service has stopped.");
    }
}
