using System.ComponentModel.DataAnnotations;
using EstoquePedidos.Domain.Entities;

namespace EstoquePedidos.Application.Contracts;

public sealed record CreateOrderRequest([property: Required, MinLength(1)] IReadOnlyList<CreateOrderItemRequest> Items);
public sealed record CreateOrderItemRequest([property: Required] Guid ProductId, [property: Range(1, 10000)] int Quantity);
public sealed record UpdateOrderStatusRequest([property: Required] OrderStatus Status);
public sealed record OrderItemResponse(Guid ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal Subtotal);
public sealed record OrderResponse(Guid Id, Guid UserId, OrderStatus Status, decimal Total, DateTimeOffset CreatedAt, IReadOnlyList<OrderItemResponse> Items);
