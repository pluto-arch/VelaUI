using Vela.Admin.Components;
using Vela.Admin.Data;
using Vela.Blazor;

var builder = WebApplication.CreateBuilder(args);
var components = builder.Services.AddRazorComponents();
#if (server)
components.AddInteractiveServerComponents();
#endif
#if (browser)
components.AddInteractiveWebAssemblyComponents();
components.AddAuthenticationStateSerialization();
#endif
builder.Services.AddScoped<VNavigationProgressService>();
builder.Services.AddDemoWorkspace();

var app = builder.Build();
app.UseStatusCodePagesWithReExecute("/not-found");
app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapDemoAccounts();
var pages = app.MapRazorComponents<App>();
#if (server)
pages.AddInteractiveServerRenderMode();
#endif
#if (browser)
app.MapTeam();
pages.AddInteractiveWebAssemblyRenderMode().AddAdditionalAssemblies(typeof(Routes).Assembly);
#endif
app.Run();
