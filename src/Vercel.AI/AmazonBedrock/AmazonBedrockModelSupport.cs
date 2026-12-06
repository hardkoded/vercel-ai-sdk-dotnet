// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;

namespace Vercel.AI.AmazonBedrock;

/// <summary>Which Bedrock model ids take the Anthropic request fields.</summary>
internal static class AmazonBedrockModelSupport
{
    public static bool IsAnthropicModel(
        string modelId,
        AmazonBedrockChatModelFamily? modelFamily,
        int? reasoningBudgetTokens
    )
    {
        var claude = AmazonBedrockModelCatalog
            .GetAmazonBedrockLanguageModelEntry(modelId)
            .RequestConfig.Claude;
        return modelFamily == AmazonBedrockChatModelFamily.Anthropic
            || claude == AmazonBedrockClaude.Yes
            || (claude == AmazonBedrockClaude.Unknown && reasoningBudgetTokens != null);
    }

    public static bool SupportsStrictTools(string modelId) =>
        AmazonBedrockModelCatalog.GetAmazonBedrockLanguageModelEntry(modelId).StrictTools;

    public static bool SupportsNativeStructuredOutput(string modelId) =>
        AmazonBedrockModelCatalog
            .GetAmazonBedrockLanguageModelEntry(modelId)
            .NativeStructuredOutput;
}

/// <summary>Keeps the first complete JSON object in streamed text and drops everything around it.</summary>
internal sealed class JsonObjectTextExtractor
{
    private bool _started;
    private bool _completed;
    private int _depth;
    private bool _inString;
    private bool _escaped;

    public string Process(string text)
    {
        var result = new StringBuilder();
        foreach (var character in text)
        {
            if (_completed)
            {
                break;
            }

            if (!_started)
            {
                if (character != '{')
                {
                    continue;
                }

                _started = true;
                _depth = 1;
                result.Append(character);
                continue;
            }

            result.Append(character);
            if (_escaped)
            {
                _escaped = false;
                continue;
            }

            if (character == '\\' && _inString)
            {
                _escaped = true;
                continue;
            }

            if (character == '"')
            {
                _inString = !_inString;
                continue;
            }

            if (_inString)
            {
                continue;
            }

            if (character == '{')
            {
                _depth++;
            }
            else if (character == '}')
            {
                _depth--;
                if (_depth == 0)
                {
                    _completed = true;
                }
            }
        }

        return result.ToString();
    }
}
