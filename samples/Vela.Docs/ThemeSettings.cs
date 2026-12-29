using static Vela.Docs.DocsLanguage;
using Vela.Blazor;

namespace Vela.Docs;

public record Swatch(string Name, string Light, string Dark);

public static class ThemeSettings
{
    public static (string Name, string Description, VTheme Theme)[] Presets => [
        (L("海松", "Pine"), L("标准 · 系统", "Standard · System"), VTheme.Default),
        (L("港湾", "Harbor"), L("紧凑 · 无衬线", "Compact · Sans serif"), VTheme.Harbor),
        (L("鸢尾", "Iris"), L("柔和 · 圆体", "Soft · Rounded"), VTheme.Iris),
        (L("沙丘", "Dune"), L("宽松 · 衬线", "Relaxed · Serif"), VTheme.Dune)
    ];

    public static Swatch[] Palette => [
        new(L("海松绿", "Pine green"), "#08796a", "#5ddeca"), new(L("蓝色", "Blue"), "#2563d9", "#87baff"),
        new(L("紫色", "Purple"), "#7644cd", "#c5a3ff"), new(L("玫红", "Rose"), "#bf3160", "#ff9ab4"),
        new(L("琥珀", "Amber"), "#ab5509", "#ffc16b")
    ];
}
