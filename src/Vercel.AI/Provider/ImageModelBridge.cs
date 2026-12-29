// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
using Vercel.AI.ProviderUtils;
using ProviderImage = Vercel.AI.Provider.GeneratedImage;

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

    internal static async Task<ImageGenerationResult> GenerateAsync(
        IImageModel model,
        ImageCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var result = await model
            .DoGenerateAsync(options.ToModelCall(cancellationToken), cancellationToken)
            .ConfigureAwait(false);
        return ToGenerationResult(result);
    }

    internal static ImageGenerationResult ToGenerationResult(ImageModelResult result)
    {
        var images = new List<ProviderImage>();
        for (var index = 0; index < result.Images.Count; index++)
        {
            var image = result.Images[index];
            var bytes = image is string text ? ByteEncoding.FromBase64(text) : (byte[])image!;
            var explicitMediaType =
                result.MediaTypes is { } mediaTypes && index < mediaTypes.Count
                    ? mediaTypes[index]
                    : null;
            images.Add(
                new ProviderImage(
                    string.IsNullOrEmpty(explicitMediaType)
                    || explicitMediaType == "application/octet-stream"
                        ? DetectImageMediaType(bytes)
                        : explicitMediaType!,
                    bytes,
                    null
                )
            );
        }

        var usage = result.Usage is null
            ? null
            : new ImageModelUsage(
                result.Usage.InputTokens,
                result.Usage.OutputTokens,
                result.Usage.TotalTokens
            );
        return new ImageGenerationResult(
            images,
            result.Warnings.Select(warning => warning.ToCallWarning()).ToList(),
            new ImageResponseInfo(
                result.Response.Timestamp ?? DateTime.UtcNow,
                result.Response.ModelId,
                result.Response.Headers
            ),
            usage,
            result.ProviderMetadata,
            result.IsRetryable
        );
    }

    private static string DetectImageMediaType(byte[] bytes)
    {
        var detected = Vercel.AI.ProviderUtils.MediaTypes.DetectMediaType(bytes, "image");
        if (detected is not null)
        {
            return detected;
        }

        // SVG is text, so it has no binary signature. QuiverAI returns it.
        var head = System.Text.Encoding.UTF8.GetString(bytes, 0, Math.Min(bytes.Length, 512));
        return
            head.TrimStart('\uFEFF', ' ', '\t', '\r', '\n')
                .StartsWith("<svg", StringComparison.OrdinalIgnoreCase)
            || (
                head.TrimStart().StartsWith("<?xml", StringComparison.Ordinal)
                && head.Contains("<svg")
            )
            ? "image/svg+xml"
            : "image/png";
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
            ProviderOptions = ToProviderOptions(call.ProviderOptionsElement),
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
                : new ImageModelUsage(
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
            result.IsRetryable,
            result.MediaTypes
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
