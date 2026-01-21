using Ambev.DeveloperEvaluation.Common.HealthChecks;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Diagnostics.HealthChecks;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Text;
using System.Text.Json;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.HealthChecks;

/// <summary>
/// Contains unit tests for the <see cref="HealthChecksExtension"/> class.
/// </summary>
public class HealthChecksExtensionTests : IDisposable
{
    private WebApplication? _app;

    public void Dispose()
    {
        _app?.DisposeAsync().AsTask().Wait();
    }

    [Fact(DisplayName = "Given WebApplicationBuilder When adding health checks Then registers health check services")]
    public void AddBasicHealthChecks_WebApplicationBuilder_RegistersHealthCheckServices()
    {
        // Given
        var builder = WebApplication.CreateBuilder();

        // When
        builder.AddBasicHealthChecks();

        // Then
        var serviceProvider = builder.Services.BuildServiceProvider();
        var healthCheckService = serviceProvider.GetService<HealthCheckService>();
        healthCheckService.Should().NotBeNull();
    }

    [Fact(DisplayName = "Given configured app When using health checks Then configures endpoints")]
    public void UseBasicHealthChecks_ConfiguredApp_ConfiguresEndpoints()
    {
        // Given
        var builder = WebApplication.CreateBuilder();
        builder.AddBasicHealthChecks();
        builder.Services.AddLogging();
        
        _app = builder.Build();

        // When
        _app.UseBasicHealthChecks();

        // Then - Should not throw and logger should be available
        var logger = _app.Services.GetRequiredService<ILogger<HealthCheckService>>();
        logger.Should().NotBeNull();
    }
}
