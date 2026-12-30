namespace Vela.Docs;

// The docs image can be released independently of the component package.
internal sealed record DocsBuild(string DocsVersion, string LibraryVersion, string? Commit, DateTimeOffset? BuiltAt)
{
    public static DocsBuild Read(IConfiguration configuration) =>
        configuration["Vela:DocsVersion"] is { Length: > 0 } version
            ? new(version, Library.Version, configuration["Vela:DocsCommit"],
                configuration.GetValue<DateTimeOffset?>("Vela:DocsBuiltAt"))
            : new("local", Library.Version, null, null);
}
