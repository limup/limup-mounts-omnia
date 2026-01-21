using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace Ambev.DeveloperEvaluation.ORM.Repositories;

/// <summary>
/// Implementation of ISaleRepository using Entity Framework Core
/// </summary>
public class SaleRepository : ISaleRepository
{
    private readonly DefaultContext _context;

    /// <summary>
    /// Initializes a new instance of SaleRepository
    /// </summary>
    /// <param name="context">The database context</param>
    public SaleRepository(DefaultContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Creates a new sale in the database
    /// </summary>
    /// <param name="sale">The sale to create</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created sale</returns>
    public async Task<Sale> CreateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        await _context.Sales.AddAsync(sale, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        return sale;
    }

    /// <summary>
    /// Retrieves a sale by its unique identifier
    /// </summary>
    /// <param name="id">The unique identifier of the sale</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The sale if found, null otherwise</returns>
    public async Task<Sale?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == id, cancellationToken);
    }

    /// <summary>
    /// Retrieves a sale by its sale number
    /// </summary>
    /// <param name="saleNumber">The sale number to search for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The sale if found, null otherwise</returns>
    public async Task<Sale?> GetBySaleNumberAsync(string saleNumber, CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.SaleNumber == saleNumber, cancellationToken);
    }

    /// <summary>
    /// Updates an existing sale in the database
    /// </summary>
    /// <param name="sale">The sale to update</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated sale</returns>
    public async Task<Sale> UpdateAsync(Sale sale, CancellationToken cancellationToken = default)
    {
        // Get existing sale with items from database
        var existingSale = await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == sale.Id, cancellationToken);

        if (existingSale == null)
            throw new InvalidOperationException($"Sale with ID {sale.Id} not found");

        // Update sale properties directly
        existingSale.SaleDate = sale.SaleDate;
        existingSale.CustomerId = sale.CustomerId;
        existingSale.CustomerName = sale.CustomerName;
        existingSale.BranchId = sale.BranchId;
        existingSale.BranchName = sale.BranchName;
        existingSale.TotalAmount = sale.TotalAmount;
        existingSale.IsCancelled = sale.IsCancelled;
        existingSale.UpdatedAt = DateTime.UtcNow;

        // Get IDs of new items
        var newItemIds = sale.Items.Select(i => i.Id).ToHashSet();

        // Remove items that are no longer in the new collection
        var itemsToRemove = existingSale.Items
            .Where(existingItem => !newItemIds.Contains(existingItem.Id))
            .ToList();

        foreach (var itemToRemove in itemsToRemove)
        {
            existingSale.Items.Remove(itemToRemove);
        }

        // Update or add items
        foreach (var newItem in sale.Items)
        {
            // Only process if item has a valid ID (not empty Guid)
            if (newItem.Id == Guid.Empty)
                continue;

            var existingItem = existingSale.Items.FirstOrDefault(i => i.Id == newItem.Id);

            if (existingItem != null)
            {
                // Update existing item
                existingItem.ProductId = newItem.ProductId;
                existingItem.ProductName = newItem.ProductName;
                existingItem.Quantity = newItem.Quantity;
                existingItem.UnitPrice = newItem.UnitPrice;
                existingItem.DiscountPercentage = newItem.DiscountPercentage;
                existingItem.DiscountAmount = newItem.DiscountAmount;
                existingItem.TotalAmount = newItem.TotalAmount;
                existingItem.IsCancelled = newItem.IsCancelled;
                existingItem.UpdatedAt = DateTime.UtcNow;
            }
            else if (newItem.Id != Guid.Empty)
            {
                // Create new item entity - attach to context properly
                var itemToAdd = new SaleItem
                {
                    Id = newItem.Id,
                    SaleId = existingSale.Id,
                    ProductId = newItem.ProductId,
                    ProductName = newItem.ProductName,
                    Quantity = newItem.Quantity,
                    UnitPrice = newItem.UnitPrice,
                    DiscountPercentage = newItem.DiscountPercentage,
                    DiscountAmount = newItem.DiscountAmount,
                    TotalAmount = newItem.TotalAmount,
                    IsCancelled = newItem.IsCancelled,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };
                existingSale.Items.Add(itemToAdd);
            }
        }

        await _context.SaveChangesAsync(cancellationToken);
        return existingSale;
    }

    /// <summary>
    /// Retrieves all sales from the database
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>A collection of all sales</returns>
    public async Task<IEnumerable<Sale>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return await _context.Sales
            .Include(s => s.Items)
            .ToListAsync(cancellationToken);
    }

    /// <summary>
    /// Gets the next available sale number
    /// </summary>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The next sale number</returns>
    public async Task<string> GetNextSaleNumberAsync(CancellationToken cancellationToken = default)
    {
        var lastSale = await _context.Sales
            .OrderByDescending(s => s.SaleNumber)
            .FirstOrDefaultAsync(cancellationToken);

        if (lastSale == null || string.IsNullOrEmpty(lastSale.SaleNumber))
        {
            return "SALE-000001";
        }

        // Extract numeric part from sale number (assuming format SALE-XXXXXX)
        var parts = lastSale.SaleNumber.Split('-');
        if (parts.Length == 2 && int.TryParse(parts[1], out int lastNumber))
        {
            var nextNumber = lastNumber + 1;
            return $"SALE-{nextNumber:D6}";
        }

        // Fallback: use timestamp-based number if parsing fails
        return $"SALE-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }

    /// <summary>
    /// Cancels a specific item in a sale
    /// </summary>
    /// <param name="saleId">The unique identifier of the sale</param>
    /// <param name="itemId">The unique identifier of the item to cancel</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated sale</returns>
    public async Task<Sale> CancelItemAsync(Guid saleId, Guid itemId, CancellationToken cancellationToken = default)
    {
        // Get existing sale with items from database
        var existingSale = await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.Id == saleId, cancellationToken);

        if (existingSale == null)
            throw new InvalidOperationException($"Sale with ID {saleId} not found");

        // Cancel the item using domain logic (this also recalculates totals)
        existingSale.CancelItem(itemId);

        // Save changes (EF will track the changes automatically)
        await _context.SaveChangesAsync(cancellationToken);
        
        return existingSale;
    }

    /// <summary>
    /// Retrieves a sale by its idempotency key
    /// </summary>
    /// <param name="idempotencyKey">The idempotency key to search for</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The sale if found, null otherwise</returns>
    public async Task<Sale?> GetByIdempotencyKeyAsync(string idempotencyKey, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(idempotencyKey))
            return null;

        return await _context.Sales
            .Include(s => s.Items)
            .FirstOrDefaultAsync(s => s.IdempotencyKey == idempotencyKey, cancellationToken);
    }
}