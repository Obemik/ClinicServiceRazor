using ClinicServiceRazor.Features.Users.Models;

namespace ClinicServiceRazor.Features.Users.Middleware;

public class RoleAccessMiddleware
{
    private readonly RequestDelegate _next;

    private static readonly string[] AdminOnlyPaths = ["/Users/Manage"];

    public RoleAccessMiddleware(RequestDelegate next) { _next = next; }

    public async Task InvokeAsync(HttpContext context)
    {
        var user = context.Items["User"] as User;
        var path = context.Request.Path.Value ?? "";

        var isAdminOnly = AdminOnlyPaths.Any(p =>
            path.StartsWith(p, StringComparison.OrdinalIgnoreCase));

        if (isAdminOnly && (user == null ||
                            !string.Equals(user.Role.Name, "admin", StringComparison.OrdinalIgnoreCase)))
        {
            context.Response.Redirect("/Index");
            return;
        }
        await _next(context);
    }
}

public static class RoleAccessMiddlewareExtensions
{
    public static IApplicationBuilder UseRoleAccess(this IApplicationBuilder builder)
        => builder.UseMiddleware<RoleAccessMiddleware>();
}