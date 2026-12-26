// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Provider;

/// <summary>
/// Runs a <see cref="SpeechModelCall"/> on a model that implements the <see cref="SpeechCallOptions"/> path, so every
/// <see cref="ISpeechModel"/> can serve <see cref="GenerateSpeech"/>.
/// </summary>
internal static class SpeechModelBridge
{
    internal static async Task<SpeechModelResult> GenerateAsync(
        ISpeechModel model,
        SpeechModelCall call,
        CancellationToken cancellationToken
    )
    {
        if (call is null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        var result = await model
            .DoGenerateAsync(ToCallOptions(call), cancellationToken)
            .ConfigureAwait(false);
        return ToModelResult(result, model.ModelId);
    }

    internal static SpeechCallOptions ToCallOptions(SpeechModelCall call)
    {
        return new SpeechCallOptions(call.Text)
        {
            Voice = call.Voice,
            OutputFormat = call.OutputFormat,
            Instructions = call.Instructions,
            Speed = call.Speed,
            Language = call.Language,
            ProviderOptions = ImageModelBridge.ToProviderOptions(call.ProviderOptionsElement),
            Headers = call.Headers.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
        };
    }

    /// <summary>Maps the call to the OpenAI-shaped speech call that the Azure models take, keeping every setting.</summary>
    internal static OpenAISpeechCall ToOpenAICall(SpeechModelCall call)
    {
        return new OpenAISpeechCall(call.Text)
        {
            Voice = call.Voice,
            Speed = call.Speed,
            Instructions = call.Instructions,
            OutputFormat = call.OutputFormat,
            Language = call.Language,
            ProviderOptions = call.ProviderOptions,
            Headers = call.Headers.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
        };
    }

    /// <summary>Maps the provider-level options to the OpenAI-shaped speech call, keeping every setting.</summary>
    internal static OpenAISpeechCall ToOpenAICall(SpeechCallOptions options)
    {
        JsonElement? providerOptions = null;
        if (options.ProviderOptions is { } dictionary)
        {
            providerOptions = JsonStrings.SerializeToElement(dictionary);
        }

        return new OpenAISpeechCall(options.Text)
        {
            Voice = options.Voice,
            Speed = options.Speed,
            Instructions = options.Instructions,
            OutputFormat = options.OutputFormat,
            Language = options.Language,
            ProviderOptions = OperationJson.ToDictionary(providerOptions),
            Headers = options.Headers,
        };
    }

    internal static SpeechModelResult FromOpenAIResult(OpenAISpeechResult result)
    {
        return new SpeechModelResult(
            result.Audio,
            result
                .Warnings.Select(warning => new OperationWarning(
                    warning.Type,
                    warning.Message,
                    warning.Feature,
                    warning.Details
                ))
                .ToList(),
            response: new ProviderResponse(
                result.Headers,
                timestamp: result.Timestamp.UtcDateTime,
                modelId: result.ModelId
            ),
            request: result.RequestBody is null ? null : new ProviderRequest(result.RequestBody)
        );
    }

    internal static OperationWarning ToWarning(ModelWarning warning)
    {
        switch (warning)
        {
            case UnsupportedWarning unsupported:
                return OperationWarning.Unsupported(unsupported.Feature, unsupported.Details);
            case CompatibilityWarning compatibility:
                return new OperationWarning(
                    "compatibility",
                    feature: compatibility.Feature,
                    details: compatibility.Details
                );
            case OtherWarning other:
                return OperationWarning.Other(other.Message);
            default:
                return new OperationWarning(warning.Type);
        }
    }

    internal static SpeechModelResult ToModelResult(SpeechResult result, string modelId)
    {
        JsonElement? usage = null;
        if (result.Usage is { } audioUsage)
        {
            var node = new JsonObject();
            if (audioUsage.Characters is { } characters)
            {
                node["characters"] = characters;
            }

            if (audioUsage.Seconds is { } seconds)
            {
                node["seconds"] = seconds;
            }

            if (audioUsage.InputTokens is { } inputTokens)
            {
                node["inputTokens"] = inputTokens;
            }

            if (audioUsage.OutputTokens is { } outputTokens)
            {
                node["outputTokens"] = outputTokens;
            }

            if (audioUsage.TotalTokens is { } totalTokens)
            {
                node["totalTokens"] = totalTokens;
            }

            usage = JsonStrings.SerializeToElement(node);
        }

        // The media type the model reports reaches GenerateSpeech through the response content type.
        var headers = string.IsNullOrEmpty(result.MediaType)
            ? null
            : new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["content-type"] = result.MediaType,
            };
        return new SpeechModelResult(
            result.Audio,
            response: new ProviderResponse(headers, modelId: modelId),
            usage: usage
        );
    }
}
