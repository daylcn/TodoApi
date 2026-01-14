using System.Text.Json;

namespace TodoApi.Api.Middleware;

public class UserIdHeaderMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<UserIdHeaderMiddleware> _logger;

    public UserIdHeaderMiddleware(RequestDelegate next, ILogger<UserIdHeaderMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        if (context.Request.Path.StartsWithSegments("/tasks", StringComparison.OrdinalIgnoreCase))
        {
            if (!context.Request.Headers.TryGetValue("X-User-Id", out var userId) || 
                string.IsNullOrWhiteSpace(userId))
            {
                _logger.LogWarning("Request to {Path} missing required header X-User-Id", context.Request.Path);
                
                context.Response.StatusCode = StatusCodes.Status400BadRequest;
                context.Response.ContentType = "application/json";
                
                var response = new
                {
                    type = "https://tools.ietf.org/html/rfc9110#section-15.5.1",
                    title = "Missing required header",
                    status = 400,
                    detail = "Header X-User-Id is required.",
                    traceId = context.TraceIdentifier
                };

                await context.Response.WriteAsJsonAsync(response);
                return;
            }

            context.Items["UserId"] = userId.ToString();
        }

        await _next(context);
    }
}
