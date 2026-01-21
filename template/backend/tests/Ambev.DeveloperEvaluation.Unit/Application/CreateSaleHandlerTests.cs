using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Ambev.DeveloperEvaluation.Unit.Application.TestData;
using AutoMapper;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using NSubstitute;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application;

/// <summary>
/// Contains unit tests for the <see cref="CreateSaleHandler"/> class.
/// </summary>
public class CreateSaleHandlerTests
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateSaleHandler> _logger;
    private readonly CreateSaleHandler _handler;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateSaleHandlerTests"/> class.
    /// Sets up the test dependencies.
    /// </summary>
    public CreateSaleHandlerTests()
    {
        _saleRepository = Substitute.For<ISaleRepository>();
        _mapper = Substitute.For<IMapper>();
        _logger = Substitute.For<ILogger<CreateSaleHandler>>();
        _handler = new CreateSaleHandler(_saleRepository, _mapper, _logger);
    }

    /// <summary>
    /// Tests that a valid sale creation request is handled successfully.
    /// </summary>
    [Fact(DisplayName = "Given valid sale data When creating sale Then returns success response")]
    public async Task Handle_ValidRequest_ReturnsSuccessResponse()
    {
        // Given
        var command = CreateSaleHandlerTestData.GenerateValidCommand();
        var saleId = Guid.NewGuid();
        var saleNumber = "SALE-1234";
        
        var createdSale = new Sale
        {
            Id = saleId,
            SaleNumber = saleNumber,
            SaleDate = command.SaleDate,
            CustomerId = command.CustomerId,
            CustomerName = command.CustomerName,
            BranchId = command.BranchId,
            BranchName = command.BranchName,
            TotalAmount = 1000m
        };

        var result = new CreateSaleResult
        {
            Id = saleId,
            SaleNumber = saleNumber,
            TotalAmount = 1000m
        };

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
            .Returns(saleNumber);
        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(createdSale);
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
            .Returns(result);

        // When
        var createSaleResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createSaleResult.Should().NotBeNull();
        createSaleResult.Id.Should().Be(saleId);
        createSaleResult.SaleNumber.Should().Be(saleNumber);
        await _saleRepository.Received(1).GetNextSaleNumberAsync(Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that an invalid sale creation request throws a validation exception.
    /// </summary>
    [Fact(DisplayName = "Given invalid sale data When creating sale Then throws validation exception")]
    public async Task Handle_InvalidRequest_ThrowsValidationException()
    {
        // Given
        var command = CreateSaleHandlerTestData.GenerateInvalidCommand();

        // When
        var act = () => _handler.Handle(command, CancellationToken.None);

        // Then
        await act.Should().ThrowAsync<FluentValidation.ValidationException>();
    }

    /// <summary>
    /// Tests that when an idempotency key is provided and a sale already exists, the existing sale is returned.
    /// </summary>
    [Fact(DisplayName = "Given idempotency key with existing sale When creating sale Then returns existing sale")]
    public async Task Handle_WithIdempotencyKeyAndExistingSale_ReturnsExistingSale()
    {
        // Given
        var idempotencyKey = "test-idempotency-key-123";
        var command = CreateSaleHandlerTestData.GenerateValidCommandWithIdempotencyKey(idempotencyKey);
        var existingSaleId = Guid.NewGuid();
        
        var existingSale = new Sale
        {
            Id = existingSaleId,
            SaleNumber = "SALE-1234",
            IdempotencyKey = idempotencyKey,
            TotalAmount = 1000m
        };

        var result = new CreateSaleResult
        {
            Id = existingSaleId,
            SaleNumber = "SALE-1234",
            TotalAmount = 1000m
        };

        _saleRepository.GetByIdempotencyKeyAsync(idempotencyKey, Arg.Any<CancellationToken>())
            .Returns(existingSale);
        _mapper.Map<CreateSaleResult>(existingSale)
            .Returns(result);

        // When
        var createSaleResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createSaleResult.Should().NotBeNull();
        createSaleResult.Id.Should().Be(existingSaleId);
        await _saleRepository.Received(1).GetByIdempotencyKeyAsync(idempotencyKey, Arg.Any<CancellationToken>());
        await _saleRepository.DidNotReceive().GetNextSaleNumberAsync(Arg.Any<CancellationToken>());
        await _saleRepository.DidNotReceive().CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that when an idempotency key is provided but no sale exists, a new sale is created.
    /// </summary>
    [Fact(DisplayName = "Given idempotency key without existing sale When creating sale Then creates new sale")]
    public async Task Handle_WithIdempotencyKeyAndNoExistingSale_CreatesNewSale()
    {
        // Given
        var idempotencyKey = "test-idempotency-key-456";
        var command = CreateSaleHandlerTestData.GenerateValidCommandWithIdempotencyKey(idempotencyKey);
        var saleId = Guid.NewGuid();
        var saleNumber = "SALE-5678";
        
        var createdSale = new Sale
        {
            Id = saleId,
            SaleNumber = saleNumber,
            IdempotencyKey = idempotencyKey,
            TotalAmount = 1000m
        };

        var result = new CreateSaleResult
        {
            Id = saleId,
            SaleNumber = saleNumber,
            TotalAmount = 1000m
        };

        _saleRepository.GetByIdempotencyKeyAsync(idempotencyKey, Arg.Any<CancellationToken>())
            .Returns((Sale?)null);
        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
            .Returns(saleNumber);
        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(createdSale);
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
            .Returns(result);

        // When
        var createSaleResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createSaleResult.Should().NotBeNull();
        createSaleResult.Id.Should().Be(saleId);
        await _saleRepository.Received(1).GetByIdempotencyKeyAsync(idempotencyKey, Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).GetNextSaleNumberAsync(Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that when no idempotency key is provided, a new sale is created without checking for existing sales.
    /// </summary>
    [Fact(DisplayName = "Given command without idempotency key When creating sale Then creates new sale without idempotency check")]
    public async Task Handle_WithoutIdempotencyKey_CreatesNewSaleWithoutIdempotencyCheck()
    {
        // Given
        var command = CreateSaleHandlerTestData.GenerateValidCommand();
        command.IdempotencyKey = null; // Explicitly set to null
        var saleId = Guid.NewGuid();
        var saleNumber = "SALE-9999";
        
        var createdSale = new Sale
        {
            Id = saleId,
            SaleNumber = saleNumber,
            TotalAmount = 1000m
        };

        var result = new CreateSaleResult
        {
            Id = saleId,
            SaleNumber = saleNumber,
            TotalAmount = 1000m
        };

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
            .Returns(saleNumber);
        _saleRepository.CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>())
            .Returns(createdSale);
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
            .Returns(result);

        // When
        var createSaleResult = await _handler.Handle(command, CancellationToken.None);

        // Then
        createSaleResult.Should().NotBeNull();
        await _saleRepository.DidNotReceive().GetByIdempotencyKeyAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).GetNextSaleNumberAsync(Arg.Any<CancellationToken>());
        await _saleRepository.Received(1).CreateAsync(Arg.Any<Sale>(), Arg.Any<CancellationToken>());
    }

    /// <summary>
    /// Tests that items are added to the sale with discounts applied.
    /// </summary>
    [Fact(DisplayName = "Given command with items When creating sale Then items should be added with discounts applied")]
    public async Task Handle_WithItems_ItemsShouldBeAddedWithDiscountsApplied()
    {
        // Given
        var command = CreateSaleHandlerTestData.GenerateValidCommand();
        var saleId = Guid.NewGuid();
        var saleNumber = "SALE-1111";
        
        Sale? capturedSale = null;
        var createdSale = new Sale
        {
            Id = saleId,
            SaleNumber = saleNumber,
            TotalAmount = 1000m
        };

        var result = new CreateSaleResult
        {
            Id = saleId,
            SaleNumber = saleNumber,
            TotalAmount = 1000m
        };

        _saleRepository.GetNextSaleNumberAsync(Arg.Any<CancellationToken>())
            .Returns(saleNumber);
        _saleRepository.CreateAsync(Arg.Do<Sale>(s => capturedSale = s), Arg.Any<CancellationToken>())
            .Returns(createdSale);
        _mapper.Map<CreateSaleResult>(Arg.Any<Sale>())
            .Returns(result);

        // When
        await _handler.Handle(command, CancellationToken.None);

        // Then
        capturedSale.Should().NotBeNull();
        capturedSale!.Items.Should().HaveCount(command.Items.Count);
        
        // Verify that items have discounts applied (all items with quantity >= 4 should have discount > 0)
        foreach (var item in capturedSale.Items)
        {
            if (item.Quantity >= 4)
            {
                item.DiscountPercentage.Should().BeGreaterThan(0);
            }
            item.TotalAmount.Should().BeGreaterThan(0);
        }
    }
}
