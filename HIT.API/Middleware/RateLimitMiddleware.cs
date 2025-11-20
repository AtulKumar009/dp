using Microsoft.Extensions.Caching.Memory;
using System.Net;
using System.Text;
using System.Text.Json;

namespace HIT.API.Middleware
{
    public class RateLimitMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IMemoryCache _cache;
        private readonly ILogger<RateLimitMiddleware> _logger;

        // Configuration
        private readonly int _requestLimit = 500; // Max requests per window (increased)
        private readonly TimeSpan _timeWindow = TimeSpan.FromMinutes(1); // Time window
        private readonly int _authRequestLimit = 10; // Stricter limit for auth endpoints (increased)
        private readonly TimeSpan _authTimeWindow = TimeSpan.FromSeconds(60); // Increased to 60 seconds

        public RateLimitMiddleware(
            RequestDelegate next,
            IMemoryCache cache,
            ILogger<RateLimitMiddleware> logger)
        {
            _next = next;
            _cache = cache;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var path = context.Request.Path.ToString().ToLower();

            // Skip rate limiting for specific paths (health checks, swagger, etc.)
            var excludedPaths = new[]
            {
                "/swagger",
                "/docs",
                "/health",
                "/metrics",
                "/ping"
            };

            if (excludedPaths.Any(p => path.StartsWith(p)))
            {
                await _next(context);
                return;
            }

            // Check if this is an auth endpoint (stricter limits)
            bool isAuthEndpoint = path.Contains("/login") ||
                                  path.Contains("/sendotp") ||
                                  path.Contains("/verifyotp") ||
                                  path.Contains("/auth/");

            string identifier;
            int requestLimit;
            TimeSpan timeWindow;

            if (isAuthEndpoint && context.Request.Method == "POST")
            {
                // For auth endpoints, try to use email/phone from body
                identifier = await ExtractIdentifierFromBody(context);
                requestLimit = _authRequestLimit;
                timeWindow = _authTimeWindow;

                // Always fallback to IP if we can't get identifier from body
                if (string.IsNullOrWhiteSpace(identifier))
                {
                    identifier = GetClientIpAddress(context);
                    _logger.LogInformation("Auth endpoint: Using IP fallback - {Identifier}", identifier);
                }
            }
            else
            {
                // For all other APIs, use IP address + user identifier if authenticated
                identifier = GetClientIpAddress(context);

                // If user is authenticated, use their userId for better tracking
                var userId = context.User?.FindFirst("UserId")?.Value
                          ?? context.User?.FindFirst("EmployeeId")?.Value;

                if (!string.IsNullOrWhiteSpace(userId))
                {
                    identifier = $"user:{userId}";
                }

                requestLimit = _requestLimit;
                timeWindow = _timeWindow;
            }

            // Safety check - should never be empty at this point
            if (string.IsNullOrWhiteSpace(identifier))
            {
                _logger.LogWarning("Could not determine identifier for rate limiting, using default");
                identifier = "unknown";
            }

            _logger.LogInformation($"Rate limit check - Path: {path}, Identifier: {identifier}, Method: {context.Request.Method}");

            // Create unique key for this identifier and endpoint
            var key = $"rate_limit:{identifier}:{path}";

            // Get or create rate limit entry
            var rateLimitEntry = _cache.GetOrCreate(key, entry =>
            {
                entry.AbsoluteExpirationRelativeToNow = timeWindow;
                return new RateLimitEntry
                {
                    Count = 0,
                    ResetTime = DateTime.UtcNow.Add(timeWindow)
                };
            });

            // Increment request count
            rateLimitEntry.Count++;

            // Check if limit exceeded
            if (rateLimitEntry.Count > requestLimit)
            {
                var remainingTime = (rateLimitEntry.ResetTime - DateTime.UtcNow).TotalSeconds;
                _logger.LogWarning($"Rate limit exceeded for {identifier} on {path}. Count: {rateLimitEntry.Count}/{requestLimit}");

                context.Response.StatusCode = (int)HttpStatusCode.TooManyRequests;
                context.Response.ContentType = "application/json";
                context.Response.Headers.Add("X-RateLimit-Limit", requestLimit.ToString());
                context.Response.Headers.Add("X-RateLimit-Remaining", "0");
                context.Response.Headers.Add("X-RateLimit-Reset", rateLimitEntry.ResetTime.ToString("o"));

                await context.Response.WriteAsync(JsonSerializer.Serialize(new
                {
                    statusCode = 429,
                    message = $"Rate limit exceeded. Please try again in {Math.Ceiling(remainingTime)} seconds.",
                    retryAfter = Math.Ceiling(remainingTime)
                }));
                return;
            }

            // Update cache with new count
            _cache.Set(key, rateLimitEntry, timeWindow);

            // Add rate limit headers to response
            context.Response.OnStarting(() =>
            {
                context.Response.Headers.Add("X-RateLimit-Limit", requestLimit.ToString());
                context.Response.Headers.Add("X-RateLimit-Remaining", (requestLimit - rateLimitEntry.Count).ToString());
                context.Response.Headers.Add("X-RateLimit-Reset", rateLimitEntry.ResetTime.ToString("o"));
                return Task.CompletedTask;
            });

            await _next(context);
        }

        private async Task<string> ExtractIdentifierFromBody(HttpContext context)
        {
            // Check if request has body
            if (context.Request.ContentLength == null || context.Request.ContentLength == 0)
            {
                return string.Empty;
            }

            // Enable buffering to allow multiple reads
            context.Request.EnableBuffering();

            string body;
            try
            {
                using (var reader = new StreamReader(
                    context.Request.Body,
                    Encoding.UTF8,
                    detectEncodingFromByteOrderMarks: false,
                    bufferSize: 1024,
                    leaveOpen: true))
                {
                    body = await reader.ReadToEndAsync();
                    context.Request.Body.Position = 0; // Reset stream position
                }

                return ExtractEmailOrPhoneFromJson(body);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to read request body for rate limiting");
                return string.Empty;
            }
        }

        private string ExtractEmailOrPhoneFromJson(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return string.Empty;

            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;

                // Check common property names (case-insensitive)
                var propertyNames = new[]
                {
                    "emailOrPhone", "emailorphone",
                    "contact", "Contact",
                    "email", "Email",
                    "phone", "Phone",
                    "phoneNumber", "PhoneNumber",
                    "username", "Username",
                    "mobileNumber", "MobileNumber"
                };

                foreach (var propName in propertyNames)
                {
                    if (root.TryGetProperty(propName, out var prop))
                    {
                        var value = prop.GetString();
                        if (!string.IsNullOrWhiteSpace(value))
                            return value;
                    }
                }

                return string.Empty;
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, $"Failed to parse JSON for rate limiting");
                return string.Empty;
            }
        }

        private string GetClientIpAddress(HttpContext context)
        {
            // Try to get real IP from headers (in case behind proxy/load balancer)
            var ipAddress = context.Request.Headers["X-Forwarded-For"].FirstOrDefault();

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ipAddress = context.Request.Headers["X-Real-IP"].FirstOrDefault();
            }

            if (string.IsNullOrWhiteSpace(ipAddress))
            {
                ipAddress = context.Connection.RemoteIpAddress?.ToString();
            }

            return $"ip:{ipAddress ?? "unknown"}";
        }
    }

    public class RateLimitEntry
    {
        public int Count { get; set; }
        public DateTime ResetTime { get; set; }
    }
}