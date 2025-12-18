using System.Text;
using Microsoft.AspNetCore.SignalR;
using HIT.API.Hubs;
using System.Text.Json;

namespace HIT.API.Middleware
{
    public class RequestLoggingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<RequestLoggingMiddleware> _logger;
        private readonly IHubContext<LogHub> _hubContext;

        public RequestLoggingMiddleware(
            RequestDelegate next,
            ILogger<RequestLoggingMiddleware> logger,
            IHubContext<LogHub> hubContext)
        {
            _next = next;
            _logger = logger;
            _hubContext = hubContext;
            _logger.LogInformation("Middleware instantiated ✅");
        }

        public async Task InvokeAsync(HttpContext context)
        {
            _logger.LogInformation($"--- Middleware invoked for {context.Request.Method} {context.Request.Path} ---");

            // Skip SignalR hub and token endpoints
            if (context.Request.Path.StartsWithSegments("/logHub") ||
                context.Request.Path.StartsWithSegments("/api/logs/token"))
            {
                _logger.LogInformation("Skipping logging for hub/token endpoint 🚫");
                await _next(context);
                return;
            }

            string userId = context.User?.FindFirst("UserID")?.Value ?? "Anonymous";
            string username = context.User?.Identity?.Name ?? "Anonymous";
            _logger.LogInformation($"User context determined: UserID={userId}, Username={username}");

            context.Request.EnableBuffering();
            string requestBody = "";
            try
            {
                if (context.Request.Body.CanRead)
                {
                    _logger.LogInformation("Reading request body 📖");
                    context.Request.Body.Position = 0;
                    using var reader = new StreamReader(context.Request.Body, Encoding.UTF8, false, 1024, true);
                    requestBody = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0;
                    _logger.LogInformation($"Request body read: {requestBody}");
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading request body ❌");
            }

            // Capture response
            var originalBodyStream = context.Response.Body;
            using var responseBody = new MemoryStream();
            context.Response.Body = responseBody;

            _logger.LogInformation("Passing request to next middleware ➡️");
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Exception caught during next middleware ❌");
                throw;
            }

            string responseText = "";
            try
            {
                _logger.LogInformation("Reading response body 📦");
                responseBody.Position = 0;
                responseText = await new StreamReader(responseBody).ReadToEndAsync();
                responseBody.Position = 0;
                await responseBody.CopyToAsync(originalBodyStream);
                _logger.LogInformation($"Response body read: {responseText}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reading response body ❌");
            }

            // Safely parse JSON or keep string
            object requestBodyObj = null;
            object responseBodyObj = null;

            try { requestBodyObj = !string.IsNullOrWhiteSpace(requestBody) ? JsonSerializer.Deserialize<object>(requestBody) : null; }
            catch { requestBodyObj = requestBody; }

            try { responseBodyObj = !string.IsNullOrWhiteSpace(responseText) ? JsonSerializer.Deserialize<object>(responseText) : null; }
            catch { responseBodyObj = responseText; }

            var log = new
            {
                Method = context.Request.Method ?? "UNKNOWN",
                Path = context.Request.Path.ToString() ?? "/",
                QueryString = context.Request.QueryString.ToString() ?? "",
                Username = username ?? "Anonymous",
                UserId = userId ?? "Anonymous",
                StatusCode = context.Response.StatusCode,
                Body = requestBodyObj,
                Response = responseBodyObj,
                Timestamp = DateTime.Now.ToString("dd-MM-yyyy hh:mm:ss tt")
            };

            _logger.LogInformation($"Log object prepared: {JsonSerializer.Serialize(log)}");

            try
            {
                _logger.LogInformation("Sending log to SignalR hub 📡");
                await _hubContext.Clients.All.SendAsync("ReceiveLog", log);
                _logger.LogInformation("✅ Log sent successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "❌ Error sending log to SignalR hub");
            }

            _logger.LogInformation($"--- Middleware finished for {context.Request.Method} {context.Request.Path} ---");
        }
    }
}
