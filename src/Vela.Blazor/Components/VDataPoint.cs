namespace Vela.Blazor;

public sealed record VDataPoint(string Label, decimal Value);

public enum VChartKind { Bar, Line, Area, Donut, Combo }
