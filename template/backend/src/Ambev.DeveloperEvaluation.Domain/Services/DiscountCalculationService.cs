namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service implementation for calculating discounts based on business rules.
/// </summary>
public class DiscountCalculationService : IDiscountCalculationService
{
    /// <summary>
    /// Calculates the discount percentage based on the quantity of items.
    /// Business rules:
    /// - Quantity < 4: No discount (0%)
    /// - Quantity >= 4 and < 10: 10% discount
    /// - Quantity >= 10 and <= 20: 20% discount
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <returns>The discount percentage (0, 10, or 20)</returns>
    /// <exception cref="InvalidOperationException">Thrown when quantity exceeds 20</exception>
    public decimal CalculateDiscountPercentage(int quantity)
    {
        if (quantity > 20)
            throw new InvalidOperationException("Cannot sell more than 20 identical items");

        if (quantity < 4)
            return 0;

        if (quantity >= 4 && quantity < 10)
            return 10;

        return 20; // quantity >= 10 && quantity <= 20
    }

    /// <summary>
    /// Calculates the discount amount based on quantity, unit price, and discount percentage.
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <param name="unitPrice">The unit price of the item</param>
    /// <returns>The discount amount</returns>
    public decimal CalculateDiscountAmount(int quantity, decimal unitPrice)
    {
        var discountPercentage = CalculateDiscountPercentage(quantity);
        var subtotal = quantity * unitPrice;
        return subtotal * (discountPercentage / 100);
    }

    /// <summary>
    /// Calculates the total amount after applying the discount.
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <param name="unitPrice">The unit price of the item</param>
    /// <returns>The total amount after discount</returns>
    public decimal CalculateTotalAmount(int quantity, decimal unitPrice)
    {
        var subtotal = quantity * unitPrice;
        var discountAmount = CalculateDiscountAmount(quantity, unitPrice);
        return subtotal - discountAmount;
    }
}