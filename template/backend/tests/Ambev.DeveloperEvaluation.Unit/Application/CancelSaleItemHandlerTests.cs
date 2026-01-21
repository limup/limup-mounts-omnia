using Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;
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
/// Contains unit tests for the <see cref="CancelSaleItemHandler"/> class.
/// </summary>
public class CancelSaleItemHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CancelSaleItemHandler> _logger;
    private readonly CancelSaleItemHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="CancelSaleItemHandlerTests"/> class.
    /// Sets up the test dependencies.
    /// </summary>
    public CancelSaleItemHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CancelSaleItemHandler>>();
        _handler = new CancelSaleItemHandler(_saleRepository, _mapper, _logger);
    }

    /// <summary>
    /// Tests that a valid sale item cancellation request is handled successfully.
    /// </summary>
    [Fact(DisplayName = "Given valid sale and item ID When cancelling item Then returns cancelled item result")]
    public async Task Handle_ValidRequest_ReturnsCancelledItemResult()
    {
        // Given
        var saleId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        
        var sale = SaleTestData.GenerateValidSale();
        sale.Id = saleId;
        var item = SaleItemTestData.GenerateValidSaleItem();
        item.Id = itemId;
        item.SaleId = saleId;
        sale.Items.Add(item);
        
        var command = new CancelSaleItemCommand
        {
            SaleId = saleId,
            ItemId = itemId
        };

        var updatedSale = new Sale
        {
            Id = saleId,
            Items = new List<SaleItem>
            {
                new SaleItem
                {
                    Id = itemId,
                    IsCancelled = true,
                    ProductName = item.ProductName
                }
            },
            TotalAmount = 0m
        };

        _saleRepository.CancelItemAsync(saleId, itemId, Arg.Any<CancellationToken>())
            .Returns(updatedSale);

        // When
        var result = await _handler.Handle(command, CancellationToken.None);

        // Then
        result.Should().NotBeNull();
        result.SaleId.Should().Be(saleId);
        result.ItemId.Should().Be(itemId);
        result.IsCancelled.Should().BeTrue();
        await _saleRepository.Received(1).CancelItemAsync(saleId, itemId, Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that an invalid sale item cancellation request throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid command When cancelling item Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = new CancelSaleItemCommand(); // Empty command will fail validation

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    /// <summary>
    /// Tests that cancelling an item that doesn't exist throws a KeyNotFoundException.
    /// </summary>
    [Fact(DisplayName = "Given non-existent item When cancelling item Then throws KeyNotFoundException")]
    public async Task Handle_NonExistentItem_ThrowsKeyNotFoundException()
    {
        // Given
        var saleId = Guid.NewGuid();
        var itemId = Guid.NewGuid();
        
        var command = new CancelSaleItemCommand
        {
            SaleId = saleId,
            ItemId = itemId
        };

        var updatedSale = new Sale
        {
            Id = saleId,
            Items = new List<SaleItem>() // Empty items list
        };

        _saleRepository.CancelItemAsync(saleId, itemId, Arg.Any<CancellationToken>())
            .Returns(updatedSale);

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<KeyNotFoundException>()
            .WithMessage($"Item with ID {itemId} not found in sale");
    }
}
