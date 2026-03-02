using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using redis_clone.Domain.Cache;

// Create DI container
var services = new ServiceCollection();

// Register logging
services.AddLogging(configure =>
{
    configure.AddConsole();
    configure.SetMinimumLevel(LogLevel.Information);
});

// Register cache stats as singleton (Story 2.2)
services.AddSingleton<CacheStats>();

// Register cache core as singleton (AC-4)
services.AddSingleton<CacheCore>();

// Build service provider
var serviceProvider = services.BuildServiceProvider();

// Get logger for application
var logger = serviceProvider.GetRequiredService<ILogger<Program>>();

// Application initialization
logger.LogInformation("redis-clone initialized");


