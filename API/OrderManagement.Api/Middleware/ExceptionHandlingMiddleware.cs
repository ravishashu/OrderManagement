using OrderManagement.Domain.Exceptions;
using System.Net;

namespace OrderManagement.Api.Middleware;

public sealed class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(
        RequestDelegate next,
        ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (OrderNotFoundException ex)
        {
            _logger.LogWarning(ex, "Order not found.");
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.NotFound,
                "Order not found",
                ex.Message);
        }
        catch (InvalidOrderException ex)
        {
            _logger.LogWarning(ex, "Invalid order.");
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.BadRequest,
                "Invalid order",
                ex.Message);
        }
        catch (InvalidOrderItemException ex)
        {
            _logger.LogWarning(ex, "Invalid order item.");
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.BadRequest,
                "Invalid order item",
                ex.Message);
        }
        catch (DomainException ex)
        {
            _logger.LogWarning(ex, "Domain exception occurred.");
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.BadRequest,
                "Domain error",
                ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception.");
            await WriteProblemDetailsAsync(
                context,
                HttpStatusCode.InternalServerError,
                "Internal server error",
                "An unexpected error occurred.");
        }
    }

    private static async Task WriteProblemDetailsAsync(
        HttpContext context,
        HttpStatusCode statusCode,
        string title,
        string detail)
    {
        context.Response.StatusCode = (int)statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            title,
            status = (int)statusCode,
            detail
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}