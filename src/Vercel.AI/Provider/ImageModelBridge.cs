// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;

namespace Vercel.AI.Provider;

/// <summary>
/// Runs an <see cref="ImageModelCall"/> on a model that implements the <see cref="ImageCallOptions"/> path, so every
/// <see cref="IImageModel"/> can serve <see cref="GenerateImage"/>.
/// </summary>
internal static class ImageModelBridge
{
    internal static async Task<ImageModelResult> GenerateAsync(
        IImageModel model,
        ImageModelCall call,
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
        return ToModelResult(result);
    }

    internal static ImageCallOptions ToCallOptions(ImageModelCall call)
    {
        return new ImageCallOptions(call.Prompt ?? string.Empty)
        {
            Count = call.N,
            Size = call.Size,
            AspectRatio = call.AspectRatio,
            Seed = call.Seed,
            Files = call.Files,
            Mask = call.Mask,
            ProviderOptions = ToProviderOptions(call.ProviderOptions),
            Headers = call.Headers.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
        };
    }

    internal static ImageModelResult ToModelResult(ImageGenerationResult result)
    {
        var images = result.Images.Select(image => (object?)image.Data).ToList();
        var warnings = result
            .CallWarnings.Select(warning =>
                warning.Feature == null
                    ? new OperationWarning(warning.Type, warning.Message, setting: warning.Setting)
                    : new OperationWarning(
                        warning.Type,
                        null,
                        warning.Feature,
                        warning.Message == warning.Feature ? null : warning.Message,
                        warning.Setting
                    )
            )
            .ToList();
        var usage =
            result.Usage == null
                ? null
                : new OperationUsage(
                    result.Usage.InputTokens,
                    result.Usage.OutputTokens,
                    result.Usage.TotalTokens
                );
        var response =
            result.Response == null
                ? null
                : new ProviderResponse(
                    result.Response.Headers,
                    timestamp: result.Response.Timestamp.UtcDateTime,
                    modelId: result.Response.ModelId
                );
        return new ImageModelResult(
            images,
            warnings,
            usage,
            result.ProviderMetadata,
            response,
            result.IsRetryable
        );
    }

    internal static IReadOnlyDictionary<string, JsonElement>? ToProviderOptions(
        JsonElement? providerOptions
    )
    {
        if (providerOptions is not { ValueKind: JsonValueKind.Object } root)
        {
            return null;
        }

        var result = new Dictionary<string, JsonElement>(StringComparer.Ordinal);
        foreach (var property in root.EnumerateObject())
        {
            result[property.Name] = property.Value.Clone();
        }

        return result;
    }
}
