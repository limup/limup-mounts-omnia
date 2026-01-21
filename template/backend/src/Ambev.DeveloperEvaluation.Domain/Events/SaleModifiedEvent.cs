using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Domain event raised when a sale is modified.
/// This event can be used to notify other parts of the system about the sale modification.
/// </summary>
public class SaleModifiedEvent
{
    /// <summary>
    /// Gets the sale that was modified.
    /// </summary>
    public Sale Sale { get; }

    /// <summary>
    /// Initializes a new instance of SaleModifiedEvent.
    /// </summary>
    /// <param name="sale">The sale that was modified</param>
    public SaleModifiedEvent(Sale sale)
    {
        Sale = sale;
    }
}