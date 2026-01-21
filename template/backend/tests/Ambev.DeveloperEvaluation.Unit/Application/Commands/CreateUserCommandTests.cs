using Ambev.DeveloperEvaluation.Application.Users.CreateUser;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.Unit.Domain;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Commands;

/// <summary>
/// Contains unit tests for the <see cref="CreateUserCommand"/> class.
/// </summary>
public class CreateUserCommandTests
{
    /// <summary>
    /// Tests that Validate returns valid result for a valid command.
    /// </summary>
    [Fact(DisplayName = "Given valid command When validating Then returns valid result")]
    public void Validate_ValidCommand_ReturnsValidResult()
    {
        // Given
        var command = CreateUserHandlerTestData.GenerateValidCommand();

        // When
        var result = command.Validate();

        // Then
        result.Should().NotBeNull();
        result.IsValid.Should().BeTrue();
        result.Errors.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that Validate returns invalid result for an invalid command.
    /// </summary>
    [Fact(DisplayName = "Given invalid command When validating Then returns invalid result with errors")]
    public void Validate_InvalidCommand_ReturnsInvalidResultWithErrors()
    {
        // Given
        var command = new CreateUserCommand
        {
            Username = "", // Invalid: empty
            Password = "", // Invalid: empty
            Email = "invalid-email", // Invalid: not a valid email format
            Phone = "123", // Invalid: doesn't match pattern
            Status = UserStatus.Unknown, // Invalid
            Role = UserRole.None // Invalid
        };

        // When
        var result = command.Validate();

        // Then
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
    }

    /// <summary>
    /// Tests that Validate correctly maps FluentValidation errors to ValidationErrorDetail.
    /// </summary>
    [Fact(DisplayName = "Given command with validation errors When validating Then errors are correctly mapped")]
    public void Validate_CommandWithErrors_MapsErrorsCorrectly()
    {
        // Given
        var command = new CreateUserCommand
        {
            Username = "", // Invalid
            Email = "invalid" // Invalid
        };

        // When
        var result = command.Validate();

        // Then
        result.Should().NotBeNull();
        result.IsValid.Should().BeFalse();
        result.Errors.Should().NotBeEmpty();
        // Verify that errors are correctly mapped from FluentValidation to ValidationErrorDetail
        result.Errors.Should().OnlyContain(e => !string.IsNullOrEmpty(e.Detail));
    }
}