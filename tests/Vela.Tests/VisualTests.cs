using System.Globalization;
using System.Text.Json;
using Bunit;
using Vela.Blazor;
using Xunit;

namespace Vela.Tests;

public sealed class VisualTests : BunitContext
{
    [Fact]
    public void PresetsRoundTripAndNormalizeUntrustedSettingsBeforeExport()
    {
        foreach (var theme in new[] { VTheme.Default, VTheme.Harbor, VTheme.Iris, VTheme.Dune })
        {
            Assert.Equal(theme, JsonSerializer.Deserialize<VTheme>(JsonSerializer.Serialize(theme)));
            Assert.Contains(theme.Style, theme.Css);
            Assert.True(VTheme.Contrast(theme.Light, "#ffffff") >= 4.5);
            Assert.True(VTheme.Contrast(theme.Dark, "#191c1b") >= 4.5);
        }
        var unsafeTheme = new VTheme(Light: "#ffffff; display:none", Dark: "#000000}", Speed: 700, Font: -2,
            Typeface: (VTypeface)500, ButtonRadius: -1, InputRadius: 150);
        Assert.DoesNotContain("display", unsafeTheme.Style);
        Assert.Equal(VTheme.Default with { Font = 13, Speed = 300, ButtonRadius = 0, InputRadius = 24 }, unsafeTheme.Normalize());
        Assert.Equal(150, JsonSerializer.Deserialize<VTheme>("{}")!.Speed);
    }

    [Fact]
    public void BrandButtonUsesMoreLegibleForegroundForEachMode()
    {
        var theme = new VTheme(Light: "#efefef", Dark: "#151515", AccentButton: true);
        Assert.Contains("--vela-on-primary: light-dark(#000000, #ffffff)", theme.Style);
        Assert.Equal(21, VTheme.Contrast("#ffffff", "#000000"));
    }

    [Fact]
    public void OriginalBarClampsVisualButRetainsRawValue()
    {
        var cut = Chart(VChartKind.Bar, [new("A", 123)], max: 100);
        Assert.Equal("width:100%", cut.Find("div div div").GetAttribute("style"));
        Assert.Equal("123", cut.Find("strong").TextContent);
        Assert.Empty(cut.FindAll("button"));
    }

    [Fact]
    public void ComparisonAndComboRequireAlignedSeries()
    {
        Assert.Throws<ArgumentException>(() => Chart(VChartKind.Combo, [new("A", 5)]));
        Assert.Throws<ArgumentException>(() => Chart(VChartKind.Area, [new("A", 5)], [new("B", 4)]));
        Assert.Throws<ArgumentException>(() => Chart(VChartKind.Line, [new("A", 5)], [new("A", -2)]));
        Assert.Throws<ArgumentException>(() => Chart(VChartKind.Donut, [new("A", 1)], max: 3));
    }

    [Fact]
    public void ComboUsesOneAxisAndRetainsValuesForStaticReaders()
    {
        var cut = Chart(VChartKind.Combo, [new("A", 2), new("B", 6)], [new("A", 8), new("B", 4)]);
        Assert.Equal("25", cut.Find("rect").GetAttribute("height"));
        Assert.Equal("25,0 75,50", cut.Find("polyline").GetAttribute("points"));
        Assert.Contains("B · Runs 6 · Goal 4", cut.Find("details").TextContent);
    }

    [Fact]
    public void AreaCoordinatesAreInvariantAndGradientsDoNotCollide()
    {
        var culture = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo("fr-FR");
            var cut = Chart(VChartKind.Area, [new("A", 1.25m)], max: 10);
            Assert.Equal("50,87.5", cut.Find("polyline").GetAttribute("points"));
            var other = Chart(VChartKind.Area, [new("B", 0)]);
            Assert.NotEqual(cut.Find("polygon").GetAttribute("fill"), other.Find("polygon").GetAttribute("fill"));
            Assert.Equal("50,100", other.Find("polyline").GetAttribute("points"));
        }
        finally { CultureInfo.CurrentCulture = culture; }
    }

    [Fact]
    public void DonutHandlesZeroAndDecimalTotals()
    {
        var cut = Chart(VChartKind.Donut, [new("A", 0), new("B", 0)]);
        Assert.Single(cut.FindAll("circle"));
        Assert.Contains("0%", cut.Find("button").TextContent);
        cut.Render(p => p.Add(c => c.Items, [new("A", 0.5m), new("B", 2)]));
        Assert.Equal("20 100", cut.FindAll("circle")[1].GetAttribute("stroke-dasharray"));
        Assert.Equal("-20", cut.FindAll("circle")[2].GetAttribute("stroke-dashoffset"));
        Assert.Contains("2.5", cut.Find("[data-part=ring]").TextContent);
    }

    [Fact]
    public void SelectionDoesNotSurviveReplacementByAnotherLabel()
    {
        var selected = new List<VDataPoint>();
        var cut = Chart(VChartKind.Line, [new("A", 2)]);
        cut.Render(p => p.Add(c => c.OnSelect, selected.Add));
        cut.Find("button").Click();
        Assert.Equal("A", Assert.Single(selected).Label);
        Assert.Equal("true", cut.Find("button").GetAttribute("aria-pressed"));
        cut.Render(p => p.Add(c => c.Items, [new("B", 3)]));
        Assert.Equal("false", cut.Find("button").GetAttribute("aria-pressed"));
        cut.Find("button").Click();
        cut.Find("button").Click();
        Assert.Equal(2, selected.Count);
    }

    private IRenderedComponent<VChart> Chart(VChartKind kind, VDataPoint[] items,
        VDataPoint[]? comparison = null, decimal? max = null) =>
        Render<VChart>(p => p.Add(c => c.Title, "Runs").Add(c => c.Kind, kind).Add(c => c.Items, items)
            .Add(c => c.Comparison, comparison).Add(c => c.ComparisonName, "Goal").Add(c => c.Max, max));
}
