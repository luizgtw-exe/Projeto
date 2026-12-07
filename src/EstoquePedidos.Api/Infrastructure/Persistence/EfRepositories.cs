using EstoquePedidos.Application.Abstractions;
using EstoquePedidos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EstoquePedidos.Infrastructure.Persistence;

public sealed class UserRepository(AppDbContext database) : IUserRepository
{
    public Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken) =>
        database.Users.SingleOrDefaultAsync(user => user.Email == email.ToLower(), cancellationToken);

    public async Task AddAsync(AppUser user, CancellationToken cancellationToken)
    {
        database.Users.Add(user);
        await database.SaveChangesAsync(cancellationToken);
    }
}

public sealed class ProductRepository(AppDbContext database) : IProductRepository
{
    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken) =>
        await database.Products.AsNoTracking().OrderBy(product => product.Name).ToListAsync(cancellationToken);

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        database.Products.SingleOrDefaultAsync(product => product.Id == id, cancellationToken);

    public Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken) =>
        database.Products.SingleOrDefaultAsync(product => product.Sku == sku.ToUpper(), cancellationToken);

    public async Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken)
    {
        var idList = ids.Distinct().ToArray();
        return await database.Products.Where(product => idList.Contains(product.Id)).ToListAsync(cancellationToken);
    }

    public async Task AddAsync(Product product, CancellationToken cancellationToken)
    {
        database.Products.Add(product);
        await database.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => database.SaveChangesAsync(cancellationToken);

    public async Task DeleteAsync(Product product, CancellationToken cancellationToken)
    {
        database.Products.Remove(product);
        await database.SaveChangesAsync(cancellationToken);
    }
}

public sealed class OrderRepository(AppDbContext database) : IOrderRepository
{
    public async Task<IReadOnlyList<CustomerOrder>> GetByUserAsync(Guid userId, CancellationToken cancellationToken) =>
        await database.Orders.AsNoTracking().Include(order => order.Items)
            .Where(order => order.UserId == userId).OrderByDescending(order => order.CreatedAt)
            .ToListAsync(cancellationToken);

    public Task<CustomerOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        database.Orders.Include(order => order.Items)
            .SingleOrDefaultAsync(order => order.Id == id, cancellationToken);

    public async Task AddAsync(CustomerOrder order, CancellationToken cancellationToken)
    {
        database.Orders.Add(order);
        await database.SaveChangesAsync(cancellationToken);
    }

    public Task SaveChangesAsync(CancellationToken cancellationToken) => database.SaveChangesAsync(cancellationToken);
}

public sealed class EfTransactionManager(AppDbContext database) : ITransactionManager
{
    public async Task<ITransactionScope> BeginAsync(CancellationToken cancellationToken) =>
        new EfTransactionScope(await database.Database.BeginTransactionAsync(cancellationToken));

    private sealed class EfTransactionScope(Microsoft.EntityFrameworkCore.Storage.IDbContextTransaction transaction)
        : ITransactionScope
    {
        public Task CommitAsync(CancellationToken cancellationToken) => transaction.CommitAsync(cancellationToken);
        public ValueTask DisposeAsync() => transaction.DisposeAsync();
    }
}
