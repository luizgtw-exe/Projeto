using EstoquePedidos.Domain.Errors;

namespace EstoquePedidos.Domain.Entities;

public sealed class Product
{
    private Product() { }

    public Product(string name, string sku, string? description, decimal price, int stock)
    {
        Validate(name, sku, price, stock);
        Id = Guid.NewGuid();
        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Description = description?.Trim();
        Price = price;
        Stock = stock;
        CreatedAt = DateTimeOffset.UtcNow;
        UpdatedAt = CreatedAt;
    }

    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Sku { get; private set; } = string.Empty;
    public string? Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTimeOffset CreatedAt { get; private set; }
    public DateTimeOffset UpdatedAt { get; private set; }

    public void Update(string name, string sku, string? description, decimal price, int stock)
    {
        Validate(name, sku, price, stock);
        Name = name.Trim();
        Sku = sku.Trim().ToUpperInvariant();
        Description = description?.Trim();
        Price = price;
        Stock = stock;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void RemoveStock(int quantity)
    {
        if (quantity <= 0) throw DomainException.BadRequest("A quantidade deve ser maior que zero.");
        if (Stock < quantity) throw DomainException.Conflict($"Estoque insuficiente para o produto {Sku}.");
        Stock -= quantity;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    public void AddStock(int quantity)
    {
        if (quantity <= 0) throw DomainException.BadRequest("A quantidade deve ser maior que zero.");
        Stock += quantity;
        UpdatedAt = DateTimeOffset.UtcNow;
    }

    private static void Validate(string name, string sku, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name)) throw DomainException.BadRequest("O nome do produto é obrigatório.");
        if (string.IsNullOrWhiteSpace(sku)) throw DomainException.BadRequest("O SKU do produto é obrigatório.");
        if (price <= 0) throw DomainException.BadRequest("O preço deve ser maior que zero.");
        if (stock < 0) throw DomainException.BadRequest("O estoque não pode ser negativo.");
    }
}
