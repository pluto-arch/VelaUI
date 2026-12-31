using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RenderModes.Client;
using Vela.Blazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddScoped<VNavigationProgressService>();
builder.RootComponents.Add<Probe>("#app");
await builder.Build().RunAsync();
