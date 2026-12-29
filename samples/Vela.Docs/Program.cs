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
builder.Services.AddScoped<Microsoft.Extensions.AI.IChatClient, DemoChatClient>();
builder.Services.AddScoped<WorkspaceChat>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
var app = builder.Build();
var languages = new RequestLocalizationOptions()
    .SetDefaultCulture("zh-CN")
    .AddSupportedCultures("zh-CN", "en-US")
    .AddSupportedUICultures("zh-CN", "en-US");
languages.RequestCultureProviders = [
    new Microsoft.AspNetCore.Localization.CookieRequestCultureProvider { CookieName = "vela-docs-language" }
];
app.UseRequestLocalization(languages);
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/blocks/download/{key}", BlockDownload.Get);
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
