namespace Ambev.DeveloperEvaluation.Domain.Services;

/// <summary>
/// Service for calculating discounts based on business rules.
/// Implements the discount calculation logic for sale items.
/// </summary>
public interface IDiscountCalculationService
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
    decimal CalculateDiscountPercentage(int quantity);

    /// <summary>
    /// Calculates the discount amount based on quantity, unit price, and discount percentage.
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <param name="unitPrice">The unit price of the item</param>
    /// <returns>The discount amount</returns>
    decimal CalculateDiscountAmount(int quantity, decimal unitPrice);

    /// <summary>
    /// Calculates the total amount after applying the discount.
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <param name="unitPrice">The unit price of the item</param>
    /// <returns>The total amount after discount</returns>
    decimal CalculateTotalAmount(int quantity, decimal unitPrice);
}