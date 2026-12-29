using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;
using Vela.Docs.Blocks;

namespace Vela.Docs;

public sealed class WorkspaceChat(IChatClient client)
{
    public IAsyncEnumerable<string> Reply(AgentWorkspace.Request request, CancellationToken cancellation) =>
        Reply(request.ModelId, request.Prompt, request.History.Select(t => (t.Question, t.Answer)), cancellation);

    public IAsyncEnumerable<string> Reply(EnglishBlocks.AgentWorkspace.Request request, CancellationToken cancellation) =>
        Reply(request.ModelId, request.Prompt, request.History.Select(t => (t.Question, t.Answer)), cancellation);

    private async IAsyncEnumerable<string> Reply(string modelId, string prompt,
        IEnumerable<(string Question, string Answer)> history, [EnumeratorCancellation] CancellationToken cancellation)
    {
        var messages = new List<ChatMessage>();
        foreach (var turn in history)
        {
            messages.Add(new(ChatRole.User, turn.Question));
            messages.Add(new(ChatRole.Assistant, turn.Answer));
        }
        messages.Add(new(ChatRole.User, prompt));
        var options = new ChatOptions { ModelId = modelId };
        await foreach (var update in client.GetStreamingResponseAsync(messages, options, cancellation))
            if (!string.IsNullOrEmpty(update.Text)) yield return update.Text;
    }
}

// Only the documentation host registers this offline client.
internal sealed class DemoChatClient : IChatClient
{
    public async IAsyncEnumerable<ChatResponseUpdate> GetStreamingResponseAsync(IEnumerable<ChatMessage> messages,
        ChatOptions? options = null, [EnumeratorCancellation] CancellationToken cancellationToken = default)
    {
        var model = options?.ModelId ?? "swift";
        var prompt = messages.Last().Text;
        var chunks = DocsLanguage.IsEnglish
            ? EnglishBlocks.AgentWorkspace.Simulate(model, prompt, cancellationToken)
            : AgentWorkspace.Simulate(model, prompt, cancellationToken);
        await foreach (var text in chunks)
            yield return new(ChatRole.Assistant, text);
    }

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken cancellationToken = default) =>
        GetStreamingResponseAsync(messages, options, cancellationToken).ToChatResponseAsync(cancellationToken);

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;
    public void Dispose() { }
}
