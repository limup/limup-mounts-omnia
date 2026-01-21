using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Bogus;

namespace Ambev.DeveloperEvaluation.Unit.Application.TestData;

/// <summary>
/// Provides methods for generating test data for CreateSaleHandler tests using the Bogus library.
/// This class centralizes all test data generation to ensure consistency across test cases.
/// </summary>
public static class CreateSaleHandlerTestData
{
    /// <summary>
    /// Generates a valid CreateSaleCommand with randomized data.
    /// </summary>
    /// <returns>A valid CreateSaleCommand</returns>
    public static CreateSaleCommand GenerateValidCommand()
    {
        var faker = new Faker();
        var command = new CreateSaleCommand
        {
            SaleDate = faker.Date.Recent(30),
            CustomerId = Guid.NewGuid(),
            CustomerName = faker.Person.FullName,
            BranchId = Guid.NewGuid(),
            BranchName = faker.Company.CompanyName(),
            Items = new List<CreateSaleItemDto>()
        };

        // Add 1-3 items to the command
        var itemCount = faker.Random.Int(1, 3);
        for (int i = 0; i < itemCount; i++)
        {
            command.Items.Add(new CreateSaleItemDto
            {
                ProductId = Guid.NewGuid(),
                ProductName = faker.Commerce.ProductName(),
                Quantity = faker.Random.Int(1, 20),
                UnitPrice = faker.Random.Decimal(10, 1000)
            });
        }

        return command;
    }

    /// <summary>
    /// Generates a valid CreateSaleCommand with a specific idempotency key.
    /// </summary>
    /// <param name="idempotencyKey">The idempotency key to use</param>
    /// <returns>A valid CreateSaleCommand with the specified idempotency key</returns>
    public static CreateSaleCommand GenerateValidCommandWithIdempotencyKey(string idempotencyKey)
    {
        var command = GenerateValidCommand();
        command.IdempotencyKey = idempotencyKey;
        return command;
    }

    /// <summary>
    /// Generates an invalid CreateSaleCommand (empty command).
    /// Useful for testing validation scenarios.
    /// </summary>
    /// <returns>An invalid CreateSaleCommand</returns>
    public static CreateSaleCommand GenerateInvalidCommand()
    {
        return new CreateSaleCommand();
    }
}
