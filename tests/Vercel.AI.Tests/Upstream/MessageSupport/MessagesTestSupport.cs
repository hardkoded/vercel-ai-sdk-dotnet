// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;

namespace Vercel.AI.Tests.Upstream.MessageSupport;

/// <summary>Port of upstream's <c>UserModelMessage &amp; { kind }</c> (Eve's stored history message): a user message with a custom field.</summary>
internal sealed class EveUserMessage(string text, string kind) : UserModelMessage(text)
{
    internal string Kind { get; } = kind;
}

/// <summary>Builders for the message literals of the tests of <c>packages/ai/src/messages</c>.</summary>
internal static class MessagesTestSupport
{
    internal const string Prefix = "packages/ai/src/messages/";

    internal static AssistantToolCallPart Call(
        string id,
        string name,
        string input = "{}",
        bool providerExecuted = false
    ) => new(new GeneratedToolCall(id, name, input) { ProviderExecuted = providerExecuted });

    internal static AssistantModelMessage Assistant(params AssistantContentPart[] parts) =>
        new(parts);

    internal static AssistantModelMessage AssistantText(string text) =>
        new(new AssistantContentPart[] { new AssistantTextPart(text) });

    internal static AssistantToolResultPart AssistantResult(string id, string name, string text) =>
        new(id, name, new ToolModelMessage(id, name, text, false, "text"));

    internal static ToolModelMessage Result(string id, string name, string text) =>
        new(id, name, text, false, "text");

    internal static ToolApprovalResponseModelMessage Approval(string id, bool approved) =>
        new(id, approved);

    internal static ModelMessage[] ToolExchange(string id, string outputText) =>
        [
            Assistant(Call(id, "readFile", "{\"path\":\"" + id + ".ts\"}")),
            Result(id, "readFile", outputText),
        ];
}
