using AutoMapper;
using FluentValidation;
using MediatR;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Domain.Events;
using Ambev.DeveloperEvaluation.Domain.Repositories;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;

/// <summary>
/// Handler for processing UpdateSaleCommand requests.
/// </summary>
public class UpdateSaleHandler : IRequestHandler<UpdateSaleCommand, UpdateSaleResult>
{
    private readonly ISaleRepository _saleRepository;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateSaleHandler> _logger;

    /// <summary>
    /// Initializes a new instance of UpdateSaleHandler.
    /// </summary>
    /// <param name="saleRepository">The sale repository</param>
    /// <param name="mapper">The AutoMapper instance</param>
    /// <param name="logger">The logger instance</param>
    public UpdateSaleHandler(
        ISaleRepository saleRepository,
        IMapper mapper,
        ILogger<UpdateSaleHandler> logger)
    {
        _saleRepository = saleRepository;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>
    /// Handles the UpdateSaleCommand request.
    /// </summary>
    /// <param name="request">The UpdateSale command</param>
    /// <param name="cancellationToken">Cancellation token</param>
    /// <returns>The updated sale details</returns>
    public async Task<UpdateSaleResult> Handle(UpdateSaleCommand request, CancellationToken cancellationToken)
    {
        var validator = new UpdateSaleCommandValidator();
        var validationResult = await validator.ValidateAsync(request, cancellationToken);

        if (!validationResult.IsValid)
            throw new ValidationException(validationResult.Errors);

        var sale = await _saleRepository.GetByIdAsync(request.Id, cancellationToken);
        if (sale == null)
            throw new KeyNotFoundException($"Sale with ID {request.Id} not found");

        if (sale.IsCancelled)
            throw new InvalidOperationException("Cannot update a cancelled sale");

        // Create a detached sale object with updated data for the repository
        // This avoids tracking conflicts with the fetched entity
        var saleToUpdate = new Sale
        {
            Id = sale.Id,
            SaleNumber = sale.SaleNumber,
            SaleDate = request.SaleDate,
            CustomerId = request.CustomerId,
            CustomerName = request.CustomerName,
            BranchId = request.BranchId,
            BranchName = request.BranchName,
            IsCancelled = sale.IsCancelled,
            CreatedAt = sale.CreatedAt,
            UpdatedAt = DateTime.UtcNow
        };

        // Create items list (repository will handle proper update logic)
        foreach (var itemDto in request.Items)
        {
            var itemId = itemDto.Id ?? Guid.NewGuid();
            var item = new SaleItem
            {
                Id = itemId,
                SaleId = sale.Id,
                ProductId = itemDto.ProductId,
                ProductName = itemDto.ProductName,
                Quantity = itemDto.Quantity,
                UnitPrice = itemDto.UnitPrice
            };

            // Apply discount to calculate values (entity handles its own business logic)
            item.ApplyDiscount();
            saleToUpdate.Items.Add(item);
        }

        // Calculate total
        saleToUpdate.TotalAmount = saleToUpdate.Items.Sum(i => i.TotalAmount);

        // Update sale in repository (repository will handle proper item updates)
        var updatedSale = await _saleRepository.UpdateAsync(saleToUpdate, cancellationToken);

        // Log domain event (not publishing to message broker as per requirements)
        _logger.LogInformation(
            "Domain Event: SaleModified - SaleId: {SaleId}, SaleNumber: {SaleNumber}, Total: {Total}",
            updatedSale.Id,
            updatedSale.SaleNumber,
            updatedSale.TotalAmount);

        return _mapper.Map<UpdateSaleResult>(updatedSale);
    }
}