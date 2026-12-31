using RenderModes;
using Vela.Blazor;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<VNavigationProgressService>();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents()
    .AddInteractiveWebAssemblyComponents();

var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode()
    .AddInteractiveWebAssemblyRenderMode();
app.Run();
