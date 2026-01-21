using Ambev.DeveloperEvaluation.Application.Sales.GetSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

/// <summary>
/// Contains unit tests for the <see cref="GetSaleProfile"/> AutoMapper profile.
/// </summary>
public class GetSaleProfileTests
{
    private readonly IMapper _mapper;

    public GetSaleProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<GetSaleProfile>());
        _mapper = configuration.CreateMapper();
    }

    /// <summary>
    /// Tests that mapping from Sale to GetSaleResult works correctly.
    /// </summary>
    [Fact(DisplayName = "Given Sale entity When mapping to GetSaleResult Then maps correctly")]
    public void Map_SaleToGetSaleResult_MapsCorrectly()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);
        sale.Id = Guid.NewGuid();
        sale.SaleNumber = "SALE-9999";
        sale.TotalAmount = 3000.25m;

        // When
        var result = _mapper.Map<GetSaleResult>(sale);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        result.SaleNumber.Should().Be(sale.SaleNumber);
        result.TotalAmount.Should().Be(sale.TotalAmount);
        result.Items.Should().HaveCount(sale.Items.Count);
    }
}
