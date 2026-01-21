using Ambev.DeveloperEvaluation.Application.Sales.CancelSale;
using Ambev.DeveloperEvaluation.Domain.Entities;
using Ambev.DeveloperEvaluation.Unit.Domain.Entities.TestData;
using AutoMapper;
using FluentAssertions;
using Xunit;

namespace Ambev.DeveloperEvaluation.Unit.Application.Profiles;

/// <summary>
/// Contains unit tests for the <see cref="CancelSaleProfile"/> AutoMapper profile.
/// </summary>
public class CancelSaleProfileTests
{
    private readonly IMapper _mapper;

    public CancelSaleProfileTests()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<CancelSaleProfile>());
        _mapper = configuration.CreateMapper();
    }

    /// <summary>
    /// Tests that mapping from Sale to CancelSaleResult works correctly.
    /// </summary>
    [Fact(DisplayName = "Given Sale entity When mapping to CancelSaleResult Then maps correctly")]
    public void Map_SaleToCancelSaleResult_MapsCorrectly()
    {
        // Given
        var sale = SaleTestData.GenerateCancelledSale();
        sale.Id = Guid.NewGuid();
        sale.SaleNumber = "SALE-CANCEL";

        // When
        var result = _mapper.Map<CancelSaleResult>(sale);

        // Then
        result.Should().NotBeNull();
        result.Id.Should().Be(sale.Id);
        result.IsCancelled.Should().Be(sale.IsCancelled);
    }
}
