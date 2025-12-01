# Docker Setup Guide

This project includes Docker Compose configurations to run RabbitMQ, Redis, and the API application.

## Prerequisites

- [Docker Desktop](https://www.docker.com/products/docker-desktop) installed and running
- .NET 9 SDK (for local development)

## Quick Start

### Option 1: Run Infrastructure Only (Recommended for Development)

Use this when you want to run your API from Visual Studio/VS Code while having RabbitMQ and Redis in Docker:

```bash
docker-compose -f docker-compose.dev.yml up -d
```

Then run your API from Visual Studio or using:
```bash
cd api
dotnet run
```

**Access Points:**
- API: http://localhost:5000 (or your configured port)
- RabbitMQ Management UI: http://localhost:15672 (guest/guest)
- Redis: localhost:6379
- Hangfire Dashboard: http://localhost:5000/hangfire

### Option 2: Run Everything in Docker

Use this to run the entire stack (API + RabbitMQ + Redis) in Docker:

```bash
docker-compose up -d
```

**Access Points:**
- API: http://localhost:8080
- RabbitMQ Management UI: http://localhost:15672 (guest/guest)
- Redis: localhost:6379
- Hangfire Dashboard: http://localhost:8080/hangfire

## Docker Commands

### Start Services
```bash
# Development (RabbitMQ + Redis only)
docker-compose -f docker-compose.dev.yml up -d

# Full stack (API + RabbitMQ + Redis)
docker-compose up -d
```

### Stop Services
```bash
# Development
docker-compose -f docker-compose.dev.yml down

# Full stack
docker-compose down
```

### Stop and Remove Volumes (Clean Start)
```bash
# Development
docker-compose -f docker-compose.dev.yml down -v

# Full stack
docker-compose down -v
```

### View Logs
```bash
# All services
docker-compose logs -f

# Specific service
docker-compose logs -f rabbitmq
docker-compose logs -f redis
docker-compose logs -f api
```

### Rebuild API Container
```bash
docker-compose build api
docker-compose up -d api
```

## Service Details

### RabbitMQ
- **AMQP Port:** 5672
- **Management UI:** http://localhost:15672
- **Credentials:** guest/guest
- **Data:** Persisted in `rabbitmq_data` volume

### Redis
- **Port:** 6379
- **Data:** Persisted in `redis_data` volume
- **Persistence:** AOF (Append Only File) enabled

### API
- **HTTP Port:** 8080
- **Environment:** Development
- **Features:**
  - OpenAPI/Swagger via Scalar
  - Hangfire Dashboard at `/hangfire`
  - Distributed caching with Redis
  - Background jobs with RabbitMQ

## Configuration

### Environment Variables

The API service uses the following environment variables (configured in `docker-compose.yml`):

```yaml
ASPNETCORE_ENVIRONMENT: Development
ASPNETCORE_URLS: http://+:8080
ConnectionStrings__Redis: redis:6379
RabbitMQ__HostName: rabbitmq
RabbitMQ__Port: 5672
RabbitMQ__UserName: guest
RabbitMQ__Password: guest
```

### Local Development Configuration

When running the API locally (outside Docker), the settings from `appsettings.json` are used:
- Redis: `localhost:6379`
- RabbitMQ: `localhost:5672`

## Troubleshooting

### Services not starting
1. Ensure Docker Desktop is running
2. Check if ports are already in use:
   ```bash
   netstat -ano | findstr :5672
   netstat -ano | findstr :6379
   netstat -ano | findstr :8080
   ```

### Connection issues from local API to Docker services
- Ensure you're using `localhost` for RabbitMQ and Redis connections (not `rabbitmq` or `redis`)
- The `docker-compose.dev.yml` exposes ports to your host machine

### Reset everything
```bash
docker-compose down -v
docker-compose -f docker-compose.dev.yml down -v
docker system prune -a
```

### Check service health
```bash
docker-compose ps
```

## Background Jobs

The API includes two Hangfire recurring jobs:
- **Producer Job:** Runs every 2 minutes, publishes random numbers to RabbitMQ
- **Consumer Job:** Runs every 1 minute, consumes messages from RabbitMQ

Monitor these jobs at the Hangfire Dashboard.

## Network Architecture

When running the full stack, all services communicate over a dedicated Docker network (`test-api-network`). The API waits for RabbitMQ and Redis to be healthy before starting.

## Production Considerations

For production deployment:
1. Update credentials in environment variables (don't use default guest/guest)
2. Configure SSL/TLS for RabbitMQ and Redis
3. Consider using managed services (e.g., Azure Cache for Redis, Azure Service Bus)
4. Implement proper secret management (Azure Key Vault, etc.)
5. Configure resource limits in docker-compose.yml
