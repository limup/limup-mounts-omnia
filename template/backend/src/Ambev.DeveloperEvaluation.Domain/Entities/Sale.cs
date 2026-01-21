using Ambev.DeveloperEvaluation.Domain.Common;

namespace Ambev.DeveloperEvaluation.Domain.Entities;

/// <summary>
/// Represents a sale transaction in the system.
/// This entity follows domain-driven design principles and uses External Identities pattern
/// for referencing entities from other domains (Customer, Branch, Product).
/// </summary>
public class Sale : BaseEntity
{
    /// <summary>
    /// Gets or sets the sale number (sequential identifier).
    /// This is a unique business identifier for the sale.
    /// </summary>
    public string SaleNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the date when the sale was made.
    /// </summary>
    public DateTime SaleDate { get; set; }

    /// <summary>
    /// Gets or sets the customer identifier (External Identity).
    /// This is an external reference to the Customer domain.
    /// </summary>
    public Guid CustomerId { get; set; }

    /// <summary>
    /// Gets or sets the customer name/description (denormalized from external domain).
    /// Following External Identities pattern with denormalization.
    /// </summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the branch identifier where the sale was made (External Identity).
    /// This is an external reference to the Branch domain.
    /// </summary>
    public Guid BranchId { get; set; }

    /// <summary>
    /// Gets or sets the branch name/description (denormalized from external domain).
    /// Following External Identities pattern with denormalization.
    /// </summary>
    public string BranchName { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the total sale amount.
    /// This is the sum of all item totals after discounts.
    /// </summary>
    public decimal TotalAmount { get; set; }

    /// <summary>
    /// Gets or sets whether this sale has been cancelled.
    /// </summary>
    public bool IsCancelled { get; set; }

    /// <summary>
    /// Gets or sets the collection of items in this sale.
    /// </summary>
    public ICollection<SaleItem> Items { get; set; } = new List<SaleItem>();

    /// <summary>
    /// Gets or sets the date and time when the sale was created.
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Gets or sets the date and time when the sale was last updated.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Gets or sets the idempotency key for this sale.
    /// Used to prevent duplicate creation of the same sale in case of retries.
    /// </summary>
    public string? IdempotencyKey { get; set; }

    /// <summary>
    /// Initializes a new instance of the Sale class.
    /// </summary>
    public Sale()
    {
        SaleDate = DateTime.UtcNow;
        CreatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Calculates the total amount of the sale based on all items.
    /// </summary>
    /// <returns>The total sale amount</returns>
    public decimal CalculateTotal()
    {
        return Items
            .Where(item => !item.IsCancelled)
            .Sum(item => item.TotalAmount);
    }

    /// <summary>
    /// Applies discount rules to all items and recalculates the sale total.
    /// Each item calculates its own discount using internal business rules (DDD principle).
    /// </summary>
    public void ApplyDiscounts()
    {
        foreach (var item in Items.Where(i => !i.IsCancelled))
        {
            item.ApplyDiscount();
        }

        TotalAmount = CalculateTotal();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancels the entire sale.
    /// </summary>
    /// <exception cref="InvalidOperationException">Thrown when sale is already cancelled</exception>
    public void Cancel()
    {
        if (IsCancelled)
            throw new InvalidOperationException("Sale is already cancelled");

        IsCancelled = true;
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Cancels a specific item in the sale.
    /// </summary>
    /// <param name="itemId">The identifier of the item to cancel</param>
    /// <exception cref="InvalidOperationException">Thrown when sale is cancelled or item not found</exception>
    public void CancelItem(Guid itemId)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cannot cancel item in a cancelled sale");

        var item = Items.FirstOrDefault(i => i.Id == itemId);
        if (item == null)
            throw new InvalidOperationException($"Item with ID {itemId} not found in this sale");

        if (item.IsCancelled)
            throw new InvalidOperationException($"Item with ID {itemId} is already cancelled");

        item.Cancel();
        
        // Recalculate total after cancelling item
        TotalAmount = CalculateTotal();
        UpdatedAt = DateTime.UtcNow;
    }

    /// <summary>
    /// Adds an item to the sale and applies discount rules.
    /// The item calculates its own discount using internal business rules (DDD principle).
    /// </summary>
    /// <param name="item">The item to add</param>
    /// <exception cref="InvalidOperationException">Thrown when sale is cancelled</exception>
    public void AddItem(SaleItem item)
    {
        if (IsCancelled)
            throw new InvalidOperationException("Cannot add items to a cancelled sale");

        item.SaleId = Id;
        item.ApplyDiscount();
        Items.Add(item);
        
        // Recalculate total after adding item
        TotalAmount = CalculateTotal();
        UpdatedAt = DateTime.UtcNow;
    }
}