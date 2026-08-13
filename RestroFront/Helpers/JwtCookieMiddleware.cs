namespace RestroFront.Helpers;

public class JwtCookieMiddleware
{
    private readonly RequestDelegate _next;

    public JwtCookieMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";

        // Skip authentication pages
        if (path.Equals("/Auth/Login", StringComparison.OrdinalIgnoreCase))
        {
            await _next(context);
            return;
        }

        // Skip static files
        if (path.StartsWith("/css") ||
            path.StartsWith("/js") ||
            path.StartsWith("/lib") ||
            path.StartsWith("/images"))
        {
            await _next(context);
            return;
        }

        var token = CookieHelper.GetAccessToken(context.Request);

        Console.WriteLine($"Token: {token}");

        if (string.IsNullOrWhiteSpace(token))
        {
            context.Response.Redirect("/Auth/Login");
            return;
        }

        await _next(context);
    }
}