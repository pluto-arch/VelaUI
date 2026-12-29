using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Vela.Blazor;

public enum VTypeface { Inherit, Sans, Rounded, Serif, Mono }

/// <summary>Portable Vela tokens. Apply Style on a data-vela-theme container or load Css after vela.css.</summary>
public sealed record VTheme(string Light = "#08796a", string Dark = "#5ddeca", int Radius = 8,
    int Height = 36, int Space = 4, int Font = 14, int Focus = 2, bool AccentButton = false,
    int? ButtonRadius = null, int? InputRadius = null, int? PanelRadius = null,
    VTypeface Typeface = VTypeface.Inherit, int Speed = 150)
{
    public static VTheme Default { get; } = new();
    public static VTheme Harbor { get; } = new("#245ac8", "#91baff", 5, 32, 3, 13,
        AccentButton: true, Typeface: VTypeface.Sans, Speed: 100);
    public static VTheme Iris { get; } = new("#7042c1", "#c9afff", 12, 38, 4,
        AccentButton: true, ButtonRadius: 24, PanelRadius: 18, Typeface: VTypeface.Rounded, Speed: 200);
    public static VTheme Dune { get; } = new("#97491f", "#ffc08a", 3, 42, 5, 15,
        AccentButton: true, Typeface: VTypeface.Serif, Speed: 220);

    public static bool IsColor(string? hex) => hex is not null && Regex.IsMatch(hex, @"\A#[0-9a-fA-F]{6}\z");

    public VTheme Normalize() => this with
    {
        ButtonRadius = ButtonRadius is int button ? Math.Clamp(button, 0, 32) : null,
        InputRadius = InputRadius is int input ? Math.Clamp(input, 0, 24) : null,
        PanelRadius = PanelRadius is int panel ? Math.Clamp(panel, 0, 32) : null,
        Light = IsColor(Light) ? Light : Default.Light, Dark = IsColor(Dark) ? Dark : Default.Dark,
        Radius = Math.Clamp(Radius, 0, 18), Height = Math.Clamp(Height, 32, 44), Space = Math.Clamp(Space, 3, 6),
        Font = Math.Clamp(Font, 13, 16), Focus = Math.Clamp(Focus, 2, 4), Speed = Math.Clamp(Speed, 0, 300),
        Typeface = Enum.IsDefined(Typeface) ? Typeface : VTypeface.Inherit
    };

    public static double Contrast(string ink, string paper)
    {
        if (!IsColor(ink) || !IsColor(paper)) throw new ArgumentException("Use six-digit hex colors.");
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

    private static string Foreground(string hex) =>
        Contrast(hex, "#ffffff") >= Contrast(hex, "#000000") ? "#ffffff" : "#000000";

    private static string Override(string name, int? value) =>
        value.HasValue ? $"\n  --vela-{name}-radius: {value}px;" : "";

    [JsonIgnore] public string FontStack => Typeface switch
    {
        VTypeface.Sans => "system-ui, 'PingFang SC', 'Microsoft YaHei', sans-serif",
        VTypeface.Rounded => "ui-rounded, 'Hiragino Maru Gothic ProN', system-ui, sans-serif",
        VTypeface.Serif => "ui-serif, Georgia, 'Songti SC', SimSun, serif",
        VTypeface.Mono => "ui-monospace, Menlo, Consolas, monospace",
        _ => "inherit"
    };

    [JsonIgnore] public string Style => Normalize().Declarations();
    [JsonIgnore] public string Css => ":root, [data-vela-theme] {\n  " + Style + "\n}";

    private string Declarations()
    {
        var onAccent = $"light-dark({Foreground(Light)}, {Foreground(Dark)})";
        var ink = AccentButton ? onAccent : "var(--vela-background)";
        var family = Typeface == VTypeface.Inherit ? "" : $"\n  --vela-family: {FontStack};";
        return $$"""
            --vela-accent: light-dark({{Light}}, {{Dark}});
              --vela-on-accent: {{onAccent}};
              --vela-primary: var(--vela-{{(AccentButton ? "accent" : "text")}});
              --vela-on-primary: {{ink}};
              --vela-radius: {{Radius}}px;{{Override("button", ButtonRadius)}}{{Override("input", InputRadius)}}{{Override("panel", PanelRadius)}}
              --vela-height: {{Height}}px;
              --vela-space: {{Space}}px;
              --vela-font: {{Font}}px;{{family}}
              --vela-focus-width: {{Focus}}px;
              --vela-speed: {{Speed}}ms;
            """;
    }
}
