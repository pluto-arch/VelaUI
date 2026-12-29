namespace Vela.Blazor;

public enum VMessageRole { Default, User, Assistant, System }
public enum VRunState { Pending, Running, Completed, Failed, Cancelled }

public sealed record VSource(string Title, string Url, string? Description = null);

internal static class AiContent
{
    internal static Uri? WebLink(string? value) =>
        Uri.TryCreate(value, UriKind.Absolute, out var uri) &&
        uri.Scheme is "https" or "http" && uri.UserInfo.Length == 0 && uri.Host.Length > 0
            ? uri : null;

    internal static string Label(this VRunState state, VelaLocale locale) => state switch
    {
        VRunState.Pending => locale.Pending,
        VRunState.Running => locale.Running,
        VRunState.Completed => locale.Completed,
        VRunState.Failed => locale.Failed,
        VRunState.Cancelled => locale.Cancelled,
        _ => throw new ArgumentOutOfRangeException(nameof(state))
    };
}
