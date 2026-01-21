using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Events;

/// <summary>
/// Contains unit tests for the <see cref="SaleCancelledEvent"/> class.
/// </summary>
public class SaleCancelledEventTests
{
    [Fact(DisplayName = "Given sale When creating event Then sets property correctly")]
    public void Constructor_WithSale_SetsPropertyCorrectly()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);

        // When
        var evt = new SaleCancelledEvent(sale);

        // Then
        evt.Sale.Should().Be(sale);
    }
}
