using Bunit;
using Microsoft.AspNetCore.Components;
using Vela.Blazor;
using Xunit;

namespace Vela.Tests;

public sealed class EnterpriseTests : BunitContext
{
    [Fact]
    public void NumberUsesMinimumAsStepOriginAcrossZero()
    {
        decimal? value = -1.25m;
        var cut = Render<VNumberInput>(p => p.Add(x => x.Min, value).Add(x => x.Max, 3m)
            .Add(x => x.Step, 0.5m).Add(x => x.Value, value).Add(x => x.ValueExpression, () => value)
            .Add(x => x.ValueChanged, n => value = n));
        var input = cut.Find("input");
        input.Change("0.25");
        Assert.Equal(0.25m, value);
        input.Change("1.00");
        input.Change("3.25");
        Assert.Equal(0.25m, value);
        input.Change("");
        Assert.Null(value);
    }

    [Fact]
    public void TimeAcceptsBothSidesOfMidnightAndRejectsDaytime()
    {
        SetRendererInfo(new RendererInfo("Server", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        TimeOnly? value = null;
        var cut = Render<VTimePicker>(p => p.Add(x => x.Min, new TimeOnly(22, 0)).Add(x => x.Max, new TimeOnly(6, 0))
            .Add(x => x.Seconds, true).Add(x => x.ValueExpression, () => value).Add(x => x.ValueChanged, t => value = t));
        var input = cut.Find("input");
        input.Change("23:30:10");
        Assert.Equal(new TimeOnly(23, 30, 10), value);
        input.Change("06:00");
        input.Change("06:00:01");
        Assert.Equal(new TimeOnly(6, 0), value);
    }

    [Fact]
    public void CascaderRetainsPartialPathUntilLeafIsChosen()
    {
        string? value = "x";
        VTreeNode[] items = [new("x", "X"), new("a", "A", [new("b", "B")])];
        var cut = Render<VCascader>(p => p.Add(x => x.Items, items).Add(x => x.Value, value)
            .Add(x => x.ValueExpression, () => value).Add(x => x.ValueChanged, v => value = v));
        cut.Find("select").Change("a");
        Assert.Null(value);
        cut.Render(p => p.Add(x => x.Value, value));
        cut.FindAll("select")[1].Change("b");
        Assert.Equal("b", value);
        cut.Render(p => p.Add(x => x.Value, (string?)null));
        Assert.Single(cut.FindAll("select"));
    }

    [Fact]
    public void TreeSelectExpandsCurrentPathAndOnlyCommitsAllowedLeaves()
    {
        SetRendererInfo(new RendererInfo("Server", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        string? value = "a";
        VTreeNode[] items = [new("team", "Team", [new("a", "A"), new("b", "B"), new("c", "C", Disabled: true)])];
        var cut = Render<VTreeSelect>(p => p.Add(x => x.Items, items).Add(x => x.LeafOnly, true)
            .Add(x => x.Value, value).Add(x => x.ValueExpression, () => value).Add(x => x.ValueChanged, v => value = v));
        Assert.Empty(cut.FindAll("dialog"));
        cut.Find("button[aria-haspopup=tree]").Click();
        Assert.Equal("A", cut.Find("[popover=auto] [aria-selected=true]").TextContent.Trim());
        cut.Find("[aria-label=C]").Click();
        cut.Find("[aria-label=Team]").Click();
        Assert.Equal("a", value);
        Assert.Single(cut.FindAll("[role=treeitem]"));
        cut.Find("[aria-label=Team]").Click();
        cut.Find("[aria-label=B]").Click();
        Assert.Equal("b", value);
        Assert.Equal("b", cut.Find("input[type=hidden]").GetAttribute("value"));
        cut.Find("button[aria-haspopup=tree]").Click();
        cut.Find("[popover] button").Click();
        Assert.Null(value);
    }

    [Fact]
    public void TreeSearchKeepsAllMatchingAncestorsAndIndependentSelections()
    {
        SetRendererInfo(new RendererInfo("Server", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        string[] values = ["locked", "x"];
        VTreeNode[] items = [
            new("a", "First", [new("sub", "Folder", [new("api1", "API Guide"), new("x", "X")])]),
            new("b", "Second", [new("api2", "Other Api")]),
            new("disabled", "Disabled", [new("locked", "Locked")], Disabled: true)
        ];
        var cut = Render<VTreeSelect>(p => p.Add(x => x.Items, items).Add(x => x.Multiple, true)
            .Add(x => x.Searchable, true).Add(x => x.LeafOnly, true)
            .Add(x => x.Values, values).Add(x => x.ValuesExpression, () => values)
            .Add(x => x.ValuesChanged, next => values = next));
        cut.Find("button[aria-haspopup=tree]").Click();
        cut.Find("input[type=search]").Input("  api ");
        Assert.Equal(3, cut.FindAll("[role=treeitem][aria-expanded=true]").Count);
        Assert.Equal(2, cut.FindAll("[role=treeitem][data-match]").Count);
        Assert.Empty(cut.FindAll("[aria-label=X]"));
        cut.Find("[aria-label='API Guide']").Click();
        cut.Find("[aria-label='Other Api']").Click();
        Assert.Equal(new[] { "locked", "x", "api1", "api2" }, values);
        Assert.Equal(4, cut.FindAll("input[type=hidden]").Count);
        cut.Find("input[type=search]").Input("nothing");
        Assert.Empty(cut.FindAll("[role=treeitem]"));
        cut.Find("input[type=search]").Input("");
        Assert.Equal(3, cut.FindAll("[aria-selected=true]").Count);
        cut.Find("[aria-label='API Guide']").Click();
        Assert.DoesNotContain("api1", values);
        cut.Find("[data-part=actions] button").Click();
        Assert.Equal("locked", Assert.Single(values));
    }

    [Fact]
    public void TreeKeysAreUniqueAcrossLevels()
    {
        string? value = null;
        Assert.Throws<ArgumentException>(() => Render<VTreeSelect>(p => p.Add(x => x.ValueExpression, () => value)
            .Add(x => x.Items, [new("a", "A", [new("a", "Child")])])));
    }

    [Fact]
    public void MultiSelectPreservesLockedValuesWhenClearing()
    {
        JSInterop.Mode = JSRuntimeMode.Loose;
        string[] value = ["a"];
        var cut = Render<VMultiSelect>(p => p.Add(x => x.Options, [new("a", "A", true), new("b", "B"), new("c", "C")])
            .Add(x => x.MaxSelected, 2).Add(x => x.Value, value).Add(x => x.ValueExpression, () => value)
            .Add(x => x.ValueChanged, keys => value = keys));
        cut.FindAll("input[type=checkbox]")[1].Change(true);
        Assert.Equal(2, value.Length);
        Assert.True(cut.FindAll("input[type=checkbox]")[2].HasAttribute("disabled"));
        cut.Find("[popover] button").Click();
        Assert.Equal("a", Assert.Single(value));
    }

    [Fact]
    public void FileManagerRejectsCyclesEvenOutsideTheOpenFolder()
    {
        Assert.Throws<ArgumentException>(() => Render<VFileManager>(p => p.Add(x => x.Items,
            [new("file", "file"), new("a", "A", "b", true), new("b", "B", "a", true)])));
    }

    [Fact]
    public void KanbanChecksCapacityAndWaitsForTheHostToCommit()
    {
        var moves = new List<VKanbanMove>();
        var cut = Render<VKanban>(p => p.Add(x => x.Label, "Tasks").Add(x => x.Lanes,
                [new("a", "Ready"), new("b", "Active", 1), new("c", "Done")])
            .Add(x => x.Items, [new("one", "a", "One"), new("two", "b", "Two", Locked: true)])
            .Add(x => x.OnMove, moves.Add));
        var controls = cut.FindAll("select");
        Assert.True(controls[1].HasAttribute("disabled"));
        controls[0].Change("b");
        Assert.Empty(moves);
        cut.Find("select").Change("c");
        Assert.Equal(new VKanbanMove("one", "a", "c"), Assert.Single(moves));
        Assert.Empty(cut.FindAll("section:last-child article"));
    }

    [Fact]
    public async Task StepperCancelsPendingValidationOnDisposal()
    {
        var result = new TaskCompletionSource<string?>(TaskCreationOptions.RunContinuationsAsynchronously);
        CancellationToken token = default;
        var finished = false;
        RenderFragment<int> body = index => builder => builder.AddContent(0, index);
        var cut = Render<VStepper>(p => p.Add(x => x.Steps, ["Confirm"]).Add(x => x.ChildContent, body)
            .Add(x => x.ValidateStep, (_, t) => { token = t; return result.Task; })
            .Add(x => x.OnFinish, () => finished = true));
        var pending = cut.Find("[data-part=actions] button:last-child").ClickAsync();
        cut.WaitForAssertion(() => Assert.True(token.CanBeCanceled));
        await DisposeComponentsAsync();
        Assert.True(token.IsCancellationRequested);
        result.SetResult(null);
        await pending;
        Assert.False(finished);
    }

    [Fact]
    public void MultiSortKeepsPrimaryKeyCompatibleWithPagedProviders()
    {
        List<VGridQuery> requests = [];
        var cut = Render<VDataGrid<int>>(p => p.Add(x => x.Caption, "Tasks").Add(x => x.RowKey, n => n.ToString())
            .Add(x => x.Columns, [new("id", "Id", n => n), new("cost", "Cost", n => 10 - n)])
            .Add(x => x.MultiSort, true).Add(x => x.ItemsProvider, (q, _) =>
            {
                requests.Add(q);
                return Task.FromResult(new VGridResult<int>([1, 2], 2));
            }));
        void Sort(int index) => cut.FindAll("[data-part=sort]")[index].Click();
        Sort(1);
        Sort(0);
        Sort(1);
        Assert.Equal("cost", requests[^1].SortKey);
        Assert.True(requests[^1].Descending);
        Assert.Equal([new VGridSort("cost", true), new VGridSort("id", false)], requests[^1].Sorts);
        Sort(1);
        Assert.Equal("id", requests[^1].SortKey);
        Assert.False(requests[^1].Descending);
        Assert.Empty(requests[0].Sorts);
    }

    [Theory]
    [InlineData(null, false)]
    [InlineData(192, true)]
    public void RemoteWindowsRequireHeightAndDisallowClientExport(int? height, bool export)
    {
        Assert.Throws<InvalidOperationException>(() => Render<VDataGrid<int>>(p => p
            .Add(x => x.Caption, "Tasks").Add(x => x.Columns, [new("id", "Id", n => n)])
            .Add(x => x.RowKey, n => n.ToString()).Add(x => x.VirtualHeight, height).Add(x => x.Exportable, export)
            .Add(x => x.WindowProvider, (_, _) => Task.FromResult(new VGridResult<int>([], 0)))));
    }

    [Fact]
    public void CsvQuotesNewlinesAndPrefixesFormulaTextButKeepsNegativeNumbers()
    {
        VGridColumn<string>[] columns = [new("text", "Text", s => s), new("value", "Cost", _ => -1.5m)];
        var csv = VGridCsv.Write(columns, ["  =1+1", "a,\"b\"\nc"]);
        Assert.Equal("\"Text\",\"Cost\"\r\n\"'  =1+1\",\"-1.5\"\r\n\"a,\"\"b\"\"\nc\",\"-1.5\"\r\n", csv);
    }
}
