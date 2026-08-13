public class SessionExpiredMiddleware
{
    private readonly RequestDelegate _next;

    public SessionExpiredMiddleware(RequestDelegate next) => _next = next;

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (SessionExpiredException)
        {
            if (!context.Response.HasStarted)
            {
                context.Response.Redirect("/Auth/Login");
            }
        }
    }
}