using EstoquePedidos.Domain.Entities;
using EstoquePedidos.Domain.Errors;
using Xunit;

namespace EstoquePedidos.Api.Tests;

public sealed class ProductDomainTests
{
    [Fact]
    public void RemoveStock_WhenQuantityExceedsAvailableStock_ThrowsConflict()
    {
        var product = new Product("Caneta", "CAN-01", null, 2.50m, 3);

        var exception = Assert.Throws<DomainException>(() => product.RemoveStock(4));

        Assert.Equal(409, exception.StatusCode);
        Assert.Equal(3, product.Stock);
    }
}
