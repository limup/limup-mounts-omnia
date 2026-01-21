using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="UpdateSaleHandler"/> class.
/// </summary>
public class UpdateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateSaleHandler> _logger;
    private readonly UpdateSaleHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateSaleHandlerTests"/> class.
    /// Sets up the test dependencies.
    /// </summary>
    public UpdateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<UpdateSaleHandler>>();
        _handler = new UpdateSaleHandler(_saleRepository, _mapper, _logger);
    }

    /// <summary>
    /// Tests that a valid sale update request is handled successfully.
    /// </summary>
    [Fact(DisplayName = "Given valid sale data When updating sale Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        // Given
        var saleId = Guid.NewGuid();
        var existingSale = SaleTestData.GenerateValidSale();
        existingSale.Id = saleId;
        
        var command = new UpdateSaleCommand
        {
            Id = saleId,
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Updated Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Updated Branch",
            Items = new List<UpdateSaleItemDto>
            {
                new UpdateSaleItemDto
                {
                    Id = Guid.NewGuid(),
                    ProductId = Guid.NewGuid(),
                    ProductName = "Updated Product",
                    Quantity = 5,
                    UnitPrice = 100
                }
            }
        };

        var updatedSale = new Sale
        {
            Id = saleId,
            SaleNumber = existingSale.SaleNumber,
            TotalAmount = 450m
        };

        var result = new UpdateSaleResult
        {
            Id = saleId,
            TotalAmount = 450m
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
            .Returns(existingSale);
        _saleRepository.UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(updatedSale);
        _mapper.Map<UpdateSaleResult>(Arg.Any<Sale>())
            .Returns(result);

        // When
        var updateSaleResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        updateSaleResult.Should().NotBeNull();
        updateSaleResult.Id.Should().Be(saleId);
        await _saleRepository.Received(1).GetByIdAsync(saleId, Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).UpdateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that an invalid sale update request throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid sale data When updating sale Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = new UpdateSaleCommand(); // Empty command will fail validation

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    /// <summary>
    /// Tests that updating a non-existent sale throws a KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent sale When updating sale Then throws KeyNotFoundException")]
    public async Task Handle_NonExistentSale_ThrowsKeyNotFoundException()
    {
        // Given
        var saleId = Guid.NewGuid();
        var command = new UpdateSaleCommand
        {
            Id = saleId,
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch",
            Items = new List<UpdateSaleItemDto>
            {
                new UpdateSaleItemDto
                {
                    Id = Guid.NewGuid(),
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product",
                    Quantity = 5,
                    UnitPrice = 100
                }
            }
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
            .Returns((Sale?)null);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Sale with ID {saleId} not found");
    }

    /// <summary>
    /// Tests that updating a cancelled sale throws an InvalidOperationException.
    /// </summary>
    [Fact(DisplayName = "Given cancelled sale When updating sale Then throws InvalidOperationException")]
    public async Task Handle_CancelledSale_ThrowsInvalidOperationException()
    {
        // Given
        var saleId = Guid.NewGuid();
        var cancelledSale = SaleTestData.GenerateCancelledSale();
        cancelledSale.Id = saleId;
        
        var command = new UpdateSaleCommand
        {
            Id = saleId,
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch",
            Items = new List<UpdateSaleItemDto>
            {
                new UpdateSaleItemDto
                {
                    Id = Guid.NewGuid(),
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product",
                    Quantity = 5,
                    UnitPrice = 100
                }
            }
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
            .Returns(cancelledSale);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("Cannot update a cancelled sale");
    }

    /// <summary>
    /// Tests that items are updated with discounts applied.
    /// </summary>
    [Fact(DisplayName = "Given command with items When updating sale Then items should be updated with discounts applied")]
    public async Task Handle_WithItems_ItemsShouldBeUpdatedWithDiscountsApplied()
    {
        // Given
        var saleId = Guid.NewGuid();
        var existingSale = SaleTestData.GenerateValidSale();
        existingSale.Id = saleId;
        
        var command = new UpdateSaleCommand
        {
            Id = saleId,
            SaleDate = DateTime.UtcNow,
            CustomerId = Guid.NewGuid(),
            CustomerName = "Customer",
            BranchId = Guid.NewGuid(),
            BranchName = "Branch",
            Items = new List<UpdateSaleItemDto>
            {
                new UpdateSaleItemDto
                {
                    Id = Guid.NewGuid(),
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product 1",
                    Quantity = 5, // Should have 10% discount
                    UnitPrice = 100
                },
                new UpdateSaleItemDto
                {
                    Id = Guid.NewGuid(),
                    ProductId = Guid.NewGuid(),
                    ProductName = "Product 2",
                    Quantity = 15, // Should have 20% discount
                    UnitPrice = 50
                }
            }
        };

        Sale? capturedSale = null;
        var updatedSale = new Sale
        {
            Id = saleId,
            TotalAmount = 1200m
        };

        var result = new UpdateSaleResult
        {
            Id = saleId,
            TotalAmount = 1200m
        };

        _saleRepository.GetByIdAsync(saleId, Arg.Any<CancellationToken>())
            .Returns(existingSale);
        _saleRepository.UpdateAsync(Arg.Do<Sale>(s => capturedSale = s), Arg.Any<CancellationToken>())
            .Returns(updatedSale);
        _mapper.Map<UpdateSaleResult>(Arg.Any<Sale>())
            .Returns(result);

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        capturedSale.Should().NotBeNull();
        capturedSale!.Items.Should().HaveCount(command.Items.Count);
        
        // Verify that items have discounts applied
        var item1 = capturedSale.Items.First(i => i.Quantity == 5);
        item1.DiscountPercentage.Should().Be(10);
        
        var item2 = capturedSale.Items.First(i => i.Quantity == 15);
        item2.DiscountPercentage.Should().Be(20);
    }
}
