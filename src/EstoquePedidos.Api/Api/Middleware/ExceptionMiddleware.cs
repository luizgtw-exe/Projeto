using EstoquePedidos.Domain.Errors;
using Microsoft.EntityFrameworkCore;

namespace EstoquePedidos.Api.Middleware;

public sealed class ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainException exception)
        {
            await WriteProblemAsync(context, exception.StatusCode, exception.Message);
        }
        catch (DbUpdateException exception)
        {
            logger.LogWarning(exception, "Conflito ao persistir dados.");
            await WriteProblemAsync(context, StatusCodes.Status409Conflict,
                "Não foi possível concluir a operação. Verifique duplicidades e vínculos existentes.");
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "Erro inesperado na API.");
            await WriteProblemAsync(context, StatusCodes.Status500InternalServerError,
                "Ocorreu um erro interno. Tente novamente.");
        }
    }

    private static async Task WriteProblemAsync(HttpContext context, int status, string detail)
    {
        if (context.Response.HasStarted) return;
        context.Response.Clear();
        context.Response.StatusCode = status;
        context.Response.ContentType = "application/problem+json";
        await context.Response.WriteAsJsonAsync(new
        {
            type = "about:blank",
            title = status switch
            {
                400 => "Requisição inválida",
                401 => "Não autenticado",
                403 => "Sem permissão",
                404 => "Não encontrado",
                409 => "Conflito",
                _ => "Erro interno"
            },
            status,
            detail
        });
    }
}
