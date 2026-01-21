using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using FluentAssertions;
using Microsoft.Extensions.Configuration;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Common.Security;

/// <summary>
/// Contains unit tests for the <see cref="JwtTokenGenerator"/> class.
/// </summary>
public class JwtTokenGeneratorTests
{
    private readonly IConfiguration _configuration;
    private readonly JwtTokenGenerator _tokenGenerator;

    public JwtTokenGeneratorTests()
    {
        _configuration = Substitute.For<IConfiguration>();
        _tokenGenerator = new JwtTokenGenerator(_configuration);
    }

    /// <summary>
    /// Tests that a valid JWT token is generated for a user with valid configuration.
    /// </summary>
    [Fact(DisplayName = "Given valid user and configuration When generating token Then returns valid JWT token")]
    public void GenerateToken_ValidUser_ReturnsValidToken()
    {
        // Given
        const string secretKey = "ThisIsAVeryLongSecretKeyForTestingPurposesOnly123456789";
        _configuration["Jwt:SecretKey"].Returns(secretKey);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Role = UserRole.Admin
        };

        // When
        var token = _tokenGenerator.GenerateToken(user);

        // Then
        token.Should().NotBeNullOrEmpty();
        token.Should().Contain(".");
        var parts = token.Split('.');
        parts.Should().HaveCount(3); // JWT has 3 parts: header.payload.signature
    }

    /// <summary>
    /// Tests that generating a token with a null secret key throws an ArgumentNullException.
    /// </summary>
    [Fact(DisplayName = "Given null secret key When generating token Then throws ArgumentNullException")]
    public void GenerateToken_NullSecretKey_ThrowsArgumentNullException()
    {
        // Given
        _configuration["Jwt:SecretKey"].Returns((string?)null);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Role = UserRole.Admin
        };

        // When
        var act = () => _tokenGenerator.GenerateToken(user);

        // Then
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("secretKey")
            .WithMessage("*JWT SecretKey is not configured*");
    }

    /// <summary>
    /// Tests that generating a token with an empty secret key throws an ArgumentNullException.
    /// </summary>
    [Fact(DisplayName = "Given empty secret key When generating token Then throws ArgumentNullException")]
    public void GenerateToken_EmptySecretKey_ThrowsArgumentNullException()
    {
        // Given
        _configuration["Jwt:SecretKey"].Returns(string.Empty);

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Role = UserRole.Admin
        };

        // When
        var act = () => _tokenGenerator.GenerateToken(user);

        // Then
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("secretKey");
    }

    /// <summary>
    /// Tests that generating a token with a whitespace secret key throws an ArgumentNullException.
    /// </summary>
    [Fact(DisplayName = "Given whitespace secret key When generating token Then throws ArgumentNullException")]
    public void GenerateToken_WhitespaceSecretKey_ThrowsArgumentNullException()
    {
        // Given
        _configuration["Jwt:SecretKey"].Returns("   ");

        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Role = UserRole.Admin
        };

        // When
        var act = () => _tokenGenerator.GenerateToken(user);

        // Then
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("secretKey");
    }

    /// <summary>
    /// Tests that tokens generated for different users are different.
    /// </summary>
    [Fact(DisplayName = "Given different users When generating tokens Then tokens are different")]
    public void GenerateToken_DifferentUsers_ReturnsDifferentTokens()
    {
        // Given
        const string secretKey = "ThisIsAVeryLongSecretKeyForTestingPurposesOnly123456789";
        _configuration["Jwt:SecretKey"].Returns(secretKey);

        var user1 = new User { Id = Guid.NewGuid(), Username = "user1", Role = UserRole.Customer };
        var user2 = new User { Id = Guid.NewGuid(), Username = "user2", Role = UserRole.Admin };

        // When
        var token1 = _tokenGenerator.GenerateToken(user1);
        var token2 = _tokenGenerator.GenerateToken(user2);

        // Then
        token1.Should().NotBe(token2);
    }
}