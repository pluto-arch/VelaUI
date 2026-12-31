using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;

namespace Vela.Admin.Data;

internal static class DemoWorkspace
{
    internal static void AddDemoWorkspace(this IServiceCollection services)
    {
        services.AddCascadingAuthenticationState();
        services.AddMemoryCache();
        services.AddScoped<Func<ClaimsPrincipal, Task<Team>>>(services =>
            user => Task.FromResult(DemoWorkspace.Open(services.GetRequiredService<IMemoryCache>(), user)));
        services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                options.Cookie.Name = "Vela.Admin.Demo";
                options.LoginPath = "/login";
                options.AccessDeniedPath = "/denied";
                options.ExpireTimeSpan = TimeSpan.FromHours(2);
                options.SlidingExpiration = false;
            });
        services.AddAuthorization();
    }

    internal static void MapDemoAccounts(this WebApplication app)
    {
        // Public sandbox identities only. Replace this endpoint with your identity provider before deployment.
        app.MapPost("/account/demo", async (HttpContext context, [FromForm] string profile, [FromForm] string? returnUrl) =>
        {
            if (profile is not ("admin" or "viewer")) return Results.BadRequest();
            var identity = new ClaimsIdentity([
                new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString("N")),
                new Claim(ClaimTypes.Name, profile == "admin" ? "Sadie Wells" : "Theo Frost"),
                new Claim(ClaimTypes.Role, profile == "admin" ? Team.Admin : Team.Viewer)
            ], CookieAuthenticationDefaults.AuthenticationScheme);
            await context.SignInAsync(new ClaimsPrincipal(identity));
            return Results.LocalRedirect(RedirectHttpResult.IsLocalUrl(returnUrl) ? returnUrl : "/");
        });

        app.MapPost("/account/logout", async (HttpContext context, IMemoryCache cache, [FromForm] string action) =>
        {
            if (action != "logout") return Results.BadRequest();
            if (context.User.FindFirstValue(ClaimTypes.NameIdentifier) is { } key) cache.Remove(key);
            await context.SignOutAsync();
            return Results.LocalRedirect("/login");
        }).RequireAuthorization();
    }

    internal static Team Open(IMemoryCache cache, ClaimsPrincipal user)
    {
        var key = user.FindFirstValue(ClaimTypes.NameIdentifier) ?? throw new UnauthorizedAccessException();
        return cache.GetOrCreate(key, entry =>
        {
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromHours(2);
            return new Team(user.IsInRole(Team.Admin));
        })!;
    }
}
