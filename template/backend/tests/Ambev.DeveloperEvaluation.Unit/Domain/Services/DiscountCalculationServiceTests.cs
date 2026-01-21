using Ambev.DeveloperEvaluation.Domain.Services;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Services;

/// <summary>
/// Contains unit tests for the <see cref="DiscountCalculationService"/> class.
/// </summary>
public class DiscountCalculationServiceTests
{
    private readonly DiscountCalculationService _service;

    public DiscountCalculationServiceTests()
    {
        _service = new DiscountCalculationService();
    }

    [Theory(DisplayName = "Given quantity less than 4 When calculating discount percentage Then returns 0")]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    public void CalculateDiscountPercentage_QuantityLessThan4_ReturnsZero(int quantity)
    {
        // Given
        // When
        var result = _service.CalculateDiscountPercentage(quantity);

        // Then
        result.Should().Be(0);
    }

    [Theory(DisplayName = "Given quantity between 4 and 9 When calculating discount percentage Then returns 10")]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    [InlineData(7)]
    [InlineData(8)]
    [InlineData(9)]
    public void CalculateDiscountPercentage_QuantityBetween4And9_ReturnsTen(int quantity)
    {
        // Given
        // When
        var result = _service.CalculateDiscountPercentage(quantity);

        // Then
        result.Should().Be(10);
    }

    [Theory(DisplayName = "Given quantity between 10 and 20 When calculating discount percentage Then returns 20")]
    [InlineData(10)]
    [InlineData(15)]
    [InlineData(20)]
    public void CalculateDiscountPercentage_QuantityBetween10And20_ReturnsTwenty(int quantity)
    {
        // Given
        // When
        var result = _service.CalculateDiscountPercentage(quantity);

        // Then
        result.Should().Be(20);
    }

    [Fact(DisplayName = "Given quantity greater than 20 When calculating discount percentage Then throws InvalidOperationException")]
    public void CalculateDiscountPercentage_QuantityGreaterThan20_ThrowsInvalidOperationException()
    {
        // Given
        var quantity = 21;

        // When
        var act = () => _service.CalculateDiscountPercentage(quantity);

        // Then
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot sell more than 20 identical items");
    }

    [Theory(DisplayName = "Given quantity and unit price When calculating discount amount Then returns correct amount")]
    [InlineData(1, 100, 0)]      // No discount
    [InlineData(3, 100, 0)]      // No discount
    [InlineData(5, 100, 50)]     // 10% discount: 5 * 100 * 0.10 = 50
    [InlineData(9, 200, 180)]    // 10% discount: 9 * 200 * 0.10 = 180
    [InlineData(10, 100, 200)]   // 20% discount: 10 * 100 * 0.20 = 200
    [InlineData(15, 100, 300)]   // 20% discount: 15 * 100 * 0.20 = 300
    [InlineData(20, 100, 400)]   // 20% discount: 20 * 100 * 0.20 = 400
    public void CalculateDiscountAmount_ValidQuantityAndPrice_ReturnsCorrectAmount(int quantity, decimal unitPrice, decimal expectedDiscount)
    {
        // Given
        // When
        var result = _service.CalculateDiscountAmount(quantity, unitPrice);

        // Then
        result.Should().Be(expectedDiscount);
    }

    [Theory(DisplayName = "Given quantity and unit price When calculating total amount Then returns correct total after discount")]
    [InlineData(1, 100, 100)]      // No discount: 1 * 100 - 0 = 100
    [InlineData(3, 100, 300)]      // No discount: 3 * 100 - 0 = 300
    [InlineData(5, 100, 450)]      // 10% discount: (5 * 100) - 50 = 450
    [InlineData(9, 200, 1620)]     // 10% discount: (9 * 200) - 180 = 1620
    [InlineData(10, 100, 800)]     // 20% discount: (10 * 100) - 200 = 800
    [InlineData(15, 100, 1200)]    // 20% discount: (15 * 100) - 300 = 1200
    [InlineData(20, 100, 1600)]    // 20% discount: (20 * 100) - 400 = 1600
    public void CalculateTotalAmount_ValidQuantityAndPrice_ReturnsCorrectTotal(int quantity, decimal unitPrice, decimal expectedTotal)
    {
        // Given
        // When
        var result = _service.CalculateTotalAmount(quantity, unitPrice);

        // Then
        result.Should().Be(expectedTotal);
    }

    [Fact(DisplayName = "Given quantity greater than 20 When calculating discount amount Then throws InvalidOperationException")]
    public void CalculateDiscountAmount_QuantityGreaterThan20_ThrowsInvalidOperationException()
    {
        // Given
        var quantity = 21;
        var unitPrice = 100m;

        // When
        var act = () => _service.CalculateDiscountAmount(quantity, unitPrice);

        // Then
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot sell more than 20 identical items");
    }

    [Fact(DisplayName = "Given quantity greater than 20 When calculating total amount Then throws InvalidOperationException")]
    public void CalculateTotalAmount_QuantityGreaterThan20_ThrowsInvalidOperationException()
    {
        // Given
        var quantity = 21;
        var unitPrice = 100m;

        // When
        var act = () => _service.CalculateTotalAmount(quantity, unitPrice);

        // Then
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("Cannot sell more than 20 identical items");
    }
}
