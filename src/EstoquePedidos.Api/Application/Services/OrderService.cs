using EstoquePedidos.Application.Abstractions;
using EstoquePedidos.Application.Contracts;
using EstoquePedidos.Domain.Entities;
using EstoquePedidos.Domain.Errors;

namespace EstoquePedidos.Application.Services;

public sealed class OrderService(
    ITransactionManager transactions,
    IProductRepository products,
    IOrderRepository orders) : IOrderService
{
    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(Guid userId, CancellationToken cancellationToken) =>
        (await orders.GetByUserAsync(userId, cancellationToken)).Select(ToResponse).ToArray();

    public async Task<OrderResponse> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken) =>
        ToResponse(await FindAsync(id, userId, cancellationToken));

    public async Task<OrderResponse> CreateAsync(Guid userId, CreateOrderRequest request, CancellationToken cancellationToken)
    {
        if (request.Items.Count == 0) throw DomainException.BadRequest("O pedido precisa ter ao menos um item.");
        if (request.Items.Any(item => item.Quantity <= 0))
            throw DomainException.BadRequest("A quantidade de cada item deve ser maior que zero.");

        await using var transaction = await transactions.BeginAsync(cancellationToken);
        var productIds = request.Items.Select(item => item.ProductId).Distinct().ToArray();
        var productList = await products.GetByIdsAsync(productIds, cancellationToken);
        if (productList.Count != productIds.Length) throw DomainException.NotFound("Um ou mais produtos não foram encontrados.");
        var productMap = productList.ToDictionary(product => product.Id);
        var items = new List<OrderItem>();
        foreach (var requestItem in request.Items)
        {
            var product = productMap[requestItem.ProductId];
            product.RemoveStock(requestItem.Quantity);
            items.Add(new OrderItem(product.Id, product.Name, requestItem.Quantity, product.Price));
        }

        var order = new CustomerOrder(userId, items);
        await orders.AddAsync(order, cancellationToken);
        await transaction.CommitAsync(cancellationToken);
        return ToResponse(order);
    }

    public async Task<OrderResponse> UpdateStatusAsync(Guid id, Guid userId, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        var order = await FindAsync(id, userId, cancellationToken);
        var restoreStock = order.SetStatus(request.Status);
        if (restoreStock)
        {
            foreach (var item in order.Items)
            {
                var product = await products.GetByIdAsync(item.ProductId, cancellationToken);
                product?.AddStock(item.Quantity);
            }
        }
        await orders.SaveChangesAsync(cancellationToken);
        return ToResponse(order);
    }

    private async Task<CustomerOrder> FindAsync(Guid id, Guid userId, CancellationToken cancellationToken)
    {
        var order = await orders.GetByIdAsync(id, cancellationToken)
            ?? throw DomainException.NotFound("Pedido não encontrado.");
        if (order.UserId != userId)
            throw DomainException.Forbidden("Você não tem permissão para acessar este pedido.");
        return order;
    }

    private static OrderResponse ToResponse(CustomerOrder order) => new(
        order.Id, order.UserId, order.Status, order.Total, order.CreatedAt,
        order.Items.Select(item => new OrderItemResponse(
            item.ProductId, item.ProductName, item.Quantity, item.UnitPrice, item.Subtotal)).ToArray());
}
