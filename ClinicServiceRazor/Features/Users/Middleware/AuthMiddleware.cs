using ClinicServiceRazor.Features.Users.Services;

namespace ClinicServiceRazor.Features.Users.Middleware;

public class AuthMiddleware
{
    private readonly RequestDelegate _next;

    public AuthMiddleware(RequestDelegate next) { _next = next; }

    public async Task InvokeAsync(HttpContext context, UserService userService)
    {
        if (context.Session.TryGetValue("UserId", out var bytes))
        {
            var userId = BitConverter.ToInt32(bytes);
            var user = await userService.GetUserByIdAsync(userId);
            if (user != null)
                context.Items["User"] = user;
        }
        await _next(context);
    }
}

public static class AuthMiddlewareExtensions
{
    public static IApplicationBuilder UseAuth(this IApplicationBuilder builder)
        => builder.UseMiddleware<AuthMiddleware>();
}