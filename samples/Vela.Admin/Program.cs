using Vela.Admin.Components;
using Vela.Admin.Data;
using Vela.Blazor;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
builder.Services.AddScoped<VNavigationProgressService>();
builder.Services.AddDemoWorkspace();

var app = builder.Build();
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapDemoAccounts();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
