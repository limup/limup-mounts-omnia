using Ambev.DeveloperEvaluation.Application.Sales.UpdateSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

/// <summary>
/// Contains unit tests for the <see cref="UpdateSaleProfile"/> AutoMapper profile.
/// </summary>
public class UpdateSaleProfileTests
{
    private readonly IMapper _mapper;

    public UpdateSaleProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<UpdateSaleProfile>());
        _mapper = configuration.CreateMapper();
    }

    /// <summary>
    /// Tests that mapping from Sale to UpdateSaleResult works correctly.
    /// </summary>
    [Fact(DisplayName = "Given Sale entity When mapping to UpdateSaleResult Then maps correctly")]
    public void Map_SaleToUpdateSaleResult_MapsCorrectly()
    {
        // Given
        var sale = SaleTestData.GenerateValidSaleWithItems(2);
        sale.Id = Guid.NewGuid();
        sale.SaleNumber = "SALE-5678";
        sale.TotalAmount = 2000.75m;

        // When
        var result = _mapper.Map<UpdateSaleResult>(sale);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        result.TotalAmount.Should().Be(sale.TotalAmount);
    }
}
