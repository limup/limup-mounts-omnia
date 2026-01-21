using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents an item in a sale transaction.
/// This entity follows domain-driven design principles and includes business rules for discounts.
/// </summary>
public class SaleItem : BaseEntity
{
    /// <summary>
    /// Gets or sets the sale this item belongs to.
    /// </summary>
    public Guid SaleId { get; set; }

    /// <summary>
    /// Gets or sets the sale entity (navigation property).
    /// </summary>
    public Sale Sale { get; set; } = null!;

    /// <summary>
    /// Gets or sets the product identifier (External Identity).
    /// This is an external reference to the Product domain.
    /// </summary>
    public Guid ProductId { get; set; }

    /// <summary>
    /// Gets or sets the product name/description (denormalized from external domain).
    /// Following External Identities pattern with denormalization.
    /// </summary>
    public string ProductName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the quantity of items in this sale item.
    /// Must be between 1 and 20 (business rule).
    /// </summary>
    public int Quantity { get; set; }

    /// <summary>
    /// Gets or sets the unit price of the product.
    /// Must be greater than zero.
    /// </summary>
    public decimal UnitPrice { get; set; }

    /// <summary>
    /// Gets or sets the discount percentage applied to this item.
    /// Calculated based on quantity: 0% (< 4 items), 10% (4-9 items), 20% (10-20 items).
    /// </summary>
    public decimal DiscountPercentage { get; set; }

    /// <summary>
    /// Gets or sets the discount amount calculated for this item.
    /// </summary>
    public decimal DiscountAmount { get; set; }

    /// <summary>
    /// Gets or sets the total amount for this item after discount.
    /// Calculated as: (Quantity * UnitPrice) - DiscountAmount
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets whether this item has been cancelled.
    /// </summary>
    public bool IsCancelled { get; set; }

    /// <summary>
    /// Gets or sets the date and time when this item was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time when this item was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Initializes a new instance of the SaleItem class.
    /// </summary>
    public SaleItem()
    {
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Applies the discount calculation and updates the item totals.
    /// Uses internal business rules for discount calculation (DDD principle: logic in entity).
    /// </summary>
    public void ApplyDiscount()
    {
        // Calculate discount percentage based on quantity (business rules in entity)
        DiscountPercentage = CalculateDiscountPercentage(Quantity);
        
        // Calculate discount amount
        var subtotal = Quantity * UnitPrice;
        DiscountAmount = subtotal * (DiscountPercentage / 100);
        
        // Calculate total after discount
        TotalAmount = subtotal - DiscountAmount;
        
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Calculates the discount percentage based on quantity (business rules).
    /// Business rules:
    /// - Quantity < 4: No discount (0%)
    /// - Quantity >= 4 and < 10: 10% discount
    /// - Quantity >= 10 and <= 20: 20% discount
    /// </summary>
    /// <param name="quantity">The quantity of items</param>
    /// <returns>The discount percentage (0, 10, or 20)</returns>
    /// <exception cref="InvalidOperationException">Thrown when quantity exceeds 20</exception>
    private static decimal CalculateDiscountPercentage(int quantity)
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
    /// Cancels this sale item.
    /// </summary>
    public void Cancel()
    {
        IsCancelled = true;
        UpdatedAt = DateTime.UtcNow;
    }
}