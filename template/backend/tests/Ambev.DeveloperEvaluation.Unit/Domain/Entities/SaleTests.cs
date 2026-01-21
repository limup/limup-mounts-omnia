using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities;

/// <summary>
/// Contains unit tests for the Sale entity class.
/// Tests cover total calculation, discount application, item management, and cancellation.
/// </summary>
public class SaleTests
{
    /// <summary>
    /// Tests that when calculating total, only non-cancelled items are included.
    /// </summary>
    [Fact(DisplayName = "When calculating total, only non-cancelled items should be included")]
    public void Given_SaleWithCancelledItems_When_CalculateTotal_Then_OnlyActiveItemsShouldBeIncluded()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var activeItem1 = SaleItemTestData.GenerateValidSaleItem();
        activeItem1.Quantity = 5;
        activeItem1.UnitPrice = 100;
        activeItem1.ApplyDiscount();
        
        var activeItem2 = SaleItemTestData.GenerateValidSaleItem();
        activeItem2.Quantity = 3;
        activeItem2.UnitPrice = 50;
        activeItem2.ApplyDiscount();
        
        var cancelledItem = SaleItemTestData.GenerateCancelledSaleItem();
        cancelledItem.Quantity = 10;
        cancelledItem.UnitPrice = 200;
        cancelledItem.ApplyDiscount();
        
        sale.Items.Add(activeItem1);
        sale.Items.Add(activeItem2);
        sale.Items.Add(cancelledItem);

        var expectedTotal = activeItem1.TotalAmount + activeItem2.TotalAmount; // cancelled item should not be included

        // Act
        var total = sale.CalculateTotal();

