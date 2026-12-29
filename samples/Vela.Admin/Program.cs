using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Caching.Memory;
using Vela.Admin.Components;
using Vela.Admin.Data;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddMemoryCache();
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "Vela.Admin.Demo";
        options.LoginPath = "/login";
        options.AccessDeniedPath = "/denied";
        options.ExpireTimeSpan = TimeSpan.FromHours(2);
        options.SlidingExpiration = false;
    });
builder.Services.AddAuthorization();

var app = builder.Build();
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();

// Public sandbox identities only. Replace this endpoint with your identity provider before deployment.
app.MapPost("/account/demo", async (HttpContext context, [FromForm] string profile, [FromForm] string? returnUrl) =>
{
    if (profile is not ("admin" or "viewer")) return Results.BadRequest();
    var identity = new ClaimsIdentity([
        new Claim(ClaimTypes.NameIdentifier, Guid.NewGuid().ToString("N")),
        new Claim(ClaimTypes.Name, profile == "admin" ? "林夏" : "苏远"),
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

app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
