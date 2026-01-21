using Ambev.DeveloperEvaluation.Domain.Entities;

namespace Ambev.DeveloperEvaluation.Domain.Events;

/// <summary>
/// Domain event raised when a sale is cancelled.
/// This event can be used to notify other parts of the system about the sale cancellation.
/// </summary>
public class SaleCancelledEvent
{
    /// <summary>
    /// Gets the sale that was cancelled.
    /// </summary>
    public Sale Sale { get; }

    /// <summary>
    /// Initializes a new instance of SaleCancelledEvent.
    /// </summary>
    /// <param name="sale">The sale that was cancelled</param>
    public SaleCancelledEvent(Sale sale)
    {
        Sale = sale;
    }
}