using System.Security.Claims;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.JSInterop;

namespace Vela.Admin.Data;

// Public demo only. Browser storage cannot enforce access to a real backend.
internal sealed class DemoSession(IJSRuntime js) : AuthenticationStateProvider
{
    private const string Key = "Vela.Admin.demo";
    private Task<AuthenticationState>? current;
    public Team Workspace { get; private set; } = default!;
    public override Task<AuthenticationState> GetAuthenticationStateAsync() => current ??= RestoreAsync();

    private async Task<AuthenticationState> RestoreAsync()
    {
        var saved = await js.InvokeAsync<string?>("sessionStorage.getItem", Key);
        if (saved is null) return new(new ClaimsPrincipal(new ClaimsIdentity()));
        var data = System.Text.Json.JsonSerializer.Deserialize<DemoData>(saved)!;
        Workspace = new LocalTeam(js, data);
        var name = data.Admin ? "林夏" : "苏远";
        return new(new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Role, data.Admin ? Team.Admin : Team.Viewer)
        ], "Demo")));
    }

    public Task SignInAsync(bool admin) => StoreAsync(js, new(admin, TeamSnapshot.From(new Team(admin))));
    public ValueTask SignOutAsync() => js.InvokeVoidAsync("sessionStorage.removeItem", Key);

    private static Task StoreAsync(IJSRuntime js, DemoData data) =>
        js.InvokeVoidAsync("sessionStorage.setItem", Key, System.Text.Json.JsonSerializer.Serialize(data)).AsTask();

    private sealed record DemoData(bool Admin, TeamSnapshot Team);

    private sealed class LocalTeam : BrowserTeam
    {
        private readonly IJSRuntime js;
        public LocalTeam(IJSRuntime js, DemoData data) : base(data.Admin)
        {
            this.js = js;
            Load(data.Team);
        }
        protected override async Task ChangedAsync()
        {
            await StoreAsync(js, new(CanEdit, TeamSnapshot.From(this)));
            await base.ChangedAsync();
        }
    }
}
