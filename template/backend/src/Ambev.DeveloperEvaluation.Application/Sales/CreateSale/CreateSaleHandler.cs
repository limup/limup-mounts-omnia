using AutoMapper;
using FluentValidation;
using MediatR;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.Extensions.Logging;

namespace Ambev.DeveloperEvaluation.Application.Sales.CreateSale;

/// <summary>
/// Handler for processing CreateSaleCommand requests.
/// </summary>
public class CreateSaleHandler : IRequestHandler<CreateSaleCommand, CreateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateSaleHandler> _logger;

    /// <summary>
    /// Initializes a new instance of CreateSaleHandler.
    /// </summary>
    /// <param name="saleRepository">The sale repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    /// <param name="logger">The logger instance</param>
    public CreateSaleHandler(
        ISaleRepository saleRepository,
        IMapper mapper,
        ILogger<CreateSaleHandler> logger)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Handles the CreateSaleCommand request.
    /// </summary>
    /// <param name="request">The CreateSale command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The created sale details</returns>
    public async Task<CreateSaleResult> Handle(CreateSaleCommand request, CancellationToken cancellationToken)
    {
        var validator = new CreateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        // Check for idempotency - if key is provided, check if sale already exists
        if (!string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var existingSale = await _saleRepository.GetByIdempotencyKeyAsync(request.IdempotencyKey, cancellationToken);
            if (existingSale != null)
            {
                _logger.LogInformation(
                    "Idempotency: Sale with IdempotencyKey '{IdempotencyKey}' already exists. Returning existing sale {SaleId}",
                    request.IdempotencyKey,
                    existingSale.Id);
                
                return _mapper.Map<CreateSaleResult>(existingSale);
            }
        }

        // Get next sale number
        var saleNumber = await _saleRepository.GetNextSaleNumberAsync(cancellationToken);

        // Map command to entity
        var sale = new Sale
        {
            SaleNumber = saleNumber,
            SaleDate = request.SaleDate,
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName,
            BranchId = request.BranchId,
            BranchName = request.BranchName,
            IdempotencyKey = request.IdempotencyKey
        };

        // Add items to sale
        foreach (var itemDto in request.Items)
        {
            var item = new SaleItem
            {
                ProductId = itemDto.ProductId,
                ProductName = itemDto.ProductName,
                Quantity = itemDto.Quantity,
                UnitPrice = itemDto.UnitPrice
            };

            sale.AddItem(item);
        }

        // Apply discounts and calculate totals (already applied in AddItem, but recalculate total)
        sale.ApplyDiscounts();

        // Create sale in repository
        var createdSale = await _saleRepository.CreateAsync(sale, cancellationToken);

        // Log domain event (not publishing to message broker as per requirements)
        _logger.LogInformation(
            "Domain Event: SaleCreated - SaleId: {SaleId}, SaleNumber: {SaleNumber}, Total: {Total}",
            createdSale.Id,
            createdSale.SaleNumber,
            createdSale.TotalAmount);

        return _mapper.Map<CreateSaleResult>(createdSale);
    }
}