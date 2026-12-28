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

    internal static string Label(this VRunState state) => state switch
    {
        VRunState.Pending => "等待中",
        VRunState.Running => "进行中",
        VRunState.Completed => "已完成",
        VRunState.Failed => "失败",
        VRunState.Cancelled => "已取消",
        _ => throw new ArgumentOutOfRangeException(nameof(state))
    };
}
