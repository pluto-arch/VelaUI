using System.Net.NetworkInformation;
using Microsoft.AspNetCore.HttpOverrides;
using Vela.Docs;

if (args is ["--export-docs", var destination])
{
    GuideExport.Write(destination);
    return;
}

if (args is ["--export-blocks", var blocks])
{
    GuideExport.WriteBlocks(blocks);
    return;
}

if (args is ["--export-admin", var target])
{
    File.WriteAllBytes(target, BlockDownload.AdminArchive());
    return;
}

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDocsUi();
var docs = new DocsHost(builder.Configuration);
builder.Services.AddSingleton(docs);
var components = builder.Services.AddRazorComponents();
if (docs.UseServer) components.AddInteractiveServerComponents();
else components.AddInteractiveWebAssemblyComponents();
builder.Services.AddHealthChecks();
var app = builder.Build();
if (app.Configuration.GetValue<bool>("Vela:TrustDockerGateway"))
{
    // Host Nginx connects through Docker's bridge. Never trust arbitrary forwarding clients.
    var forwarded = new ForwardedHeadersOptions
    {
        ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto,
        ForwardLimit = 1
    };
    foreach (var adapter in NetworkInterface.GetAllNetworkInterfaces())
    foreach (var gateway in adapter.GetIPProperties().GatewayAddresses)
        forwarded.KnownProxies.Add(gateway.Address);
    app.UseForwardedHeaders(forwarded);
}
var languages = new RequestLocalizationOptions()
    .SetDefaultCulture("zh-CN")
    .AddSupportedCultures("zh-CN", "en-US")
    .AddSupportedUICultures("zh-CN", "en-US");
languages.RequestCultureProviders = [
    new Microsoft.AspNetCore.Localization.CookieRequestCultureProvider { CookieName = "vela-docs-language" }
];
app.UseRequestLocalization(languages);
app.UseAntiforgery();
app.MapHealthChecks("/healthz");
app.MapGet("/version.json", (HttpResponse response) =>
{
    response.Headers.CacheControl = "no-store";
    return docs.Build;
});
app.MapStaticAssets();
app.MapGet("/blocks/download/{key}", BlockDownload.Get);
var pages = app.MapRazorComponents<App>().AddAdditionalAssemblies(typeof(Routes).Assembly);
if (docs.UseServer) pages.AddInteractiveServerRenderMode();
else pages.AddInteractiveWebAssemblyRenderMode();
app.Run();
