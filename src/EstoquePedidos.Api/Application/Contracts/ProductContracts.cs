using System.ComponentModel.DataAnnotations;

namespace EstoquePedidos.Application.Contracts;

public sealed record CreateProductRequest(
    [property: Required, StringLength(120, MinimumLength = 2)] string Name,
    [property: Required, StringLength(40, MinimumLength = 2)] string Sku,
    [property: StringLength(500)] string? Description,
    [property: Range(typeof(decimal), "0.01", "999999999")] decimal Price,
    [property: Range(0, int.MaxValue)] int Stock);

public sealed record UpdateProductRequest(
    [property: Required, StringLength(120, MinimumLength = 2)] string Name,
    [property: Required, StringLength(40, MinimumLength = 2)] string Sku,
    [property: StringLength(500)] string? Description,
    [property: Range(typeof(decimal), "0.01", "999999999")] decimal Price,
    [property: Range(0, int.MaxValue)] int Stock);

public sealed record ProductResponse(
    Guid Id, string Name, string Sku, string? Description, decimal Price,
    int Stock, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
