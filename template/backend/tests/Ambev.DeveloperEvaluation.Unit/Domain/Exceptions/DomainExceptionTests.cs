using Ambev.DeveloperEvaluation.Domain.Exceptions;
using FluentAssertions;
using Xunit;

/// <summary>
/// Contains unit tests for the <see cref="DomainException"/> class.
/// </summary>
public class DomainExceptionTests
{
    /// <summary>
    /// Tests that constructing with a message creates an exception with the correct message.
    /// </summary>
    [Fact(DisplayName = "Given message When constructing Then creates exception with message")]
    public void Constructor_WithMessage_CreatesExceptionWithMessage()
    {
        // Given
        const string message = "Test domain exception message";

        // When
        var exception = new DomainException(message);

        // Then
        exception.Should().NotBeNull();
        exception.Message.Should().Be(message);
        exception.InnerException.Should().BeNull();
    }

    /// <summary>
    /// Tests that constructing with a message and inner exception creates an exception with both.
    /// </summary>
    [Fact(DisplayName = "Given message and inner exception When constructing Then creates exception with both")]
    public void Constructor_WithMessageAndInnerException_CreatesExceptionWithBoth()
    {
        // Given
        const string message = "Test domain exception message";
        var innerException = new InvalidOperationException("Inner exception message");

        // When
        var exception = new DomainException(message, innerException);

        // Then
        exception.Should().NotBeNull();
        exception.Message.Should().Be(message);
        exception.InnerException.Should().Be(innerException);
    }

    /// <summary>
    /// Tests that DomainException inherits from Exception.
    /// </summary>
    [Fact(DisplayName = "Given DomainException When checking type Then inherits from Exception")]
    public void DomainException_InheritsFromException()
    {
        // Given & When
        var exception = new DomainException("Test");

        // Then
        exception.Should().BeAssignableTo<Exception>();
    }
}