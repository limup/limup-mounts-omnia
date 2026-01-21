using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.Repositories;

/// <summary>
/// Integration tests for SaleRepository - tests repository methods with database
/// </summary>
public class SaleRepositoryIntegrationTests : IDisposable
{
    private readonly DefaultContext _context;
    private readonly SaleRepository _repository;

    public SaleRepositoryIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new DefaultContext(options);
        _repository = new SaleRepository(_context);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Tests that CreateAsync creates a sale in the database.
    /// </summary>
    [Fact(DisplayName = "Given valid sale When creating Then saves to database")]
    public async Task CreateAsync_ValidSale_SavesToDatabase()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);

        // When
        var result = await _repository.CreateAsync(sale);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        var savedSale = await _context.Sales.FindAsync(sale.Id);
        savedSale.Should().NotBeNull();
    }

    /// <summary>
    /// Tests that GetByIdAsync retrieves a sale with its items.
    /// </summary>
    [Fact(DisplayName = "Given existing sale When getting by ID Then returns sale with items")]
    public async Task GetByIdAsync_ExistingSale_ReturnsSaleWithItems()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetByIdAsync(sale.Id);

        // Then
        result.Should().NotBeNull();
        result!.Id.Should().Be(sale.Id);
        result.Items.Should().HaveCount(2);
    }

    /// <summary>
    /// Tests that GetByIdAsync returns null for non-existent sale.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale ID When getting by ID Then returns null")]
    public async Task GetByIdAsync_NonExistentSale_ReturnsNull()
    {
        // Given
        var nonExistentId = Guid.NewGuid();

        // When
        var result = await _repository.GetByIdAsync(nonExistentId);

        // Then
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests that GetBySaleNumberAsync retrieves a sale by sale number.
    /// </summary>
    [Fact(DisplayName = "Given existing sale number When getting by sale number Then returns sale")]
    public async Task GetBySaleNumberAsync_ExistingSaleNumber_ReturnsSale()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(1);
        sale.SaleNumber = "SALE-000001";
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetBySaleNumberAsync("SALE-000001");

        // Then
        result.Should().NotBeNull();
        result!.SaleNumber.Should().Be("SALE-000001");
    }

    /// <summary>
    /// Tests that GetNextSaleNumberAsync returns SALE-000001 when no sales exist.
    /// </summary>
    [Fact(DisplayName = "Given no sales When getting next sale number Then returns SALE-000001")]
    public async Task GetNextSaleNumberAsync_NoSales_ReturnsFirstNumber()
    {
        // When
        var result = await _repository.GetNextSaleNumberAsync();

        // Then
        result.Should().Be("SALE-000001");
    }

    /// <summary>
    /// Tests that GetNextSaleNumberAsync increments the sale number correctly.
    /// </summary>
    [Fact(DisplayName = "Given existing sales When getting next sale number Then increments number")]
    public async Task GetNextSaleNumberAsync_ExistingSales_IncrementsNumber()
    {
        // Given
        var sale1 = SaleTestData.GenerateValidSaleWithItems(1);
        sale1.SaleNumber = "SALE-000005";
        _context.Sales.Add(sale1);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetNextSaleNumberAsync();

        // Then
        result.Should().Be("SALE-000006");
    }

    /// <summary>
    /// Tests that GetByIdempotencyKeyAsync retrieves a sale by idempotency key.
    /// </summary>
    [Fact(DisplayName = "Given existing idempotency key When getting by key Then returns sale")]
    public async Task GetByIdempotencyKeyAsync_ExistingKey_ReturnsSale()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(1);
        sale.IdempotencyKey = "test-key-123";
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetByIdempotencyKeyAsync("test-key-123");

        // Then
        result.Should().NotBeNull();
        result!.IdempotencyKey.Should().Be("test-key-123");
    }

    /// <summary>
    /// Tests that GetByIdempotencyKeyAsync returns null for empty key.
    /// </summary>
    [Fact(DisplayName = "Given empty idempotency key When getting by key Then returns null")]
    public async Task GetByIdempotencyKeyAsync_EmptyKey_ReturnsNull()
    {
        // When
        var result = await _repository.GetByIdempotencyKeyAsync(string.Empty);

        // Then
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests the integration between CreateSaleHandler and SaleRepository
    /// </summary>
    [Fact(DisplayName = "Given CreateSaleHandler with Repository When creating sale Then saves to database")]
    public async Task CreateSaleHandler_WithRepository_SavesToDatabase()
    {
        // Given
        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreateSaleProfile>()).CreateMapper();
        var logger = new LoggerFactory().CreateLogger<CreateSaleHandler>();
        var handler = new CreateSaleHandler(_repository, mapper, logger);

        var command = new CreateSaleCommand
        {
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch",
            Items = new List<CreateSaleItemDto>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "Product 1", Quantity = 5, UnitPrice = 100 }
            }
        };

        // When
        var result = await handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        var savedSale = await _repository.GetByIdAsync(result.Id);
        savedSale.Should().NotBeNull();
        savedSale!.CustomerName.Should().Be("Test Customer");
        savedSale.Items.Should().HaveCount(1);
    }

    /// <summary>
    /// Tests that UpdateAsync updates a sale in the database.
    /// </summary>
    [Fact(DisplayName = "Given existing sale When updating Then updates in database")]
    public async Task UpdateAsync_ExistingSale_UpdatesInDatabase()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        sale.CustomerName = "Updated Customer";
        sale.BranchName = "Updated Branch";

        // When
        var result = await _repository.UpdateAsync(sale);

        // Then
        result.Should().NotBeNull();
        var updatedSale = await _repository.GetByIdAsync(sale.Id);
        updatedSale.Should().NotBeNull();
        updatedSale!.CustomerName.Should().Be("Updated Customer");
        updatedSale.BranchName.Should().Be("Updated Branch");
    }


    /// <summary>
    /// Tests that CancelItemAsync cancels a specific item in the database.
    /// </summary>
    [Fact(DisplayName = "Given existing sale with items When cancelling item Then cancels item in database")]
    public async Task CancelItemAsync_ExistingSaleWithItems_CancelsItemInDatabase()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(3);
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        var itemToCancel = sale.Items.First();

        // When
        await _repository.CancelItemAsync(sale.Id, itemToCancel.Id);

        // Then
        var updatedSale = await _repository.GetByIdAsync(sale.Id);
        updatedSale.Should().NotBeNull();
        var cancelledItem = updatedSale!.Items.First(i => i.Id == itemToCancel.Id);
        cancelledItem.IsCancelled.Should().BeTrue();
        updatedSale.Items.Count(i => i.IsCancelled).Should().Be(1);
    }

    /// <summary>
    /// Tests that CancelItemAsync throws exception when sale is already cancelled.
    /// </summary>
    [Fact(DisplayName = "Given cancelled sale When cancelling item Then throws InvalidOperationException")]
    public async Task CancelItemAsync_CancelledSale_ThrowsInvalidOperationException()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);
        sale.Cancel();
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        var itemToCancel = sale.Items.First();

        // When
        var act = async () => await _repository.CancelItemAsync(sale.Id, itemToCancel.Id);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*Cannot cancel item in a cancelled sale*");
    }

    /// <summary>
    /// Tests that GetAllAsync retrieves all sales from the database.
    /// </summary>
    [Fact(DisplayName = "Given multiple sales When getting all Then returns all sales with items")]
    public async Task GetAllAsync_MultipleSales_ReturnsAllSalesWithItems()
    {
        // Given
        var sale1 = SaleTestData.GenerateValidSaleWithItems(2);
        var sale2 = SaleTestData.GenerateValidSaleWithItems(3);
        _context.Sales.Add(sale1);
        _context.Sales.Add(sale2);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetAllAsync();

        // Then
        result.Should().NotBeNull();
        result.Should().HaveCount(2);
        result.Should().Contain(s => s.Id == sale1.Id);
        result.Should().Contain(s => s.Id == sale2.Id);
        result.First(s => s.Id == sale1.Id).Items.Should().HaveCount(2);
        result.First(s => s.Id == sale2.Id).Items.Should().HaveCount(3);
    }

    /// <summary>
    /// Tests that GetAllAsync returns empty collection when no sales exist.
    /// </summary>
    [Fact(DisplayName = "Given no sales When getting all Then returns empty collection")]
    public async Task GetAllAsync_NoSales_ReturnsEmptyCollection()
    {
        // When
        var result = await _repository.GetAllAsync();

        // Then
        result.Should().NotBeNull();
        result.Should().BeEmpty();
    }

    /// <summary>
    /// Tests that UpdateAsync can update item properties in existing sale.
    /// </summary>
    [Fact(DisplayName = "Given existing sale When updating item properties Then updates item in database")]
    public async Task UpdateAsync_WithUpdatedItemProperties_UpdatesItem()
    {
        // Given
        var originalSale = SaleTestData.GenerateValidSaleWithItems(1);
        _context.Sales.Add(originalSale);
        await _context.SaveChangesAsync();

        // Get the existing item from database
        var existingItem = originalSale.Items.First();
        var existingItemId = existingItem.Id;

        // Create updated values for the item
        var updatedQuantity = 15;
        var updatedUnitPrice = 75m;
        var updatedSubtotal = updatedQuantity * updatedUnitPrice;
        var updatedDiscountPercentage = 20m; // 20% discount for 15 items
        var updatedDiscountAmount = updatedSubtotal * (updatedDiscountPercentage / 100m);
        var updatedTotalAmount = updatedSubtotal - updatedDiscountAmount;

        // Create a detached sale with updated item (simulating a DTO scenario)
        var saleToUpdate = new Sale
        {
            Id = originalSale.Id,
            SaleNumber = originalSale.SaleNumber,
            SaleDate = originalSale.SaleDate,
            CustomerId = originalSale.CustomerId,
            CustomerName = originalSale.CustomerName,
            BranchId = originalSale.BranchId,
            BranchName = originalSale.BranchName,
            Items = new List<SaleItem>
            {
                // Updated item with same ID but new values
                new SaleItem
                {
                    Id = existingItemId,
                    SaleId = originalSale.Id,
                    ProductId = existingItem.ProductId,
                    ProductName = "Updated Product Name",
                    Quantity = updatedQuantity,
                    UnitPrice = updatedUnitPrice,
                    DiscountPercentage = updatedDiscountPercentage,
                    DiscountAmount = updatedDiscountAmount,
                    TotalAmount = updatedTotalAmount,
                    IsCancelled = existingItem.IsCancelled
                }
            }
        };
        // Calculate total for the sale
        saleToUpdate.TotalAmount = saleToUpdate.Items.Sum(i => i.TotalAmount);

        // When
        var result = await _repository.UpdateAsync(saleToUpdate);

        // Then
        result.Items.Should().HaveCount(1);
        var updatedItem = result.Items.First();
        updatedItem.Id.Should().Be(existingItemId);
        updatedItem.ProductName.Should().Be("Updated Product Name");
        updatedItem.Quantity.Should().Be(updatedQuantity);
        updatedItem.UnitPrice.Should().Be(updatedUnitPrice);
        updatedItem.DiscountPercentage.Should().Be(updatedDiscountPercentage);
        updatedItem.DiscountAmount.Should().Be(updatedDiscountAmount);
        updatedItem.TotalAmount.Should().Be(updatedTotalAmount);
    }

    /// <summary>
    /// Tests that UpdateAsync can remove items from existing sale.
    /// </summary>
    [Fact(DisplayName = "Given existing sale with multiple items When updating by removing items Then removes items")]
    public async Task UpdateAsync_RemovingItems_RemovesItems()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(3);
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        var itemToKeep = sale.Items.First();
        sale.Items.Clear();
        sale.Items.Add(itemToKeep);
        sale.ApplyDiscounts();

        // When
        var result = await _repository.UpdateAsync(sale);

        // Then
        result.Items.Should().HaveCount(1);
        result.Items.First().Id.Should().Be(itemToKeep.Id);
    }

    /// <summary>
    /// Tests that UpdateAsync throws exception when sale not found.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale When updating Then throws InvalidOperationException")]
    public async Task UpdateAsync_NonExistentSale_ThrowsInvalidOperationException()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(1);
        sale.Id = Guid.NewGuid(); // Non-existent ID

        // When
        var act = async () => await _repository.UpdateAsync(sale);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*Sale with ID {sale.Id} not found*");
    }

    /// <summary>
    /// Tests that GetNextSaleNumberAsync uses fallback when sale number format is invalid.
    /// </summary>
    [Fact(DisplayName = "Given sale with invalid sale number format When getting next number Then uses timestamp fallback")]
    public async Task GetNextSaleNumberAsync_InvalidSaleNumberFormat_UsesTimestampFallback()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(1);
        sale.SaleNumber = "INVALID-FORMAT"; // Invalid format
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetNextSaleNumberAsync();

        // Then
        result.Should().StartWith("SALE-");
        result.Should().Match("SALE-*");
        // The fallback uses timestamp, so it won't be exactly predictable
    }

    /// <summary>
    /// Tests that GetNextSaleNumberAsync handles empty sale number.
    /// </summary>
    [Fact(DisplayName = "Given sale with empty sale number When getting next number Then returns SALE-000001")]
    public async Task GetNextSaleNumberAsync_EmptySaleNumber_ReturnsFirstNumber()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(1);
        sale.SaleNumber = string.Empty;
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // When
        var result = await _repository.GetNextSaleNumberAsync();

        // Then
        result.Should().Be("SALE-000001");
    }

    /// <summary>
    /// Tests that GetBySaleNumberAsync returns null for non-existent sale number.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale number When getting by sale number Then returns null")]
    public async Task GetBySaleNumberAsync_NonExistentSaleNumber_ReturnsNull()
    {
        // When
        var result = await _repository.GetBySaleNumberAsync("SALE-999999");

        // Then
        result.Should().BeNull();
    }

    /// <summary>
    /// Tests that CancelItemAsync throws exception when sale not found.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale ID When cancelling item Then throws InvalidOperationException")]
    public async Task CancelItemAsync_NonExistentSale_ThrowsInvalidOperationException()
    {
        // Given
        var nonExistentSaleId = Guid.NewGuid();
        var itemId = Guid.NewGuid();

        // When
        var act = async () => await _repository.CancelItemAsync(nonExistentSaleId, itemId);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage($"*Sale with ID {nonExistentSaleId} not found*");
    }
}