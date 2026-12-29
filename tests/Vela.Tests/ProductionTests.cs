using System.ComponentModel.DataAnnotations;
using Bunit;
using Microsoft.AspNetCore.Components.Forms;
using Vela.Blazor;
using Xunit;

namespace Vela.Tests;

public sealed class ProductionTests : BunitContext
{
    private sealed class Model
    {
        [Required(ErrorMessage = "Required")]
        public string? Name { get; set; } = "draft";
    }

    [Fact]
    public void InvalidModelSkipsRemoteValidation()
    {
        var calls = 0;
        var cut = Render<VForm<Model>>(p => p.Add(x => x.Model, new Model { Name = "" })
            .Add(x => x.ValidateAsync, (_, _) => { calls++; return Task.FromResult<IReadOnlyList<VFormError>>([]); })
            .AddChildContent("Demo"));
        cut.Find("form").Submit();
        var context = cut.FindComponent<EditForm>().Instance.EditContext!;
        Assert.Equal("Required", Assert.Single(context.GetValidationMessages()));
        Assert.Equal(0, calls);
    }

    [Fact]
    public async Task DuplicateSubmitIsIgnoredUntilSaveFinishes()
    {
        var calls = 0;
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cut = Render<VForm<Model>>(p => p.Add(x => x.Model, new Model())
            .Add(x => x.OnValidSubmit, async _ => { calls++; await release.Task; })
            .AddChildContent("Demo"));
        var submit = cut.Find("form").SubmitAsync();
        cut.WaitForAssertion(() => Assert.True(cut.Find("fieldset").HasAttribute("disabled")));
        await cut.Find("form").SubmitAsync();
        release.SetResult();
        await submit;
        Assert.Equal(1, calls);
        Assert.False(cut.Find("fieldset").HasAttribute("disabled"));
    }

    [Fact]
    public void FailedValidationCanRetryWithoutStaleErrors()
    {
        var attempts = 0;
        var saved = 0;
        var errors = new List<Exception>();
        var cut = Render<VForm<Model>>(p => p.Add(x => x.Model, new Model())
            .Add(x => x.ValidateAsync, (_, _) => ++attempts == 1
                ? throw new InvalidOperationException("private detail")
                : Task.FromResult<IReadOnlyList<VFormError>>([]))
            .Add(x => x.OnError, errors.Add).Add(x => x.OnValidSubmit, _ => saved++)
            .AddChildContent("Demo"));
        cut.Find("form").Submit();
        Assert.Single(errors);
        Assert.DoesNotContain("private detail", cut.Find("[role=alert]").TextContent);
        Assert.Equal(0, saved);
        cut.Find("form").Submit();
        Assert.Empty(cut.FindAll("[role=alert]"));
        Assert.Equal(1, saved);
    }

    [Fact]
    public async Task NewModelCancelsSubmissionEvenWhenProviderIgnoresToken()
    {
        var response = new TaskCompletionSource<IReadOnlyList<VFormError>>(TaskCreationOptions.RunContinuationsAsynchronously);
        CancellationToken token = default;
        var saved = 0;
        var cut = Render<VForm<Model>>(p => p.Add(x => x.Model, new Model())
            .Add(x => x.ValidateAsync, (_, t) => { token = t; return response.Task; })
            .Add(x => x.OnValidSubmit, _ => saved++).AddChildContent("Demo"));
        var pending = cut.Find("form").SubmitAsync();
        cut.WaitForAssertion(() => Assert.True(token.CanBeCanceled));
        cut.Render(p => p.Add(x => x.Model, new Model()));
        Assert.True(token.IsCancellationRequested);
        response.SetResult([]);
        await pending;
        Assert.Equal(0, saved);
        Assert.False(cut.Find("fieldset").HasAttribute("disabled"));
    }

    [Fact]
    public async Task FieldChangeDuringSubmitPreventsAnOutdatedSave()
    {
        var response = new TaskCompletionSource<IReadOnlyList<VFormError>>(TaskCreationOptions.RunContinuationsAsynchronously);
        var saved = false;
        var cut = Render<VForm<Model>>(p => p.Add(x => x.Model, new Model())
            .Add(x => x.ValidateAsync, (_, _) => response.Task)
            .Add(x => x.OnValidSubmit, _ => saved = true).AddChildContent("Demo"));
        var pending = cut.Find("form").SubmitAsync();
        cut.WaitForAssertion(() => Assert.True(cut.Find("fieldset").HasAttribute("disabled")));
        var context = cut.FindComponent<EditForm>().Instance.EditContext!;
        await cut.InvokeAsync(() => context.NotifyFieldChanged(context.Field(nameof(Model.Name))));
        response.SetResult([]);
        await pending;
        Assert.False(saved);
        Assert.False(cut.Find("fieldset").HasAttribute("disabled"));
    }

    [Fact]
    public async Task ChangeValidationSupersedesPreviousRequest()
    {
        var model = new Model();
        var first = new TaskCompletionSource<IReadOnlyList<VFormError>>();
        CancellationToken token = default;
        var cut = Render<VForm<Model>>(p => p.Add(x => x.Model, model)
            .Add(x => x.ValidateOnChange, true).Add(x => x.Debounce, 0)
            .Add(x => x.ValidateAsync, (m, t) =>
            {
                if (m.Name == "draft") { token = t; return first.Task; }
                return Task.FromResult<IReadOnlyList<VFormError>>([new("Latest")]);
            }).AddChildContent("Demo"));
        var context = cut.FindComponent<EditForm>().Instance.EditContext!;
        await cut.InvokeAsync(() => context.NotifyFieldChanged(context.Field(nameof(Model.Name))));
        model.Name = "new";
        await cut.InvokeAsync(() => context.NotifyFieldChanged(context.Field(nameof(Model.Name))));
        Assert.True(token.IsCancellationRequested);
        await cut.InvokeAsync(() => first.SetResult([new("Obsolete")]));
        Assert.Equal("Latest", Assert.Single(context.GetValidationMessages()));
        Assert.Equal("Latest", cut.Find("[role=alert]").TextContent);
    }

    private static readonly VGridColumn<int>[] Columns = [new("id", "ID", i => i)];

    [Fact]
    public void VirtualGridRequiresLocalData()
    {
        Assert.Throws<InvalidOperationException>(() => Render<VDataGrid<int>>(p => p
            .Add(x => x.Columns, Columns).Add(x => x.VirtualHeight, 240)
            .Add(x => x.ItemsProvider, (_, _) => Task.FromResult(new VGridResult<int>([], 0)))));
    }

    [Fact]
    public void EditorRequiresCopyAndSave()
    {
        Assert.Throws<InvalidOperationException>(() => Render<VDataGrid<int>>(p => p
            .Add(x => x.Columns, Columns).Add(x => x.Items, new[] { 1 }).Add(x => x.CreateDraft, i => i)));
    }

    [Theory]
    [InlineData(95)]
    [InlineData(641)]
    public void InvalidWidthsAreRejected(int width)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Render<VDataGrid<int>>(p => p
            .Add(x => x.Columns, new[] { Columns[0] with { Width = width } }).Add(x => x.Items, Array.Empty<int>())));
    }

    [Fact]
    public void VirtualTableRequiresRoomForOneRow()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() => Render<VTable<int>>(p => p
            .Add(x => x.ColumnCount, 1).Add(x => x.VirtualHeight, 32).Add(x => x.RowHeight, 44)));
    }
}
