using System.Runtime.CompilerServices;
using Microsoft.Extensions.AI;
using Vela.Docs.Blocks;

namespace Vela.Docs;

public sealed class WorkspaceChat(IChatClient client)
{
    public async IAsyncEnumerable<string> Reply(AgentWorkspace.Request request,
        [EnumeratorCancellation] CancellationToken cancellation)
    {
        var messages = new List<ChatMessage>();
        foreach (var turn in request.History)
        {
            messages.Add(new(ChatRole.User, turn.Question));
            messages.Add(new(ChatRole.Assistant, turn.Answer));
        }
        messages.Add(new(ChatRole.User, request.Prompt));
        var options = new ChatOptions { ModelId = request.ModelId };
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
        await foreach (var text in AgentWorkspace.Simulate(model, messages.Last().Text, cancellationToken))
            yield return new(ChatRole.Assistant, text);
    }

    public Task<ChatResponse> GetResponseAsync(IEnumerable<ChatMessage> messages, ChatOptions? options = null,
        CancellationToken cancellationToken = default) =>
        GetStreamingResponseAsync(messages, options, cancellationToken).ToChatResponseAsync(cancellationToken);

    public object? GetService(Type serviceType, object? serviceKey = null) =>
        serviceKey is null && serviceType.IsInstanceOfType(this) ? this : null;
    public void Dispose() { }
}
