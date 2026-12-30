using Microsoft.JSInterop;
using Vela.Blazor;

namespace Vela.Docs;

// Home is recreated on section changes. Keep preferences for the current interactive session.
internal sealed class DocsAppearance(IJSRuntime js)
{
    private sealed record Preferences(string Mode, bool Dark, VTheme? Theme);
    private Task? initialization;
    public string Mode { get; private set; } = "system";
    public bool Dark { get; private set; }
    public VTheme Theme { get; private set; } = VTheme.Default;
    public bool Ready => initialization?.IsCompletedSuccessfully == true;

    public Task InitializeAsync() => initialization ??= LoadAsync();

    private async Task LoadAsync()
    {
        var preferences = await js.InvokeAsync<Preferences>("velaDemo.preferences");
        Mode = preferences.Mode;
        Dark = preferences.Dark;
        if (preferences.Theme is not null) await ApplyAsync(preferences.Theme);
    }

    public async Task SetModeAsync(string value)
    {
        Mode = value;
        Dark = await js.InvokeAsync<bool>("velaDemo.theme", value);
    }

    public async Task ReadModeAsync()
    {
        Mode = await js.InvokeAsync<string>("velaDemo.mode");
        Dark = Mode == "dark";
    }

    public async Task ApplyAsync(VTheme options, string? newMode = null)
    {
        Theme = options.Normalize();
        if (newMode is not null) Mode = newMode;
        Dark = await js.InvokeAsync<bool>("velaDemo.style", Theme, Theme.Css, newMode);
    }
}
