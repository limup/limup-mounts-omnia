using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Events;

/// <summary>
/// Contains unit tests for the <see cref="UserRegisteredEvent"/> class.
/// </summary>
public class UserRegisteredEventTests
{
    [Fact(DisplayName = "Given user When creating event Then sets property correctly")]
    public void Constructor_WithUser_SetsPropertyCorrectly()
    {
        // Given
        var user = UserTestData.GenerateValidUser();

        // When
        var evt = new UserRegisteredEvent(user);

        // Then
        evt.User.Should().Be(user);
    }
}
