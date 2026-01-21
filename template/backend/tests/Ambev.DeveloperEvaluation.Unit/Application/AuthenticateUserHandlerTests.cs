using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using Ambev.DeveloperEvaluation.Common.Security;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="AuthenticateUserHandler"/> class.
/// </summary>
public class AuthenticateUserHandlerTests
{
    private readonly IUserRepository _userRepository;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;
    private readonly AuthenticateUserHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="AuthenticateUserHandlerTests"/> class.
    /// Sets up the test dependencies.
    /// </summary>
    public AuthenticateUserHandlerTests()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _jwtTokenGenerator = Substitute.For<IJwtTokenGenerator>();
        _handler = new AuthenticateUserHandler(_userRepository, _passwordHasher, _jwtTokenGenerator);
    }

    /// <summary>
    /// Tests that a valid authentication request returns a JWT token.
    /// </summary>
    [Fact(DisplayName = "Given valid credentials When authenticating Then returns JWT token")]
    public async Task Handle_ValidCredentials_ReturnsJwtToken()
    {
        // Given
        var email = "user@example.com";
        var password = "Test@123";
        var command = new AuthenticateUserCommand
        {
            Email = email,
            Password = password
        };

        var user = UserTestData.GenerateValidUser();
        user.Email = email;
        user.Password = "hashedPassword";
        user.Status = UserStatus.Active;

        var expectedToken = "jwt.token.here";
        var expectedResult = new AuthenticateUserResult
        {
            Token = expectedToken,
            Email = user.Email,
            Name = user.Username,
            Role = user.Role.ToString()
        };

        _userRepository.GetByEmailAsync(email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(password, user.Password)
            .Returns(true);
        _jwtTokenGenerator.GenerateToken(user)
            .Returns(expectedToken);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.Token.Should().Be(expectedToken);
        result.Email.Should().Be(user.Email);
        result.Name.Should().Be(user.Username);
        result.Role.Should().Be(user.Role.ToString());
        await _userRepository.Received(1).GetByEmailAsync(email, Arg.Any<CancellationToken>());
        _passwordHasher.Received(1).VerifyPassword(password, user.Password);
        _jwtTokenGenerator.Received(1).GenerateToken(user);
    }

    /// <summary>
    /// Tests that authentication with invalid email throws UnauthorizedAccessException.
    /// </summary>
    [Fact(DisplayName = "Given invalid email When authenticating Then throws UnauthorizedAccessException")]
    public async Task Handle_InvalidEmail_ThrowsUnauthorizedAccessException()
    {
        // Given
        var email = "nonexistent@example.com";
        var password = "Test@123";
        var command = new AuthenticateUserCommand
        {
            Email = email,
            Password = password
        };

        _userRepository.GetByEmailAsync(email, Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    /// <summary>
    /// Tests that authentication with invalid password throws UnauthorizedAccessException.
    /// </summary>
    [Fact(DisplayName = "Given invalid password When authenticating Then throws UnauthorizedAccessException")]
    public async Task Handle_InvalidPassword_ThrowsUnauthorizedAccessException()
    {
        // Given
        var email = "user@example.com";
        var password = "WrongPassword";
        var command = new AuthenticateUserCommand
        {
            Email = email,
            Password = password
        };

        var user = UserTestData.GenerateValidUser();
        user.Email = email;
        user.Password = "hashedPassword";
        user.Status = UserStatus.Active;

        _userRepository.GetByEmailAsync(email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(password, user.Password)
            .Returns(false);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("Invalid credentials");
    }

    /// <summary>
    /// Tests that authentication with inactive user throws UnauthorizedAccessException.
    /// </summary>
    [Fact(DisplayName = "Given inactive user When authenticating Then throws UnauthorizedAccessException")]
    public async Task Handle_InactiveUser_ThrowsUnauthorizedAccessException()
    {
        // Given
        var email = "user@example.com";
        var password = "Test@123";
        var command = new AuthenticateUserCommand
        {
            Email = email,
            Password = password
        };

        var user = UserTestData.GenerateValidUser();
        user.Email = email;
        user.Password = "hashedPassword";
        user.Status = UserStatus.Suspended; // Inactive user

        _userRepository.GetByEmailAsync(email, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword(password, user.Password)
            .Returns(true);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<UnauthorizedAccessException>()
            .WithMessage("User is not active");
    }
}
