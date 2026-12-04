// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;

namespace Vercel.AI.Xai;

/// <summary>The <c>xai</c> provider options of an image call. Maps to <c>xaiImageModelOptions</c>.</summary>
internal sealed class XaiImageModelOptions
{
    private static readonly string[] Resolutions = { "1k", "1.5k", "2k" };
    private static readonly string[] Qualities = { "low", "medium", "high", "auto" };
    private static readonly string[] ResponseFormats = { "url", "b64_json" };

    public string? AspectRatio { get; private set; }

    public string? OutputFormat { get; private set; }

    public bool? SyncMode { get; private set; }

    public string? Resolution { get; private set; }

    public string? Quality { get; private set; }

    public string? User { get; private set; }

    public string? ResponseFormat { get; private set; }

    public XaiImageStorageOptions? StorageOptions { get; private set; }

    /// <summary>Reads the <c>xai</c> entry of <paramref name="providerOptions"/>. Unknown keys are ignored.</summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    public static XaiImageModelOptions Parse(JsonElement? providerOptions)
    {
        var options = new XaiImageModelOptions();
        var xai = OpenAIJson.Child(providerOptions, "xai");
        if (xai is not { ValueKind: JsonValueKind.Object } values)
        {
            return options;
        }

        options.AspectRatio = ReadString(values, "aspect_ratio", null);
        options.OutputFormat = ReadString(values, "output_format", null);
        options.Resolution = ReadString(values, "resolution", Resolutions);
        options.Quality = ReadString(values, "quality", Qualities);
        options.User = ReadString(values, "user", null);
        options.ResponseFormat = ReadString(values, "responseFormat", ResponseFormats);
        if (
            values.TryGetProperty("storageOptions", out var storage)
            && storage.ValueKind != JsonValueKind.Null
        )
        {
            options.StorageOptions = ReadStorageOptions(values, storage);
        }
        if (
            values.TryGetProperty("sync_mode", out var syncMode)
            && syncMode.ValueKind != JsonValueKind.Null
        )
        {
            options.SyncMode = syncMode.ValueKind is JsonValueKind.True or JsonValueKind.False
                ? syncMode.GetBoolean()
                : throw Invalid(values, "sync_mode must be a boolean");
        }

        return options;
    }

    private static XaiImageStorageOptions ReadStorageOptions(JsonElement values, JsonElement raw)
    {
        if (
            raw.ValueKind != JsonValueKind.Object
            || !raw.TryGetProperty("filename", out var filename)
            || filename.ValueKind != JsonValueKind.String
            || filename.GetString() is not { Length: > 0 } name
        )
        {
            throw Invalid(values, "storageOptions.filename must be a non-empty string");
        }

        var storage = new XaiImageStorageOptions { Filename = name };
        if (raw.TryGetProperty("expiresAfter", out var expiresAfter))
        {
            storage.ExpiresAfter = ReadExpiresAfter(
                values,
                expiresAfter,
                "storageOptions.expiresAfter"
            );
        }

        if (raw.TryGetProperty("publicUrl", out var publicUrl))
        {
            switch (publicUrl.ValueKind)
            {
                case JsonValueKind.True:
                case JsonValueKind.False:
                    storage.PublicUrl = publicUrl.GetBoolean();
                    break;
                case JsonValueKind.Object:
                    storage.PublicUrlIsObject = true;
                    if (publicUrl.TryGetProperty("expiresAfter", out var publicExpiresAfter))
                    {
                        storage.PublicUrlExpiresAfter = ReadExpiresAfter(
                            values,
                            publicExpiresAfter,
                            "storageOptions.publicUrl.expiresAfter"
                        );
                    }

                    break;
                case JsonValueKind.Null:
                    break;
                default:
                    throw Invalid(
                        values,
                        "storageOptions.publicUrl must be a boolean or an object"
                    );
            }
        }

        return storage;
    }

    private static int? ReadExpiresAfter(JsonElement values, JsonElement value, string name)
    {
        if (value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        return
            value.ValueKind == JsonValueKind.Number
            && value.TryGetInt32(out var number)
            && number is >= 3_600 and <= 2_592_000
            ? number
            : throw Invalid(values, name + " must be an integer from 3600 to 2592000");
    }

    private static string? ReadString(JsonElement values, string name, string[]? allowed)
    {
        if (!values.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.String)
        {
            throw Invalid(values, name + " must be a string");
        }

        var text = value.GetString()!;
        if (allowed != null && Array.IndexOf(allowed, text) < 0)
        {
            throw Invalid(values, name + " must be one of " + string.Join(", ", allowed));
        }

        return text;
    }

    private static InvalidArgumentException Invalid(JsonElement values, string message)
    {
        return new InvalidArgumentException(
            "providerOptions",
            values,
            "invalid xai provider options: " + message
        );
    }
}

/// <summary>The <c>storageOptions</c> of <c>xaiImageModelOptions</c>.</summary>
internal sealed class XaiImageStorageOptions
{
    public string Filename { get; set; } = string.Empty;

    public int? ExpiresAfter { get; set; }

    public bool? PublicUrl { get; set; }

    public int? PublicUrlExpiresAfter { get; set; }

    /// <summary>True when <c>publicUrl</c> was given as an object, even an empty one.</summary>
    public bool PublicUrlIsObject { get; set; }
}
