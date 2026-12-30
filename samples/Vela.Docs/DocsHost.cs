using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace Vela.Docs;

internal sealed class DocsHost(IConfiguration configuration)
{
    public bool UseServer { get; } = configuration.GetValue<bool>("Vela:UseServerInteractivity");
    public IComponentRenderMode Mode => UseServer ? RenderMode.InteractiveServer : RenderMode.InteractiveWebAssembly;
    public int? AdminPreviewPort { get; } = int.TryParse(configuration["Vela:AdminPreviewPort"], out var port)
        && port is > 0 and <= 65535 ? port : null;

    public DocsBuild Build { get; } =
        configuration["Vela:DocsVersion"] is { Length: > 0 } version
            ? new(version, Library.Version, configuration["Vela:DocsCommit"],
                configuration.GetValue<DateTimeOffset?>("Vela:DocsBuiltAt"))
            : new("local", Library.Version, null, null);
}
