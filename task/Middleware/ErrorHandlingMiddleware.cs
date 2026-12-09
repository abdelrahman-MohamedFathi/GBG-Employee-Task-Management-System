using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;

namespace task.Middleware
{
    public class ErrorHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlingMiddleware> _logger;

        public ErrorHandlingMiddleware(RequestDelegate next, ILogger<ErrorHandlingMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);

                if (context.Response.StatusCode == (int)HttpStatusCode.NotFound)
                {
                    await HandleCustomErrorAsync(context, HttpStatusCode.NotFound, "The resource was not found.");
                }
                else if (context.Response.StatusCode == (int)HttpStatusCode.Unauthorized)
                {
                    await HandleCustomErrorAsync(context, HttpStatusCode.Unauthorized, "You are not authorized.");
                }
                else if (context.Response.StatusCode == (int)HttpStatusCode.Forbidden)
                {
                    await HandleCustomErrorAsync(context, HttpStatusCode.Forbidden, "Access denied.");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception caught!");
                await HandleExceptionAsync(context, ex);
            }
        }

        private bool IsApiRequest(HttpContext context)
        {
            return context.Request.Path.StartsWithSegments("/api") ||
                   context.Request.Headers["Accept"].ToString().Contains("application/json");
        }

        private async Task HandleCustomErrorAsync(HttpContext context, HttpStatusCode statusCode, string message)
        {
            if (context.Response.HasStarted) return;

            context.Response.Clear();
            context.Response.StatusCode = (int)statusCode;

            if (IsApiRequest(context))
            {
                context.Response.ContentType = "application/json";
                var result = JsonSerializer.Serialize(new
                {
                    success = false,
                    error = message
                });
                await context.Response.WriteAsync(result);
            }
            else
            {
                context.Request.Path = "/Home/Error";
                context.Items["ErrorCode"] = (int)statusCode;
                context.Items["ErrorMessage"] = message;
                await _next(context);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            if (context.Response.HasStarted) return;

            context.Response.Clear();
            context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

            if (IsApiRequest(context))
            {
                context.Response.ContentType = "application/json";
                var result = JsonSerializer.Serialize(new
                {
                    success = false,
                    error = "Internal Server Error",
                    detail = ex.Message
                });
                await context.Response.WriteAsync(result);
            }
            else
            {
                context.Request.Path = "/Home/Error";
                context.Items["ErrorCode"] = 500;
                context.Items["ErrorMessage"] = "Internal Server Error";
                await _next(context);
            }
        }
    }
}
