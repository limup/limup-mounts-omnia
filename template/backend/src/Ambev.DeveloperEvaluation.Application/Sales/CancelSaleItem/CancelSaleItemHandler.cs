using AutoMapper;
using FluentValidation;
using MediatR;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Ambev.DeveloperEvaluation.Application.Sales.CancelSaleItem;

/// <summary>
/// Handler for processing CancelSaleItemCommand requests.
/// </summary>
public class CancelSaleItemHandler : IRequestHandler<CancelSaleItemCommand, CancelSaleItemResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<CancelSaleItemHandler> _logger;

    /// <summary>
    /// Initializes a new instance of CancelSaleItemHandler.
    /// </summary>
    /// <param name="saleRepository">The sale repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    /// <param name="logger">The logger instance</param>
    public CancelSaleItemHandler(
        ISaleRepository saleRepository,
        IMapper mapper,
        ILogger<CancelSaleItemHandler> logger)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Handles the CancelSaleItemCommand request.
    /// </summary>
    /// <param name="request">The CancelSaleItem command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The result of cancelling the item</returns>
    public async Task<CancelSaleItemResult> Handle(CancelSaleItemCommand request, CancellationToken cancellationToken)
    {
        var validator = new CancelSaleItemValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        // Cancel the item using repository (repository handles validation and avoids tracking conflicts)
        var updatedSale = await _saleRepository.CancelItemAsync(request.SaleId, request.ItemId, cancellationToken);

        // Get the cancelled item from the updated sale
        var item = updatedSale.Items.FirstOrDefault(i => i.Id == request.ItemId);
        if (item == null)
            throw new KeyNotFoundException($"Item with ID {request.ItemId} not found in sale");

        // Log domain event (not publishing to message broker as per requirements)
        _logger.LogInformation(
            "Domain Event: ItemCancelled - SaleId: {SaleId}, ItemId: {ItemId}, ProductName: {ProductName}",
            updatedSale.Id,
            item.Id,
            item.ProductName);

        return new CancelSaleItemResult
        {
            SaleId = updatedSale.Id,
            ItemId = item.Id,
            TotalAmount = updatedSale.TotalAmount,
            IsCancelled = item.IsCancelled
        };
    }
}