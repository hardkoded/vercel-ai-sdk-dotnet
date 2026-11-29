// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ConvertToOpenAIChatMessages;

/// <summary>Builders shared by the <c>convert-to-openai-chat-messages.test.ts</c> ports.</summary>
internal static class ConvertToOpenAIChatMessagesSupport
{
    internal static IReadOnlyDictionary<string, JsonElement> OpenAIProviderOptions(string json)
    {
        return OpenAITestSupport.OpenAIOptionsJson(json);
    }

    internal static IReadOnlyDictionary<string, JsonElement> Breakpoint()
    {
        return OpenAIProviderOptions("{\"promptCacheBreakpoint\":{\"mode\":\"explicit\"}}");
    }

    internal static OpenAIChatMessageResult Convert(
        ModelMessage message,
        string systemMessageMode = "system"
    )
    {
        return OpenAIChatMessages.Convert(new[] { message }, systemMessageMode);
    }

    internal static UserModelMessage User(params UserContentPart[] parts)
    {
        return new UserModelMessage(parts);
    }

    internal static FileContentPart Data(string mediaType, string base64, string? fileName = null)
    {
        return new FileContentPart(
            mediaType,
            null,
            System.Convert.FromBase64String(base64),
            fileName
        );
    }
}
