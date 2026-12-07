using System.ComponentModel.DataAnnotations;

namespace EstoquePedidos.Application.Contracts;

public sealed record CreateProductRequest(
    [param: Required, StringLength(120, MinimumLength = 2)] string Name,
    [param: Required, StringLength(40, MinimumLength = 2)] string Sku,
    [param: StringLength(500)] string? Description,
    [param: Range(typeof(decimal), "0.01", "999999999")] decimal Price,
    [param: Range(0, int.MaxValue)] int Stock);

public sealed record UpdateProductRequest(
    [param: Required, StringLength(120, MinimumLength = 2)] string Name,
    [param: Required, StringLength(40, MinimumLength = 2)] string Sku,
    [param: StringLength(500)] string? Description,
    [param: Range(typeof(decimal), "0.01", "999999999")] decimal Price,
    [param: Range(0, int.MaxValue)] int Stock);

public sealed record ProductResponse(
    Guid Id, string Name, string Sku, string? Description, decimal Price,
    int Stock, DateTimeOffset CreatedAt, DateTimeOffset UpdatedAt);
