using Ambev.DeveloperEvaluation.Application.Sales.CreateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

/// <summary>
/// Contains unit tests for the <see cref="CreateSaleProfile"/> AutoMapper profile.
/// </summary>
public class CreateSaleProfileTests
{
    private readonly IMapper _mapper;

    public CreateSaleProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<CreateSaleProfile>());
        _mapper = configuration.CreateMapper();
    }

    /// <summary>
    /// Tests that mapping from Sale to CreateSaleResult works correctly.
    /// </summary>
    [Fact(DisplayName = "Given Sale entity When mapping to CreateSaleResult Then maps correctly")]
    public void Map_SaleToCreateSaleResult_MapsCorrectly()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);
        sale.Id = Guid.NewGuid();
        sale.SaleNumber = "SALE-1234";
        sale.TotalAmount = 1000.50m;

        // When
        var result = _mapper.Map<CreateSaleResult>(sale);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        result.SaleNumber.Should().Be(sale.SaleNumber);
        result.TotalAmount.Should().Be(sale.TotalAmount);
    }
}
