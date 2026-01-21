using Ambev.DeveloperEvaluation.Common.Security;
using FluentAssertions;
using Microsoft.AspNetCore.Authentication;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Security;

/// <summary>
/// Contains unit tests for the <see cref="AuthenticationExtension"/> class.
/// </summary>
public class AuthenticationExtensionTests
{
    [Fact(DisplayName = "Given valid configuration When adding JWT authentication Then registers authentication services")]
    public void AddJwtAuthentication_ValidConfiguration_RegistersAuthenticationServices()
    {
        // Given
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jwt:SecretKey", "ThisIsAVeryLongSecretKeyForTestingPurposes123456789" }
            }!)
            .Build();

        // Add IConfiguration to service collection (required by JwtTokenGenerator)
        services.AddSingleton<IConfiguration>(configuration);

        // When
        services.AddJwtAuthentication(configuration);

        // Then
        var serviceProvider = services.BuildServiceProvider();
        var authenticationService = serviceProvider.GetService<IAuthenticationService>();
        authenticationService.Should().NotBeNull();

        var jwtTokenGenerator = serviceProvider.GetService<IJwtTokenGenerator>();
        jwtTokenGenerator.Should().NotBeNull();
    }

    [Fact(DisplayName = "Given null secret key When adding JWT authentication Then throws ArgumentException")]
    public void AddJwtAuthentication_NullSecretKey_ThrowsArgumentException()
    {
        // Given
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jwt:SecretKey", null! }
            }!)
            .Build();

        // When
        var act = () => services.AddJwtAuthentication(configuration);

        // Then
        act.Should().Throw<ArgumentException>();
    }

    [Fact(DisplayName = "Given empty secret key When adding JWT authentication Then throws ArgumentException")]
    public void AddJwtAuthentication_EmptySecretKey_ThrowsArgumentException()
    {
        // Given
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jwt:SecretKey", string.Empty }
            }!)
            .Build();

        // When
        var act = () => services.AddJwtAuthentication(configuration);

        // Then
        act.Should().Throw<ArgumentException>();
    }

    [Fact(DisplayName = "Given valid configuration When adding JWT authentication Then returns service collection")]
    public void AddJwtAuthentication_ValidConfiguration_ReturnsServiceCollection()
    {
        // Given
        var services = new ServiceCollection();
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                { "Jwt:SecretKey", "ThisIsAVeryLongSecretKeyForTestingPurposes123456789" }
            }!)
            .Build();

        // Add IConfiguration to service collection
        services.AddSingleton<IConfiguration>(configuration);

        // When
        var result = services.AddJwtAuthentication(configuration);

        // Then
        result.Should().BeSameAs(services);
    }
}
