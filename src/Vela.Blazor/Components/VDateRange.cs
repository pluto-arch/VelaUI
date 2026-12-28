namespace Vela.Blazor;

/// <summary>Inclusive, ordered calendar dates. Either endpoint may be picked first.</summary>
public sealed record VDateRange
{
    public VDateRange(DateOnly start, DateOnly end)
    {
        (Start, End) = start <= end ? (start, end) : (end, start);
    }

    public DateOnly Start { get; }
    public DateOnly End { get; }
    public int Days => End.DayNumber - Start.DayNumber + 1;
    public bool Contains(DateOnly date) => Start <= date && date <= End;

    public override string ToString() => FormattableString.Invariant($"{Start:yyyy-MM-dd} – {End:yyyy-MM-dd}");
}
