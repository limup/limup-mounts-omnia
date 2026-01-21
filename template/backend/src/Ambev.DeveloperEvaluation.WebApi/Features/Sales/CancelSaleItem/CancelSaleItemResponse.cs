namespace Ambev.DeveloperEvaluation.WebApi.Features.Sales.CancelSaleItem;

/// <summary>
/// Represents the response after successfully cancelling a sale item.
/// </summary>
public class CancelSaleItemResponse
{
    public Guid SaleId { get; set; }
    public Guid ItemId { get; set; }
    public decimal TotalAmount { get; set; }
    public bool IsCancelled { get; set; }
}