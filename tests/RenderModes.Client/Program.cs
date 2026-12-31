using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Vela.Blazor;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddScoped<VNavigationProgressService>();
await builder.Build().RunAsync();
