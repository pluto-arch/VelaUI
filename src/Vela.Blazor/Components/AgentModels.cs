namespace Vela.Blazor;

public sealed record VConversationItem(string Id, string Title, string? Group = null);
public sealed record VModelOption(string Id, string Name, string? Capabilities = null, bool Disabled = false);
public sealed record VAgentStep(string Id, string Title, VRunState State, string? Detail = null, bool RequiresApproval = false);
public sealed record VAgentDecision(string StepId, bool Approved);

/// <summary>Content is bounded by MaxBytes and remains open only for the upload callback.</summary>
public sealed record VUploadRequest(string Id, string Name, long Size, string ContentType, Stream Content,
    IProgress<int> Progress, CancellationToken CancellationToken);
