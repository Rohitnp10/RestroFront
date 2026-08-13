namespace RestaurantManagementSystem.Web.Middleware;

public class JwtSessionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<JwtSessionMiddleware> _logger;
    public JwtSessionMiddleware(RequestDelegate next, ILogger<JwtSessionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            var path = context.Request.Path.Value;

            // Public Pages
            var allowedPaths = new[]
            {
            "/Auth/Login",
            "/css",
            "/js",
            "/lib",
            "/images"
        };

            var isAllowed =
                allowedPaths.Any(x =>
                    path != null &&
                    path.StartsWith(x,
                    StringComparison.OrdinalIgnoreCase));

            if (isAllowed)
            {
                await _next(context);
                return;
            }

            var token =
                context.Session.GetString("AccessToken");

            if (string.IsNullOrWhiteSpace(token))
            {
                context.Response.Redirect("/Auth/Login");
                return;
            }

            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred in JwtSessionMiddleware.");
            throw;
        }
    }
}