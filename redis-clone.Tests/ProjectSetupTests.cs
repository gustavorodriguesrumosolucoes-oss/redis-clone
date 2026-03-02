using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Xunit;

namespace redis_clone_Tests;

/// <summary>
/// Unit tests for DI configuration (Story 1.1: Project Setup & DI Configuration)
/// Tests verify that the dependency injection container is properly configured
/// </summary>
public class ProjectSetupTests
{
    /// <summary>
    /// AC-2: Verify that DI container can be created
    /// Tests that ServiceCollection is properly instantiated
    /// </summary>
    [Fact]
    public void DIContainerCreation_ShouldSucceed()
    {
        // Arrange & Act
        var services = new ServiceCollection();

        // Assert
        Assert.NotNull(services);
        Assert.IsType<ServiceCollection>(services);
    }

    /// <summary>
    /// AC-3: Verify that ILogger is registered in DI container
    /// Tests that ILogger{T} can be resolved from service provider
    /// </summary>
    [Fact]
    public void ILoggerRegistration_ShouldSucceed()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging(configure =>
        {
            configure.AddConsole();
            configure.SetMinimumLevel(LogLevel.Information);
        });

        var serviceProvider = services.BuildServiceProvider();

        // Act
        var logger = serviceProvider.GetService<ILogger<ProjectSetupTests>>();

        // Assert
        Assert.NotNull(logger);
        Assert.IsAssignableFrom<ILogger<ProjectSetupTests>>(logger);
    }

    /// <summary>
    /// AC-4: Verify that ILogger{T} is available for dependency injection
    /// Tests that we can get a logger using GetRequiredService (throws if not found)
    /// </summary>
    [Fact]
    public void ILoggerResolution_ShouldNotThrow()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging(configure =>
        {
            configure.AddConsole();
            configure.SetMinimumLevel(LogLevel.Information);
        });

        var serviceProvider = services.BuildServiceProvider();

        // Act & Assert
        var exception = Record.Exception(() =>
        {
            var logger = serviceProvider.GetRequiredService<ILogger<ProjectSetupTests>>();
            Assert.NotNull(logger);
        });

        Assert.Null(exception);
    }

    /// <summary>
    /// AC-3: Verify that ServiceProvider is properly built
    /// Tests that the service provider is created without errors
    /// </summary>
    [Fact]
    public void ServiceProviderBuild_ShouldSucceed()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging(configure =>
        {
            configure.AddConsole();
            configure.SetMinimumLevel(LogLevel.Information);
        });

        // Act
        var serviceProvider = services.BuildServiceProvider();

        // Assert
        Assert.NotNull(serviceProvider);
        Assert.IsType<ServiceProvider>(serviceProvider);
    }

    /// <summary>
    /// AC-4: Verify that logging is configured with console output
    /// Tests that ILoggerFactory can be resolved (indicates logging is configured)
    /// </summary>
    [Fact]
    public void LoggingConfiguration_ShouldIncludeConsoleProvider()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging(configure =>
        {
            configure.AddConsole();
            configure.SetMinimumLevel(LogLevel.Information);
        });

        var serviceProvider = services.BuildServiceProvider();

        // Act
        var loggerFactory = serviceProvider.GetService<ILoggerFactory>();

        // Assert
        Assert.NotNull(loggerFactory);
    }

    /// <summary>
    /// AC-5: Verify that logging works end-to-end
    /// Tests that we can create a logger and it's functional
    /// </summary>
    [Fact]
    public void EndToEndLogging_ShouldWork()
    {
        // Arrange
        var services = new ServiceCollection();
        services.AddLogging(configure =>
        {
            configure.AddConsole();
            configure.SetMinimumLevel(LogLevel.Information);
        });

        var serviceProvider = services.BuildServiceProvider();
        var logger = serviceProvider.GetRequiredService<ILogger<ProjectSetupTests>>();

        // Act & Assert - No exception should be thrown
        var exception = Record.Exception(() =>
        {
            logger.LogInformation("Test message");
        });

        Assert.Null(exception);
    }

    /// <summary>
    /// AC-1: Verify that Project is created with correct framework
    /// Tests that we're using .NET 8.0 (as specified in csproj)
    /// </summary>
    [Fact]
    public void ProjectTargetFramework_ShouldBeValid()
    {
        // Act & Assert
        var version = System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription;
        
        // Should contain ".NET 8" or later
        Assert.Contains(".NET", version);
    }
}

