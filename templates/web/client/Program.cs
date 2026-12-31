using System.Security.Claims;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Vela.Admin.Data;
using Vela.Blazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddAuthorizationCore();
builder.Services.AddCascadingAuthenticationState();
builder.Services.AddAuthenticationStateDeserialization();
builder.Services.AddScoped<VNavigationProgressService>();
builder.Services.AddScoped(_ => new HttpClient { BaseAddress = new(builder.HostEnvironment.BaseAddress) });
builder.Services.AddScoped<Func<ClaimsPrincipal, Task<Team>>>(services =>
    user => RemoteTeam.OpenAsync(services.GetRequiredService<HttpClient>(), user.IsInRole(Team.Admin)));
await builder.Build().RunAsync();
