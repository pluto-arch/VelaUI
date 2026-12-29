namespace Vela.Blazor;

public sealed record VFileEntry(string Id, string Name, string? ParentId = null, bool IsFolder = false, string? Detail = null);
public sealed record VTimelineEvent(string Id, string Title, string Time, string? Description = null, VTone Tone = VTone.Neutral);
public sealed record VKanbanLane(string Id, string Title, int? Limit = null);
public sealed record VKanbanCard(string Id, string LaneId, string Title, string? Detail = null, bool Locked = false);
public sealed record VKanbanMove(string CardId, string From, string To);
