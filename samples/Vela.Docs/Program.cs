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

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddScoped<Microsoft.Extensions.AI.IChatClient, DemoChatClient>();
builder.Services.AddScoped<WorkspaceChat>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();
var app = builder.Build();
app.UseAntiforgery();
app.MapStaticAssets();
app.MapGet("/blocks/download/{key}", BlockDownload.Get);
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();
