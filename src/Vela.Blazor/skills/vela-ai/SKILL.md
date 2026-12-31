---
name: vela-ai
description: Compose Vela.Blazor AI chat, streaming replies, tool-call status, retry and cancellation in Razor. 用于 Vela 对话、流式输出和工具调用界面。
---

# Conversation UI

- [Chat](references/ChatAssistant.razor.txt) composes VChat, VMessage and prompt actions. Use stable turn IDs and keep the host's conversation state. Replace simulated output with the existing provider. Prevent concurrent submissions for the same turn.
- [Streaming](references/StreamRemote.razor.txt) consumes asynchronous chunks. Forward cancellation to the producer and cancel on reset or disposal. Discard late updates from earlier turns. Show partial content and expose retry on failure.
- [Tool state](references/ToolRetry.razor.txt) uses VToolCall with VRunState and OnRetry. A retry of a side effect needs application-level deduplication and authorization.

Use public progress summaries. Keep credentials, tool authorization and raw tool data on the server. Treat generated Markdown and links as untrusted. For interactive WebAssembly, use the application's authenticated endpoint. Exercise cancellation, retry and navigation away mid-stream.
