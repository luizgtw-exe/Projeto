using EstoquePedidos.Application.Abstractions;
using EstoquePedidos.Application.Contracts;
using EstoquePedidos.Domain.Entities;
using EstoquePedidos.Domain.Errors;

namespace EstoquePedidos.Application.Services;

public sealed class ProductService(IProductRepository products) : IProductService
{
    public async Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await products.GetAllAsync(cancellationToken)).Select(ToResponse).ToArray();

    public async Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        ToResponse(await FindAsync(id, cancellationToken));

    public async Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        if (await products.GetBySkuAsync(request.Sku.Trim(), cancellationToken) is not null)
            throw DomainException.Conflict("Já existe um produto com este SKU.");
        var product = new Product(request.Name, request.Sku, request.Description, request.Price, request.Stock);
        await products.AddAsync(product, cancellationToken);
        return ToResponse(product);
    }

    public async Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken)
    {
        var product = await FindAsync(id, cancellationToken);
        var sameSkuProduct = await products.GetBySkuAsync(request.Sku.Trim(), cancellationToken);
        if (sameSkuProduct is not null && sameSkuProduct.Id != id)
            throw DomainException.Conflict("Já existe um produto com este SKU.");
        product.Update(request.Name, request.Sku, request.Description, request.Price, request.Stock);
        await products.SaveChangesAsync(cancellationToken);
        return ToResponse(product);
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken) =>
        await products.DeleteAsync(await FindAsync(id, cancellationToken), cancellationToken);

    private async Task<Product> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await products.GetByIdAsync(id, cancellationToken)
            ?? throw DomainException.NotFound("Produto não encontrado.");

    private static ProductResponse ToResponse(Product product) => new(
        product.Id, product.Name, product.Sku, product.Description, product.Price,
        product.Stock, product.CreatedAt, product.UpdatedAt);
}
