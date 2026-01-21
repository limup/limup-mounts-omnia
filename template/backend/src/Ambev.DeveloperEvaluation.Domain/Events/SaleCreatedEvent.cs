using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Domain event raised when a sale is created.
/// This event can be used to notify other parts of the system about the sale creation.
/// </summary>
public class SaleCreatedEvent
{
    /// <summary>
    /// Gets the sale that was created.
    /// </summary>
    public Sale Sale { get; }

    /// <summary>
    /// Initializes a new instance of SaleCreatedEvent.
    /// </summary>
    /// <param name="sale">The sale that was created</param>
    public SaleCreatedEvent(Sale sale)
    {
        Sale = sale;
    }
}