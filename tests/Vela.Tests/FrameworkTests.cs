using Bunit;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web.Virtualization;
using Vela.Blazor;
using Xunit;

namespace Vela.Tests;

public sealed class FrameworkTests : BunitContext
{
    public sealed record Row(int Id, string Text);

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void RemoteWindowsRespectRenderKeys(bool table)
    {
        SetRendererInfo(new RendererInfo("Server", true));
        JSInterop.Mode = JSRuntimeMode.Loose;
        ItemsProviderDelegate<Row> provider = _ => ValueTask.FromResult(new ItemsProviderResult<Row>([], 0));
        var window = table
            ? Render<VTable<Row>>(p => p.Add(x => x.Caption, "Rows").Add(x => x.ColumnCount, 1)
                .Add(x => x.Header, "<th>Title</th>").Add(x => x.Items, Array.Empty<Row>())
                .Add(x => x.RowTemplate, row => row.Text).Add(x => x.RowKey, row => row.Id)
                .Add(x => x.VirtualHeight, 240).Add(x => x.WindowProvider, provider))
                .FindComponent<Virtualize<Row>>()
            : Render<VVirtualList<Row>>(p => p.Add(x => x.Label, "Rows")
                .Add(x => x.ChildContent, row => row.Text).Add(x => x.ItemKey, row => row.Id)
                .Add(x => x.ItemsProvider, provider)).FindComponent<Virtualize<Row>>();

        Assert.NotNull(window.Instance.ItemsProvider);
#if NET11_0_OR_GREATER
        var comparer = window.Instance.ItemComparer!;
        var first = new Row(1, "old");
        var updated = new Row(1, "new");
        Assert.True(comparer.Equals(first, updated));
        Assert.Equal(comparer.GetHashCode(first), comparer.GetHashCode(updated));
        Assert.False(comparer.Equals(first, new Row(2, "old")));
#endif
    }

#if NET11_0_OR_GREATER
    [Fact]
    public async Task AsyncEditContextValidationPrecedesSubmitAndPreventsDuplicateRequests()
    {
        var saves = 0;
        var requests = 0;
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cut = Render<VForm<Row>>(p => p.Add(x => x.Model, new Row(1, "Draft"))
            .Add(x => x.OnValidSubmit, _ => saves++).AddChildContent("Save"));
        var context = cut.FindComponent<EditForm>().Instance.EditContext!;
        var errors = new ValidationMessageStore(context);
        context.OnValidationRequested += (_, args) => args.AddAsyncValidator(async token =>
        {
            requests++;
            await release.Task.WaitAsync(token);
            errors.Add(context.Field("Text"), "Duplicate");
        });

        var submit = cut.Find("form").SubmitAsync();
        cut.WaitForAssertion(() => Assert.Equal(1, requests));
        await cut.Find("form").SubmitAsync();
        release.SetResult();
        await submit;
        Assert.Equal(1, requests);
        Assert.Equal(0, saves);
        Assert.Equal("Duplicate", Assert.Single(context.GetValidationMessages()));
    }
#endif
}
