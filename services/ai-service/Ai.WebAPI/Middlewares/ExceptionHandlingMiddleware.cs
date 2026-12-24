using Ai.Domain.Common;

namespace Ai.WebAPI.Middlewares;

public sealed class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (DomainException exception)
        {
            logger.LogInformation(exception, "AI service request validation failed.");
            await WriteErrorAsync(context, StatusCodes.Status400BadRequest, exception.Message);
        }
        catch (HttpRequestException exception)
        {
            logger.LogError(exception, "An external AI or storage provider request failed.");
            await WriteErrorAsync(
                context,
                StatusCodes.Status502BadGateway,
                "A required external provider is unavailable.");
        }
        catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception exception)
        {
            logger.LogError(exception, "An unhandled AI service error occurred.");
            await WriteErrorAsync(
                context,
                StatusCodes.Status500InternalServerError,
                "An unexpected error occurred.");
        }
    }

    private static async Task WriteErrorAsync(
        HttpContext context,
        int statusCode,
        string message)
    {
        if (context.Response.HasStarted)
        {
            throw new InvalidOperationException(
                "The response has already started and cannot be replaced.");
        }

        context.Response.StatusCode = statusCode;
        await context.Response.WriteAsJsonAsync(new
        {
            error = message,
            traceId = context.TraceIdentifier
        });
    }
}
