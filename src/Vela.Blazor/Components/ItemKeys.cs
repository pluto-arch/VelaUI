namespace Vela.Blazor;

internal static class ItemKeys
{
    internal static void Validate(IEnumerable<string> keys)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var key in keys)
            if (string.IsNullOrWhiteSpace(key) || !seen.Add(key))
                throw new ArgumentException("Item IDs must be non-empty and unique.");
    }
}
