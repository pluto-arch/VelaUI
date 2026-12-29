using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using RenderModes.Client;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.RootComponents.Add<Probe>("#app");
await builder.Build().RunAsync();
