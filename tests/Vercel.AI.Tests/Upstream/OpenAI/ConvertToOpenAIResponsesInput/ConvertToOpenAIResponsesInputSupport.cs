// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>
/// Port of the <c>convertToOpenAIResponsesInput</c> wrapper and <c>testToolNameMapping</c> of
/// <c>convert-to-openai-responses-input.test.ts</c>. The wrapper passes <c>toolSearchToolName: 'tool_search'</c>.
/// </summary>
internal static class ConvertToOpenAIResponsesInputSupport
{
    internal static readonly ToolNameMapping TestToolNameMapping = ToolNames.CreateToolNameMapping(
        Array.Empty<MappedTool>(),
        new Dictionary<string, string>()
    );

    internal static OpenAIResponsesLanguageModel.ResponsesInput ConvertInput(
        IReadOnlyList<ModelMessage> prompt,
        bool store,
        string systemMessageMode = "system",
        string providerOptionsName = "openai",
        bool explicitMessageItemType = false,
        bool isReasoningModel = false,
        bool hasConversation = false,
        ISet<string>? customProviderToolNames = null
    ) =>
        OpenAIResponsesLanguageModel.ConvertInput(
            prompt,
            systemMessageMode,
            explicitMessageItemType,
            null,
            providerOptionsName,
            hasConversation,
            store,
            customToolNames: customProviderToolNames,
            isReasoningModel: isReasoningModel,
            hasConversation: hasConversation,
            toolNameMapping: TestToolNameMapping,
            toolSearchToolName: "tool_search"
        );

    /// <summary>Provider options of one provider, from the JSON of its options object.</summary>
    internal static IReadOnlyDictionary<string, JsonElement> Options(
        string provider,
        string optionsJson
    ) => new Dictionary<string, JsonElement> { [provider] = OpenAITestSupport.Json(optionsJson) };

    internal static AssistantToolCallPart ToolCall(
        string toolCallId,
        string toolName,
        string inputJson,
        string? openaiOptionsJson = null,
        bool providerExecuted = false
    ) =>
        new(
            new GeneratedToolCall(toolCallId, toolName, inputJson)
            {
                ProviderExecuted = providerExecuted,
            },
            openaiOptionsJson == null ? null : Options("openai", openaiOptionsJson)
        );

    internal static AssistantModelMessage Assistant(params AssistantContentPart[] parts) =>
        new(parts);

    /// <summary>Asserts that the input equals the JSON array, ignoring property order.</summary>
    internal static void AssertInput(string expectedJson, JsonArray actual) =>
        Assert.True(
            JsonNode.DeepEquals(JsonNode.Parse(expectedJson), actual),
            actual.ToJsonString()
        );
}
