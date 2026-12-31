using System.Security.Claims;
using System.Text.Json;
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
        var anonymous = new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        DemoData? data;
        try
        {
            var saved = await js.InvokeAsync<string?>("sessionStorage.getItem", Key);
            if (saved is null) return anonymous;
            data = JsonSerializer.Deserialize<DemoData>(saved);
        }
        catch (JSException) { return anonymous; }
        catch (JsonException) { return anonymous; }

        if (data?.Team is not { Members: not null, Options: not null } ||
            data.Team.Members.Any(member => member is null)) return anonymous;
        Workspace = new LocalTeam(this, data);
        var name = data.Admin ? "Sadie Wells" : "Theo Frost";
        return new(new ClaimsPrincipal(new ClaimsIdentity([
            new Claim(ClaimTypes.Name, name),
            new Claim(ClaimTypes.Role, data.Admin ? Team.Admin : Team.Viewer)
        ], "Demo")));
    }

    public bool ChangesInMemory { get; private set; }
    public Task<bool> SignInAsync(bool admin) => StoreAsync(new(admin, TeamSnapshot.From(new Team(admin))));

    public async ValueTask<bool> SignOutAsync()
    {
        try
        {
            await js.InvokeVoidAsync("sessionStorage.removeItem", Key);
            return true;
        }
        catch (JSException) { return false; }
    }

    private async Task<bool> StoreAsync(DemoData data)
    {
        try
        {
            await js.InvokeVoidAsync("sessionStorage.setItem", Key, JsonSerializer.Serialize(data));
            return true;
        }
        catch (JSException) { return false; }
    }

    private sealed record DemoData(bool Admin, TeamSnapshot Team);

    private sealed class LocalTeam : BrowserTeam
    {
        private readonly DemoSession session;
        public LocalTeam(DemoSession session, DemoData data) : base(data.Admin)
        {
            this.session = session;
            Load(data.Team);
        }
        protected override async Task ChangedAsync()
        {
            session.ChangesInMemory = !await session.StoreAsync(new(CanEdit, TeamSnapshot.From(this)));
            await base.ChangedAsync();
        }
    }
}
