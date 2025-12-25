namespace UserManagementAPI.Middleware;

public class TokenAuthenticationMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<TokenAuthenticationMiddleware> _logger;
    private readonly HashSet<string> _validTokens;

    public TokenAuthenticationMiddleware(RequestDelegate next, ILogger<TokenAuthenticationMiddleware> logger)
    {
        _next = next;
        _logger = logger;
        
        // For demo purposes, we'll use hardcoded tokens
        // In production, these would come from a database or configuration
        _validTokens = new HashSet<string>
        {
            "demo-token-123",
            "admin-token-456",
            "test-token-789"
        };
    }

    public async Task InvokeAsync(HttpContext context)
    {
        // Skip authentication for certain paths (like health checks or public endpoints)
        var path = context.Request.Path.Value?.ToLower() ?? string.Empty;
        if (path.StartsWith("/api/test") || path.Contains("/openapi") || path == "/")
        {
            await _next(context);
            return;
        }

        // Check for Authorization header
        if (!context.Request.Headers.TryGetValue("Authorization", out var authHeader))
        {
            _logger.LogWarning("Missing Authorization header for {Path}", context.Request.Path);
            await ReturnUnauthorizedResponse(context, "Missing Authorization header.");
            return;
        }

        var token = authHeader.ToString();

        // Support both "Bearer token" and just "token" formats
        if (token.StartsWith("Bearer ", StringComparison.OrdinalIgnoreCase))
        {
            token = token.Substring(7).Trim();
        }

        // Validate the token
        if (string.IsNullOrWhiteSpace(token) || !_validTokens.Contains(token))
        {
            _logger.LogWarning("Invalid token attempted for {Path}", context.Request.Path);
            await ReturnUnauthorizedResponse(context, "Invalid or expired token.");
            return;
        }

        _logger.LogInformation("Valid token authenticated for {Path}", context.Request.Path);
        
        // Token is valid, proceed to next middleware
        await _next(context);
    }

    private static async Task ReturnUnauthorizedResponse(HttpContext context, string message)
    {
        context.Response.StatusCode = StatusCodes.Status401Unauthorized;
        context.Response.ContentType = "application/json";
        
        var response = new
        {
            error = "Unauthorized",
            message = message
        };

        await context.Response.WriteAsJsonAsync(response);
    }
}
