using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using Vela.Docs;

var builder = WebAssemblyHostBuilder.CreateDefault(args);
builder.Services.AddDocsUi();
await builder.Build().RunAsync();
