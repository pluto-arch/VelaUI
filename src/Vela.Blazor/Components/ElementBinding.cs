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
            var file = kind switch
            {
                "tabs" => "tabs",
                "navigation" or "menu" or "context" or "tooltip" or "combo" or "popover" or "picker" or "tree-select" => "floating",
                _ => "interactions"
            };
            await using var module = await js.InvokeAsync<IJSObjectReference>("import", $"./_content/Vela.Blazor/{file}.js");
            if (disposed) return;
            binding = await module.InvokeAsync<IJSObjectReference?>("attach", root, kind);
            if (disposed) await DisposeAsync();
        }
        catch (JSDisconnectedException) { }
    }

    public ValueTask FocusAsync() => InvokeAsync("focus");
    public ValueTask CloseAsync() => InvokeAsync("close");

    public async ValueTask<bool> IsRtlAsync()
    {
        if (disposed || binding is null) return false;
        try { return await binding.InvokeAsync<bool>("isRtl"); }
        catch (JSDisconnectedException) { return false; }
    }

    private async ValueTask InvokeAsync(string action)
    {
        if (disposed || binding is null) return;
        try { await binding.InvokeVoidAsync(action); }
        catch (JSDisconnectedException) { }
    }

    public async ValueTask DisposeAsync()
    {
        disposed = true;
        if (binding is null) return;
        var handle = binding;
        binding = null;
        try
        {
            await using (handle) await handle.InvokeVoidAsync("dispose");
        }
        catch (JSDisconnectedException) { }
    }
}