        // Assert
        Assert.Equal(expectedTotal, total);
    }

    /// <summary>
    /// Tests that when applying discounts, all non-cancelled items have discounts calculated.
    /// </summary>
    [Fact(DisplayName = "When applying discounts, all non-cancelled items should have discounts calculated")]
    public void Given_SaleWithItems_When_ApplyDiscounts_Then_AllItemsShouldHaveDiscountsCalculated()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var item1 = SaleItemTestData.GenerateItemWith10PercentDiscount();
        var item2 = SaleItemTestData.GenerateItemWith20PercentDiscount();
        
        sale.Items.Add(item1);
        sale.Items.Add(item2);

        // Act
        sale.ApplyDiscounts();

        // Assert
        Assert.True(item1.DiscountPercentage > 0);
        Assert.True(item2.DiscountPercentage > 0);
        Assert.True(item1.TotalAmount > 0);
        Assert.True(item2.TotalAmount > 0);
        Assert.Equal(item1.TotalAmount + item2.TotalAmount, sale.TotalAmount);
        Assert.NotNull(sale.UpdatedAt);
    }

    /// <summary>
    /// Tests that when adding an item to a sale, the item is added and discounts are applied.
    /// </summary>
    [Fact(DisplayName = "When adding item to sale, item should be added and discounts applied")]
    public void Given_ValidSale_When_AddItem_Then_ItemShouldBeAddedAndDiscountsApplied()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        sale.Id = Guid.NewGuid();
        var item = SaleItemTestData.GenerateValidSaleItem();
        item.Quantity = 5;
        item.UnitPrice = 100;

        // Act
        sale.AddItem(item);

        // Assert
        Assert.Contains(item, sale.Items);
        Assert.Equal(sale.Id, item.SaleId);
        Assert.True(item.DiscountPercentage > 0);
        Assert.True(item.TotalAmount > 0);
        Assert.Equal(item.TotalAmount, sale.TotalAmount);
        Assert.NotNull(sale.UpdatedAt);
    }

    /// <summary>
    /// Tests that when trying to add an item to a cancelled sale, an exception is thrown.
    /// </summary>
    [Fact(DisplayName = "When trying to add item to cancelled sale, should throw exception")]
    public void Given_CancelledSale_When_AddItem_Then_ShouldThrowException()
    {
        // Arrange
        var sale = SaleTestData.GenerateCancelledSale();
        var item = SaleItemTestData.GenerateValidSaleItem();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => sale.AddItem(item));
    }

    /// <summary>
    /// Tests that when cancelling a sale, the IsCancelled property is set to true.
    /// </summary>
    [Fact(DisplayName = "When cancelling sale, IsCancelled should be true")]
    public void Given_ValidSale_When_Cancel_Then_IsCancelledShouldBeTrue()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();

        // Act
        sale.Cancel();

        // Assert
        Assert.True(sale.IsCancelled);
        Assert.NotNull(sale.UpdatedAt);
    }

    /// <summary>
    /// Tests that when trying to cancel an already cancelled sale, an exception is thrown.
    /// </summary>
    [Fact(DisplayName = "When trying to cancel already cancelled sale, should throw exception")]
    public void Given_CancelledSale_When_Cancel_Then_ShouldThrowException()
    {
        // Arrange
        var sale = SaleTestData.GenerateCancelledSale();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => sale.Cancel());
    }

    /// <summary>
    /// Tests that when cancelling an item in a sale, the item is cancelled and total is recalculated.
    /// </summary>
    [Fact(DisplayName = "When cancelling item in sale, item should be cancelled and total recalculated")]
    public void Given_SaleWithItem_When_CancelItem_Then_ItemShouldBeCancelledAndTotalRecalculated()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var item1 = SaleItemTestData.GenerateItemWith10PercentDiscount();
        item1.Quantity = 5;
        item1.UnitPrice = 100;
        item1.ApplyDiscount();
        
        var item2 = SaleItemTestData.GenerateItemWith20PercentDiscount();
        item2.Quantity = 10;
        item2.UnitPrice = 50;
        item2.ApplyDiscount();
        
        sale.Items.Add(item1);
        sale.Items.Add(item2);
        sale.ApplyDiscounts();
        
        var originalTotal = sale.TotalAmount;
        var itemIdToCancel = item1.Id;

        // Act
        sale.CancelItem(itemIdToCancel);

        // Assert
        Assert.True(item1.IsCancelled);
        Assert.Equal(item2.TotalAmount, sale.TotalAmount); // Only item2 should be in total
        Assert.NotEqual(originalTotal, sale.TotalAmount);
        Assert.NotNull(sale.UpdatedAt);
    }

    /// <summary>
    /// Tests that when trying to cancel an item in a cancelled sale, an exception is thrown.
    /// </summary>
    [Fact(DisplayName = "When trying to cancel item in cancelled sale, should throw exception")]
    public void Given_CancelledSale_When_CancelItem_Then_ShouldThrowException()
    {
        // Arrange
        var sale = SaleTestData.GenerateCancelledSale();
        var item = SaleItemTestData.GenerateValidSaleItem();
        sale.Items.Add(item);
        var itemId = item.Id;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => sale.CancelItem(itemId));
    }

    /// <summary>
    /// Tests that when trying to cancel a non-existent item, an exception is thrown.
    /// </summary>
    [Fact(DisplayName = "When trying to cancel non-existent item, should throw exception")]
    public void Given_SaleWithoutItem_When_CancelItem_Then_ShouldThrowException()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var nonExistentItemId = Guid.NewGuid();

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => sale.CancelItem(nonExistentItemId));
    }

    /// <summary>
    /// Tests that when trying to cancel an already cancelled item, an exception is thrown.
    /// </summary>
    [Fact(DisplayName = "When trying to cancel already cancelled item, should throw exception")]
    public void Given_SaleWithCancelledItem_When_CancelItem_Then_ShouldThrowException()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        var item = SaleItemTestData.GenerateCancelledSaleItem();
        sale.Items.Add(item);
        var itemId = item.Id;

        // Act & Assert
        Assert.Throws<InvalidOperationException>(() => sale.CancelItem(itemId));
    }

    /// <summary>
    /// Tests that the total calculation is correct for multiple items with different discounts.
    /// </summary>
    [Fact(DisplayName = "Total calculation should be correct for multiple items with different discounts")]
    public void Given_SaleWithMultipleItems_When_CalculateTotal_Then_TotalShouldBeCorrect()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();
        
        var item1 = SaleItemTestData.GenerateSaleItemWithQuantity(3, 100); // No discount: 300
        item1.ApplyDiscount();
        
        var item2 = SaleItemTestData.GenerateSaleItemWithQuantity(5, 100); // 10% discount: 450
        item2.ApplyDiscount();
        
        var item3 = SaleItemTestData.GenerateSaleItemWithQuantity(10, 100); // 20% discount: 800
        item3.ApplyDiscount();
        
        sale.Items.Add(item1);
        sale.Items.Add(item2);
        sale.Items.Add(item3);
        
        var expectedTotal = item1.TotalAmount + item2.TotalAmount + item3.TotalAmount; // 300 + 450 + 800 = 1550

        // Act
        var total = sale.CalculateTotal();

        // Assert
        Assert.Equal(expectedTotal, total);
    }

    /// <summary>
    /// Tests that when applying discounts to an empty sale, no exception is thrown.
    /// </summary>
    [Fact(DisplayName = "When applying discounts to empty sale, no exception should be thrown")]
    public void Given_EmptySale_When_ApplyDiscounts_Then_NoExceptionShouldBeThrown()
    {
        // Arrange
        var sale = SaleTestData.GenerateValidSale();

        // Act
        var exception = Record.Exception(() => sale.ApplyDiscounts());

        // Assert
        Assert.Null(exception);
        Assert.Equal(0m, sale.TotalAmount);
    }
}
