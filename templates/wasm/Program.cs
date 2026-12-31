using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Vela.Admin.Components;
using Vela.Admin.Data;
using Vela.Blazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Routes>("#app");
builder.RootComponents.Add<HeadOutlet>("head::after");
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddScoped<VNavigationProgressService>();
builder.Services.AddScoped<DemoSession>();
builder.Services.AddScoped<AuthenticationStateProvider>(sp => sp.GetRequiredService<DemoSession>());
builder.Services.AddScoped<Func<ClaimsPrincipal, Task<Team>>>(sp =>
    _ => Task.FromResult(sp.GetRequiredService<DemoSession>().Workspace));
await builder.Build().RunAsync();
