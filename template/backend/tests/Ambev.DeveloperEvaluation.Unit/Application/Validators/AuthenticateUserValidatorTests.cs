using Ambev.DeveloperEvaluation.Application.Auth.AuthenticateUser;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Validators;

/// <summary>
/// Contains unit tests for the <see cref="AuthenticateUserValidator"/> class.
/// </summary>
public class AuthenticateUserValidatorTests
{
    private readonly AuthenticateUserValidator _validator;

    public AuthenticateUserValidatorTests()
    {
        _validator = new AuthenticateUserValidator();
    }

    /// <summary>
    /// Tests that validation passes for a valid command.
    /// </summary>
    [Fact(DisplayName = "Given valid command When validating Then should pass")]
    public async Task Validate_ValidCommand_ShouldPass()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "user@example.com",
            Password = "Password123"
        };

        // When
        var result = await _validator.ValidateAsync(command);

        // Then
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that validation fails when email is empty.
    /// </summary>
    [Fact(DisplayName = "Given empty email When validating Then should fail")]
    public async Task Validate_EmptyEmail_ShouldFail()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = string.Empty,
            Password = "Password123"
        };

        // When
        var result = await _validator.ValidateAsync(command);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    /// <summary>
    /// Tests that validation fails when email is invalid format.
    /// </summary>
    [Fact(DisplayName = "Given invalid email format When validating Then should fail")]
    public async Task Validate_InvalidEmailFormat_ShouldFail()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "invalid-email",
            Password = "Password123"
        };

        // When
        var result = await _validator.ValidateAsync(command);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Email");
    }

    /// <summary>
    /// Tests that validation fails when password is empty.
    /// </summary>
    [Fact(DisplayName = "Given empty password When validating Then should fail")]
    public async Task Validate_EmptyPassword_ShouldFail()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "user@example.com",
            Password = string.Empty
        };

        // When
        var result = await _validator.ValidateAsync(command);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }

    /// <summary>
    /// Tests that validation fails when password is too short.
    /// </summary>
    [Fact(DisplayName = "Given short password When validating Then should fail")]
    public async Task Validate_ShortPassword_ShouldFail()
    {
        // Given
        var command = new AuthenticateUserCommand
        {
            Email = "user@example.com",
            Password = "12345" // Less than 6 characters
        };

        // When
        var result = await _validator.ValidateAsync(command);

        // Then
        result.IsValid.Should().BeFalse();
        result.Errors.Should().Contain(e => e.PropertyName == "Password");
    }
}
