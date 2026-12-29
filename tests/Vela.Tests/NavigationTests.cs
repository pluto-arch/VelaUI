using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.Extensions.DependencyInjection;
using Vela.Blazor;
using Xunit;

namespace Vela.Tests;

public sealed class NavigationTests : BunitContext
{
    private static readonly VLink[] Pages = [
        new("Home", "./") { Match = NavLinkMatch.Prefix },
        new("Work") {
            Icon = VNavIcons.Folder,
            Children = [
                new("Projects", "projects") { Match = NavLinkMatch.Prefix },
                new("Reports", "projects/reports") { Match = NavLinkMatch.Prefix },
                new("Daily", "projects/reports/daily"),
                new("Team", "team")
            ]
        },
        new("Settings", "settings"),
        new("Account", "settings?tab=account"),
        new("Billing", "settings?tab=account#billing")
    ];

    [Theory]
    [InlineData("./", "Home")]
    [InlineData("PROJECTS/42/?page=1#activity", "Projects")]
    [InlineData("projects/reports/42", "Reports")]
    [InlineData("projects/reports/daily", "Daily")]
    [InlineData("settings?tab=account#billing", "Billing")]
    [InlineData("settings?tab=account#profile", "Account")]
    [InlineData("settings?tab=team", "Settings")]
    [InlineData("projects-old", null)]
    [InlineData("https://other.invalid/projects", null)]
    public void SingleBestMatch(string current, string? expected)
    {
        SetRendererInfo(new RendererInfo("WebAssembly", true));
        var cut = Render<VNavigationMenu>(p => p.Add(c => c.Items, Pages).Add(c => c.Current, current)
            .Add(c => c.Vertical, true));
        var selected = cut.FindAll("[aria-current=page]");
        if (expected is null) Assert.Empty(selected);
        else Assert.Equal(expected, Assert.Single(selected).GetAttribute("aria-label"));
    }

    [Fact]
    public void LayoutAndBreadcrumbFollowNavigationWithoutBeingRemounted()
    {
        SetRendererInfo(new RendererInfo("Server", true));
        var manager = Services.GetRequiredService<NavigationManager>();
        var cut = Render<VAppShell>(p => p.Add(c => c.Title, "Fallback").Add(c => c.Items, Pages)
            .Add(c => c.ShowBreadcrumbs, true));
        manager.NavigateTo("projects/23");
        cut.WaitForAssertion(() => Assert.Equal("Projects", cut.Find(".v-navigation [aria-current]").TextContent.Trim()));
        Assert.Equal("Work", cut.Find(".v-breadcrumb li").TextContent.Trim());
        Assert.Equal("Projects", cut.Find(".v-breadcrumb [aria-current]").TextContent.Trim());
        cut.Find(".v-nav-row button").Click();
        Assert.Empty(cut.FindAll(".v-nav-list"));
        manager.NavigateTo("team");
        cut.WaitForAssertion(() => Assert.Equal("Team", cut.Find(".v-navigation [aria-current]").TextContent.Trim()));
        Assert.Equal("Team", cut.Find(".v-breadcrumb [aria-current]").TextContent.Trim());
        manager.NavigateTo("unknown");
        cut.WaitForAssertion(() => Assert.Equal("Fallback", cut.Find("[data-part=topbar] strong").TextContent));
    }

    [Fact]
    public void PathsAreRelativeToTheApplicationBase()
    {
        Services.AddSingleton<NavigationManager>(new SubpathNavigation());
        VLink[] links = [new("Other app", "/projects"), new("List", "projects") { Match = NavLinkMatch.Prefix }];
        var cut = Render<VBreadcrumb>(p => p.Add(c => c.Routes, links).Add(c => c.CurrentLabel, "Atlas"));
        Assert.Equal("projects", cut.Find("a").GetAttribute("href"));
        Assert.Equal("Atlas", cut.Find("[aria-current]").TextContent);
    }

    [Fact]
    public void StaticShellExposesAllDestinationsWithoutInteractiveControls()
    {
        SetRendererInfo(new RendererInfo("Static", false));
        var cut = Render<VAppShell>(p => p.Add(c => c.Title, "Studio").Add(c => c.Items, Pages)
            .Add(c => c.Collapsed, true));
        Assert.Equal(8, cut.FindAll(".v-navigation a").Count);
        Assert.Empty(cut.FindAll("button,[popover]"));
    }

    [Fact]
    public void SidebarRetainsIconsAndExposesButtonsForLocalSections()
    {
        SetRendererInfo(new RendererInfo("Server", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        var sidebar = Render<VSidebar>(p => p.Add(c => c.Title, "App").Add(c => c.Items, Pages));
        sidebar.Find(".v-button").Click();
        Assert.NotNull(sidebar.Find("[data-compact=True] button[aria-label=Work] svg"));
        Assert.Equal("H", sidebar.Find("[aria-label=Home] .v-nav-icon").TextContent.Trim());
        VLink? selected = null;
        var local = Render<VNavigationMenu>(p => p.Add(c => c.Items, Pages).Add(c => c.Vertical, true)
            .Add(c => c.OnSelect, node => selected = node));
        local.Find("button[aria-label=Home]").Click();
        Assert.Same(Pages[0], selected);
        Assert.Empty(local.FindAll("a"));
    }

    private sealed class SubpathNavigation : NavigationManager
    {
        public SubpathNavigation() => Initialize("https://example.org/portal/", "https://example.org/portal/projects/1");
    }
}
