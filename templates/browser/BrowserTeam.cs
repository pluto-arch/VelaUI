namespace Vela.Admin.Data;

public sealed record TeamSnapshot(Member[] Members, Preferences Options)
{
    public static TeamSnapshot From(Team team) => new(team.Members, team.Options);
}

internal abstract class BrowserTeam(bool canEdit) : Team(canEdit)
{
    protected void Load(TeamSnapshot snapshot)
    {
        members.Clear();
        members.AddRange(snapshot.Members);
        nextId = Math.Max(nextId, members.Select(m => m.Id).DefaultIfEmpty().Max() + 1);
        Options = snapshot.Options;
    }
}
