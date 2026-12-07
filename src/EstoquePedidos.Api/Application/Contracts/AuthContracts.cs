using System.ComponentModel.DataAnnotations;

namespace EstoquePedidos.Application.Contracts;

public sealed record RegisterRequest(
    [param: Required, StringLength(100, MinimumLength = 2)] string Name,
    [param: Required, EmailAddress, StringLength(254)] string Email,
    [param: Required, StringLength(128, MinimumLength = 8)] string Password);

public sealed record LoginRequest(
    [param: Required, EmailAddress] string Email,
    [param: Required] string Password);

public sealed record AuthResponse(string AccessToken, string TokenType, DateTimeOffset ExpiresAt, UserResponse User);
public sealed record UserResponse(Guid Id, string Name, string Email);
