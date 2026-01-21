using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the SaleItem entity class.
/// Tests cover discount calculation, validation scenarios, and cancellation.
/// </summary>
public class SaleItemTests
{
    /// <summary>
    /// Tests that when a discount is applied to an item with quantity less than 4, no discount is applied.
    /// </summary>
    [Fact(DisplayName = "When quantity is less than 4, discount percentage should be 0%")]
    public void Given_QuantityLessThan4_When_ApplyDiscount_Then_DiscountPercentageShouldBe0()
    {
        // Arrange
        var item = SaleItemTestData.GenerateItemWithoutDiscount();
        var expectedDiscountPercentage = 0m;

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
        Assert.Equal(0m, item.DiscountAmount);
        Assert.Equal(item.Quantity * item.UnitPrice, item.TotalAmount);
    }

    /// <summary>
    /// Tests that when a discount is applied to an item with quantity between 4 and 9, 10% discount is applied.
    /// </summary>
    [Fact(DisplayName = "When quantity is between 4 and 9, discount percentage should be 10%")]
    public void Given_QuantityBetween4And9_When_ApplyDiscount_Then_DiscountPercentageShouldBe10()
    {
        // Arrange
        var item = SaleItemTestData.GenerateItemWith10PercentDiscount();
        var expectedDiscountPercentage = 10m;
        var subtotal = item.Quantity * item.UnitPrice;
        var expectedDiscountAmount = subtotal * 0.10m;
        var expectedTotalAmount = subtotal - expectedDiscountAmount;

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
        Assert.Equal(expectedDiscountAmount, item.DiscountAmount);
        Assert.Equal(expectedTotalAmount, item.TotalAmount);
    }

    /// <summary>
    /// Tests that when a discount is applied to an item with quantity between 10 and 20, 20% discount is applied.
    /// </summary>
    [Fact(DisplayName = "When quantity is between 10 and 20, discount percentage should be 20%")]
    public void Given_QuantityBetween10And20_When_ApplyDiscount_Then_DiscountPercentageShouldBe20()
    {
        // Arrange
        var item = SaleItemTestData.GenerateItemWith20PercentDiscount();
        var expectedDiscountPercentage = 20m;
        var subtotal = item.Quantity * item.UnitPrice;
        var expectedDiscountAmount = subtotal * 0.20m;
        var expectedTotalAmount = subtotal - expectedDiscountAmount;

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
        Assert.Equal(expectedDiscountAmount, item.DiscountAmount);
        Assert.Equal(expectedTotalAmount, item.TotalAmount);
    }

    /// <summary>
    /// Tests that when a discount is applied to an item with quantity exactly 4, 10% discount is applied.
    /// </summary>
    [Fact(DisplayName = "When quantity is exactly 4, discount percentage should be 10%")]
    public void Given_QuantityExactly4_When_ApplyDiscount_Then_DiscountPercentageShouldBe10()
    {
        // Arrange
        var item = SaleItemTestData.GenerateSaleItemWithQuantity(4, 100);
        var expectedDiscountPercentage = 10m;

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
    }

    /// <summary>
    /// Tests that when a discount is applied to an item with quantity exactly 9, 10% discount is applied.
    /// </summary>
    [Fact(DisplayName = "When quantity is exactly 9, discount percentage should be 10%")]
    public void Given_QuantityExactly9_When_ApplyDiscount_Then_DiscountPercentageShouldBe10()
    {
        // Arrange
        var item = SaleItemTestData.GenerateSaleItemWithQuantity(9, 100);
        var expectedDiscountPercentage = 10m;

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
    }

    /// <summary>
    /// Tests that when a discount is applied to an item with quantity exactly 10, 20% discount is applied.
    /// </summary>
    [Fact(DisplayName = "When quantity is exactly 10, discount percentage should be 20%")]
    public void Given_QuantityExactly10_When_ApplyDiscount_Then_DiscountPercentageShouldBe20()
    {
        // Arrange
        var item = SaleItemTestData.GenerateSaleItemWithQuantity(10, 100);
        var expectedDiscountPercentage = 20m;

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
    }

    /// <summary>
    /// Tests that when a discount is applied to an item with quantity exactly 20, 20% discount is applied.
    /// </summary>
    [Fact(DisplayName = "When quantity is exactly 20, discount percentage should be 20%")]
    public void Given_QuantityExactly20_When_ApplyDiscount_Then_DiscountPercentageShouldBe20()
    {
        // Arrange
        var item = SaleItemTestData.GenerateSaleItemWithQuantity(20, 100);
        var expectedDiscountPercentage = 20m;

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
    }

    /// <summary>
    /// Tests that when trying to apply discount to an item with quantity greater than 20, an exception is thrown.
    /// </summary>
    [Fact(DisplayName = "When quantity exceeds 20, applying discount should throw exception")]
    public void Given_QuantityExceeds20_When_ApplyDiscount_Then_ShouldThrowException()
    {
        // Arrange
        var item = SaleItemTestData.GenerateItemExceedingMaxQuantity();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => item.ApplyDiscount());
    }

    /// <summary>
    /// Tests that when an item is cancelled, its IsCancelled property is set to true.
    /// </summary>
    [Fact(DisplayName = "When item is cancelled, IsCancelled should be true")]
    public void Given_ValidItem_When_Cancel_Then_IsCancelledShouldBeTrue()
    {
        // Arrange
        var item = SaleItemTestData.GenerateValidSaleItem();

        // Act
        item.Cancel();

        // Assert
        Assert.True(item.IsCancelled);
        Assert.NotNull(item.UpdatedAt);
    }

    /// <summary>
    /// Tests that the discount calculation is correct for a specific scenario.
    /// </summary>
    [Fact(DisplayName = "Discount calculation should be correct for quantity 5 and unit price 100")]
    public void Given_Quantity5UnitPrice100_When_ApplyDiscount_Then_CalculationsShouldBeCorrect()
    {
        // Arrange
        var item = SaleItemTestData.GenerateSaleItemWithQuantity(5, 100);
        var expectedDiscountPercentage = 10m;
        var expectedDiscountAmount = 500 * 0.10m; // 50
        var expectedTotalAmount = 500 - 50; // 450

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
        Assert.Equal(expectedDiscountAmount, item.DiscountAmount);
        Assert.Equal(expectedTotalAmount, item.TotalAmount);
    }

    /// <summary>
    /// Tests that the discount calculation is correct for quantity 15 and unit price 100.
    /// </summary>
    [Fact(DisplayName = "Discount calculation should be correct for quantity 15 and unit price 100")]
    public void Given_Quantity15UnitPrice100_When_ApplyDiscount_Then_CalculationsShouldBeCorrect()
    {
        // Arrange
        var item = SaleItemTestData.GenerateSaleItemWithQuantity(15, 100);
        var expectedDiscountPercentage = 20m;
        var expectedDiscountAmount = 1500 * 0.20m; // 300
        var expectedTotalAmount = 1500 - 300; // 1200

        // Act
        item.ApplyDiscount();

        // Assert
        Assert.Equal(expectedDiscountPercentage, item.DiscountPercentage);
        Assert.Equal(expectedDiscountAmount, item.DiscountAmount);
        Assert.Equal(expectedTotalAmount, item.TotalAmount);
    }
}
