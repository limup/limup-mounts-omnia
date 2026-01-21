using Ambev.DeveloperEvaluation.Domain.Entities;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;

/// <summary>
/// Provides methods for generating test data for Sale entities using the Bogus library.
/// This class centralizes all test data generation to ensure consistency
/// across test cases and provide both valid and invalid data scenarios.
/// </summary>
public static class SaleTestData
{
    /// <summary>
    /// Configures the Faker to generate valid Sale entities.
    /// The generated sales will have valid:
    /// - SaleNumber (sequential identifier)
    /// - SaleDate (recent date)
    /// - CustomerId and CustomerName
    /// - BranchId and BranchName
    /// - TotalAmount (calculated from items)
    /// </summary>
    private static readonly Faker<Sale> SaleFaker = new Faker<Sale>()
        .RuleFor(s => s.Id, f => Guid.NewGuid())
        .RuleFor(s => s.SaleNumber, f => $"SALE-{f.Random.Int(1000, 9999)}")
        .RuleFor(s => s.SaleDate, f => f.Date.Recent(30))
        .RuleFor(s => s.CustomerId, f => Guid.NewGuid())
        .RuleFor(s => s.CustomerName, f => f.Person.FullName)
        .RuleFor(s => s.BranchId, f => Guid.NewGuid())
        .RuleFor(s => s.BranchName, f => f.Company.CompanyName())
        .RuleFor(s => s.TotalAmount, 0)
        .RuleFor(s => s.IsCancelled, false)
        .RuleFor(s => s.CreatedAt, f => f.Date.Recent(30))
        .RuleFor(s => s.Items, new List<SaleItem>());

    /// <summary>
    /// Generates a valid Sale entity with randomized data.
    /// The generated sale will have all properties populated with valid values.
    /// </summary>
    /// <returns>A valid Sale entity with randomly generated data.</returns>
    public static Sale GenerateValidSale()
    {
        var sale = SaleFaker.Generate();
        sale.Items = new List<SaleItem>();
        return sale;
    }

    /// <summary>
    /// Generates a valid Sale entity with items.
    /// </summary>
    /// <param name="itemCount">The number of items to include in the sale</param>
    /// <returns>A valid Sale entity with items</returns>
    public static Sale GenerateValidSaleWithItems(int itemCount = 2)
    {
        var sale = GenerateValidSale();
        
        for (int i = 0; i < itemCount; i++)
        {
            var item = SaleItemTestData.GenerateValidSaleItem();
            item.SaleId = sale.Id;
            sale.Items.Add(item);
        }

        sale.ApplyDiscounts();
        return sale;
    }

    /// <summary>
    /// Generates a cancelled Sale entity.
    /// </summary>
    /// <returns>A cancelled Sale entity</returns>
    public static Sale GenerateCancelledSale()
    {
        var sale = GenerateValidSale();
        sale.IsCancelled = true;
        return sale;
    }

    /// <summary>
    /// Generates a valid customer identifier.
    /// </summary>
    /// <returns>A valid customer identifier</returns>
    public static Guid GenerateValidCustomerId()
    {
        return Guid.NewGuid();
    }

    /// <summary>
    /// Generates a valid branch identifier.
    /// </summary>
    /// <returns>A valid branch identifier</returns>
    public static Guid GenerateValidBranchId()
    {
        return Guid.NewGuid();
    }
}
