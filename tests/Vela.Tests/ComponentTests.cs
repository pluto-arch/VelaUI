using System.Globalization;
using Bunit;
using Microsoft.JSInterop;
using Vela.Blazor;
using Xunit;

namespace Vela.Tests;

public sealed class ComponentTests : BunitContext
{
    [Fact]
    public void LocaleTemplatesAcceptTheSameArguments()
    {
        foreach (var property in typeof(VelaLocale).GetProperties())
        {
            if (property.PropertyType != typeof(string) ||
                property.Name is nameof(VelaLocale.DateFormat) or nameof(VelaLocale.MonthFormat)) continue;
            var english = (string)property.GetValue(VelaLocale.English)!;
            var chinese = (string)property.GetValue(VelaLocale.Chinese)!;
            Assert.False(string.IsNullOrWhiteSpace(english), property.Name);
            Assert.False(string.IsNullOrWhiteSpace(chinese), property.Name);
            Assert.NotEqual(english, chinese);
            Assert.Equal(System.Text.CompositeFormat.Parse(english).MinimumArgumentCount,
                System.Text.CompositeFormat.Parse(chinese).MinimumArgumentCount);
        }
    }

    [Theory]
    [InlineData("zh-CN", "上一页")]
    [InlineData("en-US", "Previous page")]
    [InlineData("en-GB", "Previous page")]
    [InlineData("", "上一页")]
    public void RespectsAmbientUICulture(string name, string expected)
    {
        var original = CultureInfo.CurrentUICulture;
        try
        {
            CultureInfo.CurrentUICulture = CultureInfo.GetCultureInfo(name);
            var cut = Render<VPagination>(p => p.Add(x => x.TotalItems, 20));
            Assert.Equal(expected, cut.Find("button").GetAttribute("aria-label"));
        }
        finally { CultureInfo.CurrentUICulture = original; }
    }

