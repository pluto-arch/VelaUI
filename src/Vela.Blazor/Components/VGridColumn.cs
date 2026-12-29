namespace Vela.Blazor;

/// <summary>Use comparable values of one type for a sortable column.</summary>
public sealed record VGridColumn<TItem>(string Key, string Title, Func<TItem, object?> Value,
    bool Sortable = true, bool Searchable = true)
{
    /// <summary>Initial column width in CSS pixels, from 96 to 640.</summary>
    public int? Width { get; init; }
}

public sealed record VGridCell<TItem>(TItem Item, VGridColumn<TItem> Column, object? Value);

/// <summary>One-based page. Apply search and ordering before paging.</summary>
public sealed record VGridQuery(int Page, int PageSize, string Search, string? SortKey, bool Descending)
{
    public IReadOnlyList<VGridSort> Sorts { get; init; } = [];
}

public sealed record VGridSort(string Key, bool Descending);

/// <summary>Zero-based window. Apply all sorts before slicing the matching rows.</summary>
public sealed record VGridWindow(int StartIndex, int Count, string Search, IReadOnlyList<VGridSort> Sorts);

public sealed record VGridResult<TItem>(IReadOnlyList<TItem> Items, int TotalCount);
