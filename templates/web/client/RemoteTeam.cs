using System.Net.Http.Json;

namespace Vela.Admin.Data;

public sealed record TeamResponse(TeamSnapshot State, string RequestToken, string? Error = null);
public sealed record EditMember(int? Id, MemberDraft Draft);

internal sealed class RemoteTeam(HttpClient http, bool canEdit) : BrowserTeam(canEdit)
{
    private string token = "";

    public static async Task<Team> OpenAsync(HttpClient http, bool canEdit)
    {
        var team = new RemoteTeam(http, canEdit);
        team.Apply((await http.GetFromJsonAsync<TeamResponse>("api/team"))!);
        return team;
    }

    private void Apply(TeamResponse response)
    {
        token = response.RequestToken;
        Load(response.State);
    }

    private async Task<string?> PostAsync<T>(string path, T value)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, "api/team/" + path)
        {
            Content = JsonContent.Create(value)
        };
        request.Headers.Add("RequestVerificationToken", token);
        using var response = await http.SendAsync(request);
        response.EnsureSuccessStatusCode();
        var result = (await response.Content.ReadFromJsonAsync<TeamResponse>())!;
        Apply(result);
        await ChangedAsync();
        return result.Error;
    }

    public override Task<string?> SaveAsync(int? id, MemberDraft draft) =>
        PostAsync("save", new EditMember(id, draft));
    public override Task RemoveAsync(int id) => PostAsync("remove", id);
    public override Task ConfigureAsync(Preferences draft) => PostAsync("settings", draft);
}