    [Fact]
    public void ChangingLocalePreservesStateAndExplicitLabels()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var cut = Render<LocaleSample>();
        Assert.Equal("Orders", cut.Find("nav").GetAttribute("aria-label"));
        Assert.Equal("分页", cut.FindAll("nav")[1].GetAttribute("aria-label"));
        Assert.Equal(VelaLocale.English.Culture.DateTimeFormat.GetShortestDayName(DayOfWeek.Sunday), cut.Find("[data-part=days] span").TextContent);
        Assert.Contains("February 2028", cut.Markup);
        Assert.Contains("1 record", cut.Markup);
        var approve = cut.Find(".v-agent-steps button");
        Assert.Equal("Allow once", approve.TextContent.Trim());
        approve.Click();
        cut.Find("button").Click();
        Assert.Equal("export", cut.Find("output").TextContent);
        Assert.Equal("Orders", cut.Find("nav").GetAttribute("aria-label"));
        Assert.Equal(VelaLocale.Chinese.Culture.DateTimeFormat.GetShortestDayName(DayOfWeek.Monday), cut.Find("[data-part=days] span").TextContent);
        Assert.Contains("共 1 条", cut.Find(".v-grid").TextContent);
        Assert.Equal("批准", cut.Find(".v-agent-steps button").TextContent.Trim());
    }

    [Theory]
    [InlineData(2027, 1, "2027-11-15")]
    [InlineData(2027, 29, "2027-11-29")]
    [InlineData(2029, 29, "2029-01-07")]
    public void ChoosingAYearAndMonthOnlyMovesTheCursorAndRespectsDateBounds(int year, int originalDay, string expected)
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var changes = new List<DateOnly?>();
        var cut = Render<VCalendar>(p => p.Add(x => x.Value, new DateOnly(2028, 2, originalDay))
            .Add(x => x.Min, new DateOnly(2027, 11, 15)).Add(x => x.Max, new DateOnly(2029, 1, 7))
            .Add(x => x.ValueChanged, (DateOnly? value) => changes.Add(value)));
        cut.Find("[data-part=heading]").Click();
        var enabled = cut.FindAll("[data-part=years] button:enabled");
        Assert.Equal(["2027", "2028", "2029"], enabled.Select(x => x.TextContent));
        enabled.Single(x => x.TextContent == year.ToString(CultureInfo.InvariantCulture)).Click();
        Assert.Empty(changes);
        var months = cut.FindAll("[data-part=months] button:enabled");
        Assert.Equal(year == 2027 ? 2 : 1, months.Count);
        months[0].Click();
        Assert.Empty(changes);
        var day = cut.Find("[data-part=days] [tabindex='0']");
        Assert.Equal(expected, day.GetAttribute("aria-label"));
        day.Click();
        Assert.Equal(DateOnly.ParseExact(expected, "yyyy-MM-dd", CultureInfo.InvariantCulture), Assert.Single(changes));
    }

    [Theory]
    [InlineData(false, false, "idle")]
    [InlineData(false, true, "loading")]
    [InlineData(true, false, "disabled")]
    public void ButtonsExposeStateAndGuardCallbacks(bool disabled, bool loading, string state)
    {
        var count = 0;
        var cut = Render<VButton>(p => p.Add(x => x.Loading, loading)
            .Add(x => x.Disabled, disabled).Add(x => x.OnClick, () => count++));
        var button = cut.Find("button");
        Assert.Equal(state, button.GetAttribute("data-state"));
        Assert.Equal(disabled || loading, button.HasAttribute("disabled"));
        Assert.Equal(loading, button.HasAttribute("aria-busy"));
        button.Click();
        Assert.Equal(state == "idle" ? 1 : 0, count);
    }

    [Fact]
    public void SelectRetainsMappedValueAndConvertsChanges()
    {
        int? role = 2;
        VOption[] options = [new("", "All"), new("1", "Reader", true), new("2", "Editor")];
        var cut = Render<VSelect<int?>>(p => p.Add(x => x.Items, options)
            .Add(x => x.Value, role).Add(x => x.ValueExpression, () => role)
            .Add(x => x.ValueChanged, value => role = value));
        Assert.Equal("Editor", cut.Find("option[selected]").TextContent);
        Assert.Equal("Reader", cut.Find("option[disabled]").TextContent);
        cut.Find("select").Change("");
        Assert.Null(role);
    }

    [Fact]
    public void SelectRejectsAmbiguousOptions()
    {
        var value = "a";
        Assert.Throws<InvalidOperationException>(() => Render<VSelect<string>>(p =>
            p.Add(x => x.ValueExpression, () => value).Add(x => x.Items, Array.Empty<VOption>())
             .AddChildContent("<option>a</option>")));
    }

    [Fact]
    public void TabsRejectDuplicateKeys()
    {
        Assert.Throws<ArgumentException>(() => Render<VTabs>(p =>
            p.Add(x => x.Items, new VTab[] { new("a", "A"), new("a", "B") })));
    }

    [Fact]
    public void NativeDetailsCannotAlsoBeControlled()
    {
        Assert.Throws<InvalidOperationException>(() => Render<VDisclosure>(p =>
            p.Add(x => x.Name, "group").Add(x => x.OpenChanged, _ => { })));
    }

    [Fact]
    public void PaginationClampsWithoutOverflow()
    {
        var cut = Render<VPagination>(p => p.Add(x => x.Page, int.MaxValue)
            .Add(x => x.TotalItems, int.MaxValue).Add(x => x.PageSize, 1));
        Assert.Equal(int.MaxValue.ToString(), cut.Find("[aria-current=page]").TextContent.Trim());
        Assert.True(cut.FindAll("button")[^1].HasAttribute("disabled"));
    }

    [Fact]
    public void DialogSurvivesDisconnectedJavascript()
    {
        var module = JSInterop.SetupModule("./_content/Vela.Blazor/dialog.js");
        module.SetupVoid("sync", _ => true).SetException(new JSDisconnectedException("Disconnected"));
        var cut = Render<VDialog>(p => p.Add(x => x.Title, "Invite").Add(x => x.Open, true));
        Assert.Single(module.Invocations["sync"]);
        cut.Render(p => p.Add(x => x.Open, false));
        Assert.Single(module.Invocations["sync"]);
    }

    [Fact]
    public void PromptSendsLatestEditBeforeParentRendersAndAcceptsParentReset()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        var edits = new List<string>();
        var sent = new List<string>();
        var cut = Render<VPromptInput>(p => p.Add(x => x.Value, "initial")
            .Add(x => x.ValueChanged, edits.Add).Add(x => x.OnSend, sent.Add));
        cut.Find("textarea").Input("中文");
        cut.Find("textarea").Input("中文\ntest");
        cut.Find("button").Click();
        Assert.Equal("中文\ntest", Assert.Single(sent));
        Assert.Equal(new[] { "中文", "中文\ntest", "" }, edits);
        Assert.True(cut.Find("button").HasAttribute("disabled"));
        cut.Render(p => p.Add(x => x.Value, "restored"));
        cut.Find("button").Click();
        Assert.Equal("restored", sent.Last());
    }

    [Fact]
    public void MarkdownOnlyRendersPermittedLinks()
    {
        var cut = Render<VMarkdown>(p => p.Add(x => x.Text,
            "<script>demo</script> [local](javascript:test) [link](https://example.org/) ![image](https://example.org/logo)"));
        Assert.Empty(cut.FindAll("script,img"));
        Assert.Equal("https://example.org/", Assert.Single(cut.FindAll("a")).GetAttribute("href"));
    }

    [Fact]
    public void RejectsDuplicateAgentStepIds()
    {
        var step = new VAgentStep("read", "Read", VRunState.Pending);
        Assert.Throws<ArgumentException>(() => Render<VAgentSteps>(p => p.Add(x => x.Items, new[] {step, step})));
    }
}
