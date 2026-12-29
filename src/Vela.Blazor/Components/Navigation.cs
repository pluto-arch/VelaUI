using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;

namespace Vela.Blazor;

public sealed record VSection(string Title, string Text);
public sealed record VMenu(string Label, IReadOnlyList<VMenuItem> Items);

/// <summary>A route or a group. Omit Href for a non-navigating parent. Use "./" for the application root.</summary>
public sealed record VLink(string Label, string Href = "")
{
    public RenderFragment? Icon { get; init; }
    public IReadOnlyList<VLink> Children { get; init; } = [];
    public NavLinkMatch Match { get; init; } = NavLinkMatch.All;
    public bool Expanded { get; init; }
}

/// <summary>Small inline icons. Any RenderFragment, including a third-party icon, can replace them.</summary>
public static class VNavIcons
{
    public static RenderFragment Dashboard { get; } = Path("M3 3h7v10H3zM14 3h7v6h-7zM3 17h7v4H3zM14 13h7v8h-7z");
    public static RenderFragment Folder { get; } = Path("M3 7V5a1 1 0 0 1 1-1h5l2 2h9a1 1 0 0 1 1 1v12a1 1 0 0 1-1 1H4a1 1 0 0 1-1-1zM3 10h18");
    public static RenderFragment Settings { get; } = Path("M3 7h4m5 0h9M3 17h9m5 0h4M7 7a2.5 2.5 0 1 0 5 0 2.5 2.5 0 1 0-5 0M12 17a2.5 2.5 0 1 0 5 0 2.5 2.5 0 1 0-5 0");
    public static RenderFragment Users { get; } = Path("M5 8a4 4 0 1 0 8 0 4 4 0 1 0-8 0M2 20v-1a5 5 0 0 1 5-5h4a5 5 0 0 1 5 5v1M16 4a4 4 0 0 1 0 8m2 3q4 1 4 5");
    public static RenderFragment Document { get; } = Path("M5 3h9l5 5v13H5zM14 3v5h5M9 12h6m-6 4h5");
    public static RenderFragment Inbox { get; } = Path("M3 13l4-9h10l4 9v7H3zM3 13h5l2 3h4l2-3h5");
    public static RenderFragment Chat { get; } = Path("M5 4h14q2 0 2 2v10q0 2-2 2H9l-6 4V6q0-2 2-2zM8 9h8m-8 4h5");
    private static RenderFragment Path(string data) => builder => builder.AddMarkupContent(0,
        $"""<svg aria-hidden="true" width="18" height="18" viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.7" stroke-linecap="round" stroke-linejoin="round"><path d="{data}"/></svg>""");
}

internal sealed record NavigationRail(bool Compact, Action? Close = null);

/// <summary>Observes Blazor navigation, including history changes, without requiring a router in static hosts.</summary>
public abstract class VRouteComponent : VLocalizedComponent, IDisposable
{
    [Inject] private IServiceProvider Services { get; set; } = default!;
    private NavigationManager? manager;
    private protected string? Location => manager?.Uri;
    private protected virtual void RouteChanged() { }

    protected override void OnInitialized()
    {
        manager = Services.GetService(typeof(NavigationManager)) as NavigationManager;
        if (manager is not null) manager.LocationChanged += OnLocationChanged;
    }

    private void OnLocationChanged(object? sender, LocationChangedEventArgs args) =>
        _ = InvokeAsync(() => { RouteChanged(); StateHasChanged(); });

    public void Dispose()
    {
        if (manager is not null) manager.LocationChanged -= OnLocationChanged;
    }

    private protected IReadOnlyList<VLink> Trail(IReadOnlyList<VLink> items, string? current)
    {
        var location = current ?? Location;
        if (location is null) return [];
        var root = new Uri(manager?.BaseUri ?? "https://vela.invalid/");
        if (!Uri.TryCreate(root, location, out var uri)) return [];
        var path = uri.AbsolutePath.TrimEnd('/');
        var score = -1;
        var stack = new List<VLink>();
        VLink[] best = [];
        Visit(items);
        return best;

        void Visit(IReadOnlyList<VLink> links)
        {
            foreach (var item in links)
            {
                stack.Add(item);
                var match = Score(item);
                if (match > score)
                {
                    score = match;
                    best = stack.ToArray();
                }
                Visit(item.Children);
                stack.RemoveAt(stack.Count - 1);
            }
        }

        int Score(VLink item)
        {
            var href = item.Href;
            if (string.IsNullOrWhiteSpace(href)) return -1;
            if (current is not null && href == current) return int.MaxValue;
            var relative = href[0] is '#' or '?';
            if (!Uri.TryCreate(relative ? uri : root, href, out var target) ||
                target.Scheme != uri.Scheme || target.Authority != uri.Authority ||
                (target.Query.Length > 0 && target.Query != uri.Query) ||
                (target.Fragment.Length > 0 && target.Fragment != uri.Fragment)) return -1;
            var prefix = target.AbsolutePath.TrimEnd('/');
            var exact = path.Equals(prefix, StringComparison.OrdinalIgnoreCase);
            if (!exact && !(item.Match == NavLinkMatch.Prefix && prefix.Length > 0 &&
                !prefix.Equals(root.AbsolutePath.TrimEnd('/'), StringComparison.OrdinalIgnoreCase) &&
                path.StartsWith(prefix + "/", StringComparison.OrdinalIgnoreCase))) return -1;
            return prefix.Length * 4 + (target.Query.Length > 0 ? 1 : 0) + (target.Fragment.Length > 0 ? 2 : 0);
        }
    }
}
