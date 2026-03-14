namespace ClinicServiceRazor.Features.Users.Middleware;

public class LoginRequiredMiddleware
{
    private readonly RequestDelegate _next;

    private static readonly string[] PublicPaths =
    [
        "/Users/Login",
        "/Users/Register",
        "/Index",
        "/",
        "/Error",
        "/AboutProject"
    ];

    public LoginRequiredMiddleware(RequestDelegate next) { _next = next; }

    public async Task InvokeAsync(HttpContext context)
    {
        var path = context.Request.Path.Value ?? "";

        var isPublic = PublicPaths.Any(p =>
            path.Equals(p, StringComparison.OrdinalIgnoreCase));

        var isStaticFile = path.Contains('.');

        if (isPublic || isStaticFile || context.Items["User"] != null)
        {
            await _next(context);
            return;
        }

        context.Response.Redirect("/Users/Login");
    }
}

public static class LoginRequiredMiddlewareExtensions
{
    public static IApplicationBuilder UseLoginRequired(this IApplicationBuilder builder)
        => builder.UseMiddleware<LoginRequiredMiddleware>();
}