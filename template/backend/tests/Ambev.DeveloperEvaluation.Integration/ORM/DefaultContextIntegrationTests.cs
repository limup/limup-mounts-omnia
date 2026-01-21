using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Enums;
using Ambev.DeveloperEvaluation.ORM;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace Ambev.DeveloperEvaluation.Integration.ORM;

/// <summary>
/// Integration tests for DefaultContext
/// </summary>
public class DefaultContextIntegrationTests : IDisposable
{
    private readonly DefaultContext _context;

    public DefaultContextIntegrationTests()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new DefaultContext(options);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Tests that DefaultContext can be created and OnModelCreating is executed
    /// </summary>
    [Fact(DisplayName = "Given DefaultContext When created Then OnModelCreating configures entities")]
    public void DefaultContext_OnModelCreating_ConfiguresEntities()
    {
        // Given & When
        var context = new DefaultContext(
            new DbContextOptionsBuilder<DefaultContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options);

        // Then - Verify that context is created and model is configured
        context.Should().NotBeNull();
        context.Model.FindEntityType(typeof(User)).Should().NotBeNull();
        context.Model.FindEntityType(typeof(Sale)).Should().NotBeNull();
        context.Model.FindEntityType(typeof(SaleItem)).Should().NotBeNull();

        context.Dispose();
    }

    /// <summary>
    /// Tests that entities can be saved to the database
    /// </summary>
    [Fact(DisplayName = "Given entities When saving Then persists to database")]
    public async Task DefaultContext_SaveEntities_PersistsToDatabase()
    {
        // Given
        var user = new User
        {
            Id = Guid.NewGuid(),
            Username = "testuser",
            Password = "Test@123",
            Email = "test@example.com",
            Phone = "+5511999999999",
            Status = UserStatus.Active,
            Role = UserRole.Customer
        };

        var sale = new Sale
        {
            Id = Guid.NewGuid(),
            SaleNumber = "SALE-000001",
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Test Branch"
        };

        var item1 = new SaleItem
        {
            Id = Guid.NewGuid(),
            SaleId = sale.Id,
            ProductId = Guid.NewGuid(),
            ProductName = "Product 1",
            Quantity = 5,
            UnitPrice = 100
        };

        var item2 = new SaleItem
        {
            Id = Guid.NewGuid(),
            SaleId = sale.Id,
            ProductId = Guid.NewGuid(),
            ProductName = "Product 2",
            Quantity = 10,
            UnitPrice = 200
        };

        sale.Items.Add(item1);
        sale.Items.Add(item2);

        // When
        _context.Users.Add(user);
        _context.Sales.Add(sale);
        await _context.SaveChangesAsync();

        // Then
        var savedUser = await _context.Users.FindAsync(user.Id);
        var savedSale = await _context.Sales.Include(s => s.Items).FirstOrDefaultAsync(s => s.Id == sale.Id);
        
        savedUser.Should().NotBeNull();
        savedSale.Should().NotBeNull();
        savedSale!.Items.Should().HaveCount(2);
    }
}