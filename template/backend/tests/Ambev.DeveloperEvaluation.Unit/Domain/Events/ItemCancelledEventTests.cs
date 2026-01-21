using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Events;

/// <summary>
/// Contains unit tests for the <see cref="ItemCancelledEvent"/> class.
/// </summary>
public class ItemCancelledEventTests
{
    [Fact(DisplayName = "Given item and sale When creating event Then sets properties correctly")]
    public void Constructor_WithItemAndSale_SetsPropertiesCorrectly()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);
        var item = sale.Items.First();

        // When
        var evt = new ItemCancelledEvent(item, sale);

        // Then
        evt.Item.Should().Be(item);
        evt.Sale.Should().Be(sale);
    }
}
