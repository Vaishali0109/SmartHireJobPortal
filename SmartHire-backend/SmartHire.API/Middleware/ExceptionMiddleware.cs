namespace SmartHire.API.Middleware
{
    using Microsoft.AspNetCore.Http;
    using Microsoft.Data.SqlClient;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Logging;
    using System.Net;
    using System.Text.Json;


    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (KeyNotFoundException ex)
            {
                await HandleExceptionAsync(context, ex, HttpStatusCode.NotFound);
            }
            catch (UnauthorizedAccessException ex)
            {
                await HandleExceptionAsync(context, ex, HttpStatusCode.Unauthorized);
            }
            catch (ArgumentException ex)
            {
                await HandleExceptionAsync(context, ex, HttpStatusCode.BadRequest);
            }
            catch (DbUpdateException ex) when (IsDuplicateKeyException(ex))
            {
                // 409 Conflict for duplicate application
                await HandleExceptionAsync(context, ex, HttpStatusCode.Conflict,
                    "You have already applied for this job.");
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, HttpStatusCode.InternalServerError);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, HttpStatusCode statusCode)
        {
            _logger.LogError(ex, "Unhandled exception caught in global middleware.");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var errorResponse = new
            {
                status = context.Response.StatusCode,
                error = statusCode.ToString(),
                message = _env.IsDevelopment() ? ex.Message : "An unexpected error occurred.",
                stackTrace = _env.IsDevelopment() ? ex.StackTrace : null,
                path = context.Request.Path,
                method = context.Request.Method,
                timestamp = DateTime.UtcNow.ToString("o"),
                traceId = context.TraceIdentifier
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(errorResponse, jsonOptions);
            await context.Response.WriteAsync(json);
        }

        // check if DbUpdateException is caused by duplicate key
        private static bool IsDuplicateKeyException(DbUpdateException ex)
        {
            if (ex.InnerException is SqlException sqlEx)
            {
                // SQL Server duplicate key error numbers
                return sqlEx.Number == 2627 || sqlEx.Number == 2601;
            }

            return ex.InnerException?.Message.Contains("duplicate", StringComparison.OrdinalIgnoreCase) == true;
        }

        private async Task HandleExceptionAsync(
        HttpContext context,
        Exception ex,
        HttpStatusCode statusCode,
        string? customMessage = null)   // 👈 added optional message
        {
            _logger.LogError(ex, "Unhandled exception caught in global middleware.");

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var errorResponse = new
            {
                status = context.Response.StatusCode,
                error = statusCode.ToString(),
                message = customMessage ?? (_env.IsDevelopment() ? ex.Message : "An unexpected error occurred."),
                stackTrace = _env.IsDevelopment() ? ex.StackTrace : null,
                path = context.Request.Path,
                method = context.Request.Method,
                timestamp = DateTime.UtcNow.ToString("o"),
                traceId = context.TraceIdentifier
            };

            var jsonOptions = new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            };

            var json = JsonSerializer.Serialize(errorResponse, jsonOptions);
            await context.Response.WriteAsync(json);
        }


    }
}
