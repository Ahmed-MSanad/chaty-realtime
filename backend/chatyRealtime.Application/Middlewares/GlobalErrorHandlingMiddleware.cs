using chatyRealtime.Application.GlobalExceptions;
using chatyRealtime.Domain.Shared;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace chatyRealtime.Application.Middlewares;

public class GlobalErrorHandlingMiddleware(ILogger<GlobalErrorHandlingMiddleware> _logger, RequestDelegate _next)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);

            if(context.Response.StatusCode == StatusCodes.Status404NotFound && !context.Response.HasStarted && context.Request.Path.StartsWithSegments("/api"))
            {
                await HandleNotFoundEndpointAsync(context);
            }
        }catch(Exception ex)
        {
            _logger.LogError(ex, "An unhandled exception occurred.");
            if (context.Response.HasStarted)
                throw;
            await HandleException(ex, context);
        }
    }

    private async Task HandleException(Exception ex, HttpContext context)
    {
        context.Response.ContentType = "application/json";
        var response = new ErrorDetails
        {
            ErrorMessage = ex switch
            {
                ValidationException => ex.Message,
                UnauthorizedException => ex.Message,
                NotFoundException => ex.Message,
                ConflictException => ex.Message,
                _ => "An unexpected error occurred. Please try again later."
            },
            Code = ex switch
            {
                ValidationException => "VALIDATION_ERROR",
                UnauthorizedException => "UNAUTHORIZED",
                NotFoundException => "NOT_FOUND",
                ConflictException => "CONFLICT",
                _ => "INTERNAL_SERVER_ERROR"
            },
            StatusCode = ex switch
            {
                NotFoundException => StatusCodes.Status404NotFound,
                UnauthorizedException => StatusCodes.Status401Unauthorized,
                ValidationException => StatusCodes.Status400BadRequest,
                ConflictException => StatusCodes.Status409Conflict,
                _ => StatusCodes.Status500InternalServerError
            }
        };
        
        if (ex is ValidationException validationException)
            response.Errors = validationException.Errors;

        context.Response.StatusCode = response.StatusCode;

        await context.Response.WriteAsJsonAsync(response);
    }

    private async Task HandleNotFoundEndpointAsync(HttpContext context)
    {
        context.Response.ContentType = "application/json";
        context.Response.StatusCode = StatusCodes.Status404NotFound;
        var response = new ErrorDetails
        {
            ErrorMessage = $"The endpoint {context.Request.Path} was not found!",
            Code = "ENDPOINT_NOT_FOUND",
            StatusCode = StatusCodes.Status404NotFound
        };
        await context.Response.WriteAsJsonAsync(response);
    }
}
