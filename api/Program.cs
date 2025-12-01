using api.Jobs;
using api.Services;
using Hangfire;
using Hangfire.MemoryStorage;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

// Add distributed cache
// Use Redis if configured, otherwise use in-memory cache
var redisConnection = builder.Configuration.GetConnectionString("Redis");
if (!string.IsNullOrEmpty(redisConnection))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnection;
        options.InstanceName = "api_";
    });
}
else
{
    // Fallback to memory cache if Redis not configured
    builder.Services.AddDistributedMemoryCache();
}

// Register tagged cache service
builder.Services.AddSingleton<ITaggedCacheService, TaggedCacheService>();

// Register RabbitMQ service
builder.Services.AddSingleton<IRabbitMqService, RabbitMqService>();

//// Register Hangfire jobs
builder.Services.AddTransient<RandomNumberProducerJob>();
builder.Services.AddTransient<RandomNumberConsumerJob>();

//// Register consumer background service (runs every 2 seconds)
builder.Services.AddHostedService<ConsumerBackgroundService>();

//// Add Hangfire services
builder.Services.AddHangfire(configuration => configuration
    .SetDataCompatibilityLevel(CompatibilityLevel.Version_180)
    .UseSimpleAssemblyNameTypeSerializer()
    .UseRecommendedSerializerSettings()
    .UseMemoryStorage());

// Add the processing server as IHostedService
builder.Services.AddHangfireServer();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseAuthorization();

app.MapControllers();

// Configure Hangfire Dashboard
app.UseHangfireDashboard("/hangfire");

// Schedule recurring jobs
//RecurringJob.AddOrUpdate<RandomNumberProducerJob>(
//    "produce-random-numbers",
//    job => job.Execute(),
//    "*/2 * * * *"); // Every 2 minutes

// Consumer job now runs automatically via ConsumerBackgroundService every 2 seconds

app.Run();
