using EstoquePedidos.Application.Abstractions;
using EstoquePedidos.Application.Contracts;
using EstoquePedidos.Domain.Entities;
using EstoquePedidos.Domain.Errors;
using Microsoft.AspNetCore.Identity;

namespace EstoquePedidos.Application.Services;

public sealed class AuthService(
    IUserRepository users,
    IPasswordHasher<AppUser> passwordHasher,
    ITokenService tokens) : IAuthService
{
    public async Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim().ToLowerInvariant();
        if (await users.GetByEmailAsync(email, cancellationToken) is not null)
            throw DomainException.Conflict("Já existe uma conta com este e-mail.");

        var user = new AppUser(request.Name, email, string.Empty);
        var hashedUser = new AppUser(request.Name, email,
            passwordHasher.HashPassword(user, request.Password));
        await users.AddAsync(hashedUser, cancellationToken);
        return CreateResponse(hashedUser);
    }

    public async Task<AuthResponse> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var user = await users.GetByEmailAsync(request.Email.Trim(), cancellationToken)
            ?? throw new DomainException("E-mail ou senha inválidos.", 401);
        var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (result == PasswordVerificationResult.Failed)
            throw new DomainException("E-mail ou senha inválidos.", 401);
        return CreateResponse(user);
    }

    private AuthResponse CreateResponse(AppUser user)
    {
        var (token, expiresAt) = tokens.CreateToken(user);
        return new AuthResponse(token, "Bearer", expiresAt, new UserResponse(user.Id, user.Name, user.Email));
    }
}
