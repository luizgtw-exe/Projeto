namespace EstoquePedidos.Domain.Errors;

public sealed class DomainException(string message, int statusCode = 400) : Exception(message)
{
    public int StatusCode { get; } = statusCode;

    public static DomainException BadRequest(string message) => new(message, 400);
    public static DomainException Forbidden(string message) => new(message, 403);
    public static DomainException NotFound(string message) => new(message, 404);
    public static DomainException Conflict(string message) => new(message, 409);
}
