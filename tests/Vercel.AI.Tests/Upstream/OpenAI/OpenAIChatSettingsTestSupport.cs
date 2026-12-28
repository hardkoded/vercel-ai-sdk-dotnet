// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests;

/// <summary>Helpers shared by the tests ported from the split <c>OpenAIChatSettings</c> classes.</summary>
internal static class OpenAIChatSettingsTestSupport
{
    internal const string Generate =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doGenerate::";
    internal const string Format =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doGenerate > response format::";
    internal const string Reasoning =
        "packages/openai/src/chat/openai-chat-language-model.test.ts::doGenerate > reasoning models::";
    internal const string ToolSchema =
        "{\"type\":\"object\",\"properties\":{\"value\":{\"type\":\"string\"}},\"required\":[\"value\"],\"additionalProperties\":false,\"$schema\":\"http://json-schema.org/draft-07/schema#\"}";

    internal static LanguageModelCallOptions Call(string openai)
    {
        return new LanguageModelCallOptions
        {
            Prompt = OpenAITestSupport.Hello().Prompt,
            ProviderOptions = OpenAITestSupport.OpenAIOptionsJson(openai),
        };
    }

    internal static async Task<LanguageModelGenerateResult> GenerateWithTool(
        string modelId,
        LanguageModelCallOptions? options
    )
    {
        const string json =
            "{\"choices\":[{\"index\":0,\"message\":{\"role\":\"assistant\",\"content\":\"\",\"tool_calls\":[{\"id\":\"call_O17Uplv4lJvD6DVdIvFFeRMw\",\"type\":\"function\",\"function\":{\"name\":\"test-tool\",\"arguments\":\"{\\\"value\\\":\\\"Spark\\\"}\"}}]},\"finish_reason\":\"stop\"}]}";
        return await SendResult(modelId, options ?? OpenAITestSupport.Hello(), json)
            .ConfigureAwait(false);
    }

    internal static async Task<LanguageModelGenerateResult> SendResult(
        string modelId,
        LanguageModelCallOptions options,
        string json
    )
    {
        var capture = new OpenAICapture { ResponseJson = json };
        return await OpenAITestSupport
            .Provider(capture)
            .ChatModel(modelId)
            .DoGenerateAsync(options, CancellationToken.None)
            .ConfigureAwait(false);
    }
}
