# RabbitMQ and Hangfire Integration

This project includes RabbitMQ messaging and Hangfire background job processing.

## Features

### RabbitMQ Service
- **RabbitMqService**: Handles publishing and consuming messages from RabbitMQ queues

### Hangfire Jobs

1. **RandomNumberProducerJob**: 
   - Runs every 2 minutes (configurable)
   - Generates 5 random numbers (1-100)
   - Publishes them to the `random-numbers` queue

2. **RandomNumberConsumerJob**: 
   - Runs every 1 minute (configurable)
   - Consumes messages from the `random-numbers` queue
   - Processes the numbers (calculates sum and average)
   - Logs the results

## Configuration

### appsettings.json

```json
{
  "RabbitMQ": {
    "HostName": "localhost",
    "Port": "5672",
    "UserName": "guest",
    "Password": "guest"
  }
}
```

Update these settings based on your RabbitMQ server configuration.

## Setup RabbitMQ

### Using Docker

```bash
docker run -d --name rabbitmq -p 5672:5672 -p 15672:15672 rabbitmq:3-management
```

Access RabbitMQ Management UI at: http://localhost:15672
- Username: guest
- Password: guest

## Hangfire Dashboard

Access the Hangfire dashboard to monitor and manage jobs:
- URL: http://localhost:<port>/hangfire

From the dashboard you can:
- View recurring jobs
- Monitor job execution history
- Manually trigger jobs
- View failed jobs and retry them

## API Endpoints

### Manual Job Triggers

- **POST /api/jobs/produce**: Manually trigger the producer job
- **POST /api/jobs/consume**: Manually trigger the consumer job
- **GET /api/jobs/dashboard**: Get the Hangfire dashboard URL

## Job Schedules

Jobs use cron expressions for scheduling:
- Producer: `*/2 * * * *` (every 2 minutes)
- Consumer: `*/1 * * * *` (every 1 minute)

To modify schedules, update the cron expressions in `Program.cs`:

```csharp
RecurringJob.AddOrUpdate<RandomNumberProducerJob>(
    "produce-random-numbers",
    job => job.Execute(),
    "*/2 * * * *"); // Modify this cron expression
```

## Cron Expression Guide

- `*/1 * * * *` - Every minute
- `*/5 * * * *` - Every 5 minutes
- `0 * * * *` - Every hour
- `0 0 * * *` - Daily at midnight
- `0 9 * * MON` - Every Monday at 9 AM

## Monitoring

Check the application logs to see job execution:
- Producer logs: Random numbers generated and published
- Consumer logs: Messages received and processed statistics

## Notes

- The project uses **Hangfire.MemoryStorage** for development. For production, consider using a persistent storage like SQL Server or Redis.
- Jobs are configured with dependency injection, making them testable and maintainable.
- RabbitMQ service is registered as a singleton to reuse the connection.
