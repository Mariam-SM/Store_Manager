using Microsoft.AspNetCore.Http;
using StoreManager.Application.Common.Exceptions;
using System.Text.Json;

namespace StoreManager.Infrastructure.Middleware
{
    public class GlobalExceptionMiddleware(RequestDelegate next)
    {
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
            // -----
        }

        private static Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            context.Response.ContentType = "application/json";

            var (statusCode, message) = exception switch
            {
                NotFoundException ex => (404, ex.Message),
                UnauthorizedException ex => (401, ex.Message),
                ForbiddenException ex => (403, ex.Message),
                BadRequestException ex => (400, ex.Message),
                _ => (500, "An unexpected error occurred.")
            };

            context.Response.StatusCode = statusCode;

            var response = new
            {
                isSuccess = false,
                message,
                value = (object?)null,
                statusCode
            };

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return context.Response.WriteAsync(json);
        }

    }
}