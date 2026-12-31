using Microsoft.Extensions.DependencyInjection;
using Vela.Blazor;

namespace Vela.Docs;

internal static class DocsUi
{
    internal static void AddDocsUi(this IServiceCollection services)
    {
        services.AddScoped<VNavigationProgressService>();
        services.AddScoped<Microsoft.Extensions.AI.IChatClient, DemoChatClient>();
        services.AddScoped<WorkspaceChat>();
        services.AddScoped<DocsAppearance>();
    }
}

// Only these public values cross the prerendering boundary.
public sealed record DocsBuild(string DocsVersion, string LibraryVersion, string? Commit, DateTimeOffset? BuiltAt);
