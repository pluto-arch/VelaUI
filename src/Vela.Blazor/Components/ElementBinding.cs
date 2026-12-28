using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.JSInterop;

namespace Vela.Blazor;

public enum VPlacement { Bottom, Top }

/// <summary>One entry in a dropdown action menu.</summary>
public sealed record VMenuItem(string Value, string Label, bool Disabled = false, bool Danger = false);

/// <summary>A selectable key and its visible label.</summary>
public sealed record VOption(string Value, string Label, bool Disabled = false);

internal sealed class ElementBinding : IAsyncDisposable
{
    private IJSObjectReference? binding;
    private bool disposed;

    public async Task AttachAsync(IServiceProvider services, ElementReference root, string kind)
    {
        try
        {
            var js = services.GetRequiredService<IJSRuntime>();
            var file = kind is "menu" or "context" or "tooltip" or "combo" or "popover" ? "floating" : "interactions";
            await using var module = await js.InvokeAsync<IJSObjectReference>("import", $"./_content/Vela.Blazor/{file}.js");
            if (disposed) return;
            binding = await module.InvokeAsync<IJSObjectReference?>("attach", root, kind);
            if (disposed) await DisposeAsync();
        }
        catch (JSDisconnectedException) { }
    }

    public async ValueTask FocusAsync()
    {
        if (binding is not null) await binding.InvokeVoidAsync("focus");
    }

    public async ValueTask CloseAsync()
    {
        if (binding is not null) await binding.InvokeVoidAsync("close");
    }

    public async ValueTask DisposeAsync()
    {
        disposed = true;
        if (binding is null) return;
        var handle = binding;
        binding = null;
        try
        {
            await handle.InvokeVoidAsync("dispose");
            await handle.DisposeAsync();
        }
        catch (JSDisconnectedException) { }
    }
}
