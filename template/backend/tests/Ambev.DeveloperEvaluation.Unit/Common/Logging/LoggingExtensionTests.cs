using Ambev.DeveloperEvaluation.Common.Logging;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Serilog;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Logging;

/// <summary>
/// Contains unit tests for the <see cref="LoggingExtension"/> class.
/// </summary>
public class LoggingExtensionTests : IDisposable
{
    public void Dispose()
    {
        Log.CloseAndFlush();
    }

    [Fact(DisplayName = "Given WebApplicationBuilder When adding default logging Then configures Serilog")]
    public void AddDefaultLogging_WebApplicationBuilder_ConfiguresSerilog()
    {
        // Given
        var builder = WebApplication.CreateBuilder();

        // When
        builder.AddDefaultLogging();

        // Then
        builder.Services.Should().Contain(s => s.ServiceType == typeof(ILoggerFactory));
        Log.Logger.Should().NotBeNull();
    }

    [Fact(DisplayName = "Given configured app When using default logging Then logs information")]
    public void UseDefaultLogging_ConfiguredApp_LogsInformation()
    {
        // Given
        var builder = WebApplication.CreateBuilder();
        builder.AddDefaultLogging();
        var app = builder.Build();

        // When
        app.UseDefaultLogging();

        // Then - Should not throw and logger should be available
        var logger = app.Services.GetRequiredService<ILogger<LoggingExtensionTests>>();
        logger.Should().NotBeNull();
    }
}
