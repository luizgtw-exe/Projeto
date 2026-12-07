using EstoquePedidos.Domain.Entities;

namespace EstoquePedidos.Application.Abstractions;

public interface IUserRepository
{
    Task<AppUser?> GetByEmailAsync(string email, CancellationToken cancellationToken);
    Task AddAsync(AppUser user, CancellationToken cancellationToken);
}

public interface IProductRepository
{
    Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken cancellationToken);
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<Product?> GetBySkuAsync(string sku, CancellationToken cancellationToken);
    Task<IReadOnlyList<Product>> GetByIdsAsync(IEnumerable<Guid> ids, CancellationToken cancellationToken);
    Task AddAsync(Product product, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
    Task DeleteAsync(Product product, CancellationToken cancellationToken);
}

public interface IOrderRepository
{
    Task<IReadOnlyList<CustomerOrder>> GetByUserAsync(Guid userId, CancellationToken cancellationToken);
    Task<CustomerOrder?> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task AddAsync(CustomerOrder order, CancellationToken cancellationToken);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}

public interface ITokenService
{
    (string Token, DateTimeOffset ExpiresAt) CreateToken(AppUser user);
}

public interface ITransactionScope : IAsyncDisposable
{
    Task CommitAsync(CancellationToken cancellationToken);
}

public interface ITransactionManager
{
    Task<ITransactionScope> BeginAsync(CancellationToken cancellationToken);
}
