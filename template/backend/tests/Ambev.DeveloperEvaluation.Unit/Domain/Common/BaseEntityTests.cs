using Ambev.DeveloperEvaluation.Domain.Common;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Common;

/// <summary>
/// Contains unit tests for the <see cref="BaseEntity"/> class.
/// </summary>
public class BaseEntityTests
{
    /// <summary>
    /// Tests that CompareTo returns 1 when comparing with null.
    /// </summary>
    [Fact(DisplayName = "Given null other entity When comparing Then returns 1")]
    public void CompareTo_NullOther_ReturnsOne()
    {
        // Given
        var entity = new TestEntity { Id = Guid.NewGuid() };

        // When
        var result = entity.CompareTo(null);

        // Then
        result.Should().Be(1);
    }

    /// <summary>
    /// Tests that CompareTo returns 1 when other entity has a greater ID.
    /// </summary>
    [Fact(DisplayName = "Given other entity with greater ID When comparing Then returns 1")]
    public void CompareTo_OtherHasGreaterId_ReturnsOne()
    {
        // Given
        var entity1 = new TestEntity { Id = Guid.Parse("00000000-0000-0000-0000-000000000001") };
        var entity2 = new TestEntity { Id = Guid.Parse("00000000-0000-0000-0000-000000000002") };

        // When
        var result = entity1.CompareTo(entity2);

        // Then
        result.Should().Be(1); // entity1.Id < entity2.Id, so CompareTo returns 1 (reversed comparison)
    }

    /// <summary>
    /// Tests that CompareTo returns -1 when other entity has a smaller ID.
    /// </summary>
    [Fact(DisplayName = "Given other entity with smaller ID When comparing Then returns -1")]
    public void CompareTo_OtherHasSmallerId_ReturnsNegativeOne()
    {
        // Given
        var entity1 = new TestEntity { Id = Guid.Parse("00000000-0000-0000-0000-000000000002") };
        var entity2 = new TestEntity { Id = Guid.Parse("00000000-0000-0000-0000-000000000001") };

        // When
        var result = entity1.CompareTo(entity2);

        // Then
        result.Should().Be(-1); // entity1.Id > entity2.Id, so CompareTo returns -1 (reversed comparison)
    }

    /// <summary>
    /// Tests that CompareTo returns 0 when both entities have the same ID.
    /// </summary>
    [Fact(DisplayName = "Given entities with same ID When comparing Then returns 0")]
    public void CompareTo_SameId_ReturnsZero()
    {
        // Given
        var sameId = Guid.NewGuid();
        var entity1 = new TestEntity { Id = sameId };
        var entity2 = new TestEntity { Id = sameId };

        // When
        var result = entity1.CompareTo(entity2);

        // Then
        result.Should().Be(0);
    }

    /// <summary>
    /// Tests that ValidateAsync throws MissingMethodException when trying to create interface instance.
    /// This is the actual behavior since Validator.ValidateAsync tries to create IValidator&lt;T&gt; which is an interface.
    /// </summary>
    [Fact(DisplayName = "Given entity without validator When validating Then throws MissingMethodException")]
    public async Task ValidateAsync_NoValidator_ThrowsMissingMethodException()
    {
        // Given
        var entity = new TestEntity { Id = Guid.NewGuid() };

        // When
        var act = async () => await entity.ValidateAsync();

        // Then
        // Validator.ValidateAsync tries to use Activator.CreateInstance on IValidator<T> which is an interface
        // This will throw MissingMethodException, not InvalidOperationException
        await act.Should().ThrowAsync<MissingMethodException>();
    }

    /// <summary>
    /// Helper class for testing BaseEntity functionality.
    /// </summary>
    private class TestEntity : BaseEntity
    {
    }
}