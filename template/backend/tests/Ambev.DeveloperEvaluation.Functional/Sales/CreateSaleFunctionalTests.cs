using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.ORM;
using Ambev.DeveloperEvaluation.ORM.Repositories;
using AutoMapper;
using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Xunit;

namespace Ambev.DeveloperEvaluation.Functional.Sales;

/// <summary>
/// Functional tests for CreateSale feature - end-to-end tests
/// </summary>
public class CreateSaleFunctionalTests : IDisposable
{
    private readonly DefaultContext _context;
    private readonly ISaleRepository _repository;
    private readonly CreateSaleHandler _handler;

    public CreateSaleFunctionalTests()
    {
        var options = new DbContextOptionsBuilder<DefaultContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        _context = new DefaultContext(options);
        _repository = new SaleRepository(_context);

        var mapper = new MapperConfiguration(cfg => cfg.AddProfile<CreateSaleProfile>()).CreateMapper();
        var logger = new LoggerFactory().CreateLogger<CreateSaleHandler>();
        _handler = new CreateSaleHandler(_repository, mapper, logger);
    }

    public void Dispose()
    {
        _context.Dispose();
    }

    /// <summary>
    /// Tests the complete flow of creating a sale with items and discounts
    /// </summary>
    [Fact(DisplayName = "Given valid sale command When creating sale Then applies discounts and saves correctly")]
    public async Task CreateSale_ValidCommand_AppliesDiscountsAndSaves()
    {
        // Given
        var command = new CreateSaleCommand
        {
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Functional Test Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Functional Test Branch",
            Items = new List<CreateSaleItemDto>
            {
                new() { ProductId = Guid.NewGuid(), ProductName = "Product 1", Quantity = 5, UnitPrice = 100 }, // 10% discount
                new() { ProductId = Guid.NewGuid(), ProductName = "Product 2", Quantity = 15, UnitPrice = 200 }  // 20% discount
            }
        };

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        var savedSale = await _repository.GetByIdAsync(result.Id);
        savedSale.Should().NotBeNull();
        savedSale!.Items.Should().HaveCount(2);
        
        // Verify discounts were applied
        var item1 = savedSale.Items.First(i => i.Quantity == 5);
        item1.DiscountPercentage.Should().Be(10);
        item1.DiscountAmount.Should().Be(50); // 5 * 100 * 0.10
        
        var item2 = savedSale.Items.First(i => i.Quantity == 15);
        item2.DiscountPercentage.Should().Be(20);
        item2.DiscountAmount.Should().Be(600); // 15 * 200 * 0.20
        
        // Verify total amount
        savedSale.TotalAmount.Should().BeGreaterThan(0);
    }
}