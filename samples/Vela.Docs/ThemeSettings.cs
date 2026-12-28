using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Vela.Docs;

public record Swatch(string Name, string Light, string Dark);

public sealed record ThemeSettings(string Light = "#08796a", string Dark = "#5ddeca", int Radius = 8,
    int Height = 36, int Space = 4, int Font = 14, int Focus = 2, bool AccentButton = false)
{
    public static readonly Swatch[] Palette = [
        new("海松绿", "#08796a", "#5ddeca"), new("蓝色", "#2563d9", "#87baff"),
        new("紫色", "#7644cd", "#c5a3ff"), new("玫红", "#bf3160", "#ff9ab4"),
        new("琥珀", "#ab5509", "#ffc16b")
    ];

    public static bool IsColor(string? hex) => hex is not null && Regex.IsMatch(hex, @"\A#[0-9a-fA-F]{6}\z");

    public ThemeSettings Normalize()
    {
        var pair = Palette.FirstOrDefault(x => x.Light == Light);
        var light = IsColor(Light) ? Light : Palette[0].Light;
        var dark = IsColor(Dark) ? Dark : (pair ?? Palette[0]).Dark;
        return this with
        {
            Light = light, Dark = dark, Radius = Math.Clamp(Radius, 0, 18),
            Height = Math.Clamp(Height, 32, 44), Space = Math.Clamp(Space, 3, 6),
            Font = Math.Clamp(Font, 13, 16), Focus = Math.Clamp(Focus, 2, 4)
        };
    }

    public static double Contrast(string ink, string paper)
    {
        static double Luminance(string hex)
        {
            static double Channel(string channel)
            {
                var n = Convert.ToInt32(channel, 16) / 255d;
                return n <= .04045 ? n / 12.92 : Math.Pow((n + .055) / 1.055, 2.4);
            }
            return .2126 * Channel(hex[1..3]) + .7152 * Channel(hex[3..5]) + .0722 * Channel(hex[5..7]);
        }

        var a = Luminance(ink);
        var b = Luminance(paper);
        return (Math.Max(a, b) + .05) / (Math.Min(a, b) + .05);
    }

    [JsonIgnore] public string Css => $$"""
        :root, [data-vela-theme] {
          --vela-accent: light-dark({{Light}}, {{Dark}});
          --vela-primary: var(--vela-{{(AccentButton ? "accent" : "text")}});
          --vela-on-primary: var(--vela-background);
          --vela-radius: {{Radius}}px;
          --vela-height: {{Height}}px;
          --vela-space: {{Space}}px;
          --vela-font: {{Font}}px;
          --vela-focus-width: {{Focus}}px;
        }
        """;
}
