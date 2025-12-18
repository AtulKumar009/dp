using HIT.BLL.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Security.Claims;

namespace HIT.API.Middleware
{
    public class SubscriptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<SubscriptionMiddleware> _logger;
        private readonly IServiceProvider _serviceProvider;

        public SubscriptionMiddleware(RequestDelegate next,
                                      ILogger<SubscriptionMiddleware> logger,
                                      IServiceProvider serviceProvider)
        {
            _next = next;
            _logger = logger;
            _serviceProvider = serviceProvider;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.Value?.ToLower();

            // Allow signup/login and employee-authentication routes
            if (path != null && (path.Contains("/signup")
                       || path.Contains("/verify-otp")
                       || path.Contains("/login")
                       || path.Contains("/employee-authenaticqtio")
                       || path.Contains("/api/logs/token")  // <-- add this line
                       || path.Contains("/")))
            {
                await _next(context);
                return;
            }

            // Extract user ID and role from JWT
            var userIdClaim = context.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var roleClaim = context.User?.FindFirst(ClaimTypes.Role)?.Value;

            if (string.IsNullOrEmpty(userIdClaim) || !int.TryParse(userIdClaim, out int id))
            {
                _logger.LogWarning("Unauthorized: Missing or invalid user claim. Path: {Path}", path);
                context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                await context.Response.WriteAsync("Unauthorized");
                return;
            }

            using var scope = _serviceProvider.CreateScope();

            // Branch based on role
            if (roleClaim == "Employee")
            {
                var employeeService = scope.ServiceProvider.GetRequiredService<IEmployeeService>();
                var employee = await employeeService.GetByIdAsync(id);
                if (employee == null)
                {
                    _logger.LogWarning("Unauthorized: Employee not found. EmployeeId: {EmployeeId}", id);
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }

                // 7-day free trial from joining
                var freeUntil = employee.DateOfJoining.AddDays(7);
                if (DateTime.UtcNow <= freeUntil)
                {
                    await _next(context);
                    return;
                }

                // Optional: Employee subscription check
                // if (!employee.HasActiveSubscription) ...

                await _next(context);
                return;
            }
            else // treat as User
            {
                var authService = scope.ServiceProvider.GetRequiredService<IAuthService>();
                var user = await authService.GetUserByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("Unauthorized: User not found. UserId: {UserId}", id);
                    context.Response.StatusCode = StatusCodes.Status401Unauthorized;
                    await context.Response.WriteAsync("Unauthorized");
                    return;
                }

                // 7-day free trial from signup
                var freeUntil = user.CreatedAt.AddDays(7);
                if (DateTime.UtcNow <= freeUntil ||
                    (user.TrialStart.HasValue && user.TrialEnd.HasValue && DateTime.UtcNow <= user.TrialEnd.Value))
                {
                    await _next(context);
                    return;
                }

                if (!user.HasActiveSubscription)
                {
                    _logger.LogWarning("Subscription expired. UserId: {UserId}", id);
                    context.Response.StatusCode = StatusCodes.Status403Forbidden;
                    await context.Response.WriteAsync("Subscription expired. Please renew.");
                    return;
                }

                await _next(context);
                return;
            }
        }
    }
}
