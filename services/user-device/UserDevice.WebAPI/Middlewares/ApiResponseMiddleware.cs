using FluentValidation;
using UserDevice.WebAPI.DTOs;

namespace UserDevice.WebAPI.Middlewares
{
    public class ApiResponseMiddleware
    {
        private readonly RequestDelegate _next;

        public ApiResponseMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(
            HttpContext context,
            ILogger<ApiResponseMiddleware> logger)
        {
            try
            {
                await _next(context);
            }
            catch (ValidationException exception)
            {
                if (context.Response.HasStarted)
                    throw;

                var errors = exception.Errors
                    .Select(error => error.ErrorMessage)
                    .Distinct()
                    .ToList();

                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                await context.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail("Request validation failed.", errors));
            }
            catch (UnauthorizedAccessException)
            {
                if (context.Response.HasStarted)
                    throw;

                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail("Unauthorized."));
            }
            catch (Exception exception)
            {
                logger.LogError(exception, "Unhandled error while processing the request.");
                if (context.Response.HasStarted)
                    throw;

                context.Response.Clear();
                context.Response.StatusCode = StatusCodes.Status500InternalServerError;
                await context.Response.WriteAsJsonAsync(
                    ApiResponse<object>.Fail("An unexpected error occurred."));
            }
        }
    }
}
