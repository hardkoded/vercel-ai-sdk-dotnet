// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;

namespace Vercel.AI.Tests.ConvertToOpenAIResponsesInput;

/// <summary>Shared helpers for the user message and reasoning message ports.</summary>
internal static class ConvertUserAndReasoningSupport
{
    public static OpenAIResponsesLanguageModel.ResponsesInput ConvertPrompt(
        IReadOnlyList<ModelMessage> prompt,
        string providerOptionsName = "openai",
        bool store = true,
        IReadOnlyList<string>? fileIdPrefixes = null,
        bool passThroughUnsupportedFiles = false,
        bool supportsAudioUnderstanding = false
    ) =>
        OpenAIResponsesLanguageModel.ConvertInput(
            prompt,
            "system",
            false,
            null,
            providerOptionsName,
            false,
            store,
            fileIdPrefixes: fileIdPrefixes,
            passThroughUnsupportedFiles: passThroughUnsupportedFiles,
            supportsAudioUnderstanding: supportsAudioUnderstanding
        );

    public static UserModelMessage User(params UserContentPart[] parts) => new(parts);

    public static IReadOnlyDictionary<string, JsonElement> Options(string json)
    {
        using var document = JsonDocument.Parse(json);
        var options = new Dictionary<string, JsonElement>();
        foreach (var property in document.RootElement.EnumerateObject())
        {
            options[property.Name] = property.Value.Clone();
        }

        return options;
    }

    public static void AssertInput(
        string expectedJson,
        OpenAIResponsesLanguageModel.ResponsesInput result
    )
    {
        var expected = JsonNode.Parse(expectedJson);
        Assert.True(JsonNode.DeepEquals(expected, result.Input), result.Input.ToJsonString());
    }

    public static void AssertWarnings(
        OpenAIResponsesLanguageModel.ResponsesInput result,
        params string[] messages
    )
    {
        Assert.Equal(messages.Length, result.Warnings.Count);
        for (var index = 0; index < messages.Length; index++)
        {
            Assert.Equal("other", result.Warnings[index].Type);
            Assert.Equal(messages[index], result.Warnings[index].Message);
        }
    }
}
