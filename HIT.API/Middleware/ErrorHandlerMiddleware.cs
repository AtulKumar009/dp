using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System;
using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using HIT.Common.Helpers; // For Logger.Error()
using Microsoft.Data.SqlClient;

namespace HIT.API.Middleware
{
    public class ErrorHandlerMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ErrorHandlerMiddleware> _logger;

        public ErrorHandlerMiddleware(RequestDelegate next, ILogger<ErrorHandlerMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context); // ➡️ Move to next middleware/controller
            }
            catch (Exception ex)
            {
                // 🔥 Log error to console/dev logs
                _logger.LogError(ex, "🔥 Global Exception Caught");

                // 📝 Log error to custom file logger
                Logger.Error($"🔥 Exception in {context.Request.Method} {context.Request.Path}", ex);

                // 💥 Return proper JSON response
                await HandleExceptionAsync(context, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var statusCode = (int)HttpStatusCode.InternalServerError;
            string userMessage = "Something went wrong. Please try again later.";

            // 👀 Check for SQL exceptions
            if (ex is SqlException sqlEx)
            {
                // Unique key violation
                if (sqlEx.Number == 2627 || sqlEx.Number == 2601)
                {
                    userMessage = "This employee is already assigned to this role in this company.";
                }
                // Foreign key violation
                else if (sqlEx.Message.Contains("FOREIGN KEY"))
                {
                    userMessage = "One of the selected values does not exist. Please check and try again.";
                }
            }

            var errorResponse = new
            {
                status = statusCode,
                path = context.Request.Path,
                method = context.Request.Method,
                user = context.User?.Identity?.Name ?? "Anonymous",
                message = userMessage,
                timestamp = DateTime.UtcNow
            };

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = statusCode;

            var result = JsonSerializer.Serialize(errorResponse, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                WriteIndented = true
            });

            await context.Response.WriteAsync(result);
        }
    }
}
