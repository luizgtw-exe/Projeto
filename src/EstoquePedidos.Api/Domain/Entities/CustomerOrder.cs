using EstoquePedidos.Domain.Errors;

namespace EstoquePedidos.Domain.Entities;

public sealed class CustomerOrder
{
    private CustomerOrder() { }

    public CustomerOrder(Guid userId, IReadOnlyCollection<OrderItem> items)
    {
        if (items.Count == 0) throw DomainException.BadRequest("O pedido precisa ter ao menos um item.");
        Id = Guid.NewGuid();
        UserId = userId;
        Items = items.ToList();
        Total = Items.Sum(item => item.Subtotal);
        Status = OrderStatus.Pending;
        CreatedAt = DateTimeOffset.UtcNow;
    }

    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public OrderStatus Status { get; private set; }
    public decimal Total { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public List<OrderItem> Items { get; private set; } = [];

    public bool SetStatus(OrderStatus newStatus)
    {
        if (Status == newStatus) return false;
        if (Status != OrderStatus.Pending)
            throw DomainException.Conflict("Somente pedidos pendentes podem mudar de status.");
        if (newStatus == OrderStatus.Pending)
            throw DomainException.BadRequest("O pedido já está pendente.");
        Status = newStatus;
        return newStatus == OrderStatus.Cancelled;
    }
}
