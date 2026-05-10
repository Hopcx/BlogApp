using FluentValidation;
using System.Net;
using System.Text.Json;

namespace BlogApp.API.Middleware
{
    public class ExceptionHandlingMiddleware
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
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception: {Message}", ex.Message);
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            context.Response.ContentType = "application/json";

            object response;
            int statusCode;

            if (ex is ValidationException validationEx)
            {
                statusCode = (int)HttpStatusCode.BadRequest;
                response = new
                {
                    statusCode,
                    message = "Dữ liệu không hợp lệ",
                    errors = validationEx.Errors
                        .Select(e => e.ErrorMessage)
                        .ToList(),
                    timestamp = DateTime.UtcNow
                };
            }
            else
            {
                (var httpStatus, var message) = ex switch
                {
                    ArgumentException => (HttpStatusCode.BadRequest, ex.Message),
                    KeyNotFoundException => (HttpStatusCode.NotFound, ex.Message),
                    UnauthorizedAccessException => (HttpStatusCode.Unauthorized, ex.Message),
                    InvalidOperationException => (HttpStatusCode.BadRequest, ex.Message),
                    _ => (HttpStatusCode.InternalServerError, "Đã xảy ra lỗi, vui lòng thử lại!")
                };

                statusCode = (int)httpStatus;
                response = new
                {
                    statusCode,
                    message,
                    timestamp = DateTime.UtcNow
                };
            }

            context.Response.StatusCode = statusCode;

            await context.Response.WriteAsync(
                JsonSerializer.Serialize(response,
                    new JsonSerializerOptions
                    {
                        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
                    }));
        }
    }
}
