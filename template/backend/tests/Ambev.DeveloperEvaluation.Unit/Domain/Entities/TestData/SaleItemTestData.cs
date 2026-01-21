using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating test data for SaleItem entities using the Bogus library.
/// This class centralizes all test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class SaleItemTestData
{
    /// <summary>
    /// Configures the Faker to generate valid SaleItem entities.
    /// The generated items will have valid:
    /// - ProductId and ProductName
    /// - Quantity (between 1 and 20)
    /// - UnitPrice (positive value)
    /// </summary>
    private static readonly Faker<SaleItem> SaleItemFaker = new Faker<SaleItem>()
        .RuleFor(i => i.Id, f => Guid.NewGuid())
        .RuleFor(i => i.ProductId, f => Guid.NewGuid())
        .RuleFor(i => i.ProductName, f => f.Commerce.ProductName())
        .RuleFor(i => i.Quantity, f => f.Random.Int(1, 20))
        .RuleFor(i => i.UnitPrice, f => f.Random.Decimal(1, 1000))
        .RuleFor(i => i.DiscountPercentage, 0)
        .RuleFor(i => i.DiscountAmount, 0)
        .RuleFor(i => i.TotalAmount, 0)
        .RuleFor(i => i.IsCancelled, false)
        .RuleFor(i => i.CreatedAt, f => f.Date.Recent(30));

    /// <summary>
    /// Generates a valid SaleItem entity with randomized data.
    /// The generated item will have all properties populated with valid values.
    /// </summary>
    /// <returns>A valid SaleItem entity with randomly generated data.</returns>
    public static SaleItem GenerateValidSaleItem()
    {
        return SaleItemFaker.Generate();
    }

    /// <summary>
    /// Generates a valid SaleItem entity with a specific quantity.
    /// Useful for testing discount rules based on quantity.
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <param name="unitPrice">The unit price (default: 100)</param>
    /// <returns>A valid SaleItem entity with the specified quantity</returns>
    public static SaleItem GenerateSaleItemWithQuantity(int quantity, decimal unitPrice = 100)
    {
        var item = SaleItemFaker.Generate();
        item.Quantity = quantity;
        item.UnitPrice = unitPrice;
        return item;
    }

    /// <summary>
    /// Generates a SaleItem entity without discount (quantity < 4).
    /// </summary>
    /// <returns>A SaleItem entity with quantity less than 4</returns>
    public static SaleItem GenerateItemWithoutDiscount()
    {
        return GenerateSaleItemWithQuantity(3, 100);
    }

    /// <summary>
    /// Generates a SaleItem entity with 10% discount (quantity 4-9).
    /// </summary>
    /// <returns>A SaleItem entity with quantity between 4 and 9</returns>
    public static SaleItem GenerateItemWith10PercentDiscount()
    {
        return GenerateSaleItemWithQuantity(5, 100);
    }

    /// <summary>
    /// Generates a SaleItem entity with 20% discount (quantity 10-20).
    /// </summary>
    /// <returns>A SaleItem entity with quantity between 10 and 20</returns>
    public static SaleItem GenerateItemWith20PercentDiscount()
    {
        return GenerateSaleItemWithQuantity(15, 100);
    }

    /// <summary>
    /// Generates a cancelled SaleItem entity.
    /// </summary>
    /// <returns>A cancelled SaleItem entity</returns>
    public static SaleItem GenerateCancelledSaleItem()
    {
        var item = GenerateValidSaleItem();
        item.IsCancelled = true;
        return item;
    }

    /// <summary>
    /// Generates a SaleItem entity with quantity exceeding the maximum (21).
    /// Useful for testing validation that prevents selling more than 20 items.
    /// </summary>
    /// <returns>A SaleItem entity with quantity 21</returns>
    public static SaleItem GenerateItemExceedingMaxQuantity()
    {
        var item = GenerateValidSaleItem();
        item.Quantity = 21;
        return item;
    }
}
