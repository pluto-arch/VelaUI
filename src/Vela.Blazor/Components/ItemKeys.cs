using Microsoft.AspNetCore.Components.Web.Virtualization;

namespace Vela.Blazor;

internal static class ItemKeys
{
    // Virtualize added ItemComparer in .NET 11. Match freshly fetched rows by their render key.
    internal static IReadOnlyDictionary<string, object>? Virtualization<T>(
        ItemsProviderDelegate<T>? provider, Func<T, object>? key)
    {
        if (provider is null) return null;
        var options = new Dictionary<string, object> { [nameof(Virtualize<T>.ItemsProvider)] = provider };
#if NET11_0_OR_GREATER
        options[nameof(Virtualize<T>.ItemComparer)] = key is null
            ? EqualityComparer<T>.Default
            : EqualityComparer<T>.Create(
                (a, b) => a is null ? b is null : b is not null && Equals(key(a), key(b)),
                item => key(item)?.GetHashCode() ?? 0);
#endif
        return options;
    }

    internal static void Validate(IEnumerable<string> keys)
    {
        var seen = new HashSet<string>(StringComparer.Ordinal);
        foreach (var key in keys)
            if (string.IsNullOrWhiteSpace(key) || !seen.Add(key))
                throw new ArgumentException("Item IDs must be non-empty and unique.");
    }
}
