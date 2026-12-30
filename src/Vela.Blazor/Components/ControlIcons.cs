using Microsoft.AspNetCore.Components;

namespace Vela.Blazor;

// Decorative glyphs share a centered 16-unit canvas. The enclosing control supplies its name.
internal static class ControlIcons
{
    internal static readonly RenderFragment Previous = Path("M10.5 3 5.5 8l5 5");
    internal static readonly RenderFragment Next = Path("M5.5 3l5 5-5 5");
    internal static readonly RenderFragment Expand = Path("M3.5 6 8 10.5 12.5 6");
    internal static readonly RenderFragment Left = Path("M14 8H2m5-5L2 8l5 5");
    internal static readonly RenderFragment Right = Path("M2 8h12M9 3l5 5-5 5");
    internal static readonly RenderFragment Up = Path("M8 14V2M3.5 6.5 8 2l4.5 4.5");
    internal static readonly RenderFragment Down = Path("M8 2v12m-4.5-4.5L8 14l4.5-4.5");
    internal static readonly RenderFragment Sort = Path("M4.5 6 8 2.5 11.5 6m-7 4L8 13.5l3.5-3.5");
    internal static readonly RenderFragment External = Path("M3.5 12.5l9-9m-8 0h8v8");
    internal static readonly RenderFragment Close = Path("M3.5 3.5l9 9m0-9-9 9");

    private static RenderFragment Path(string data) => builder => builder.AddMarkupContent(0,
        $"""<svg aria-hidden="true" width="16" height="16" viewBox="0 0 16 16" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round"><path d="{data}"/></svg>""");
}
