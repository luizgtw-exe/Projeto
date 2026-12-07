using EstoquePedidos.Application.Contracts;

namespace EstoquePedidos.Application.Abstractions;

public interface IAuthService
{
    Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken);
    Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken);
}

public interface IProductService
{
    Task<IReadOnlyList<ProductResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<ProductResponse> GetByIdAsync(Guid id, CancellationToken cancellationToken);
    Task<ProductResponse> CreateAsync(CreateProductRequest request, CancellationToken cancellationToken);
    Task<ProductResponse> UpdateAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken);
    Task DeleteAsync(Guid id, CancellationToken cancellationToken);
}

public interface IOrderService
{
    Task<IReadOnlyList<OrderResponse>> GetAllAsync(Guid userId, CancellationToken cancellationToken);
    Task<OrderResponse> GetByIdAsync(Guid id, Guid userId, CancellationToken cancellationToken);
    Task<OrderResponse> CreateAsync(Guid userId, CreateOrderRequest request, CancellationToken cancellationToken);
    Task<OrderResponse> UpdateStatusAsync(Guid id, Guid userId, UpdateOrderStatusRequest request, CancellationToken cancellationToken);
}
