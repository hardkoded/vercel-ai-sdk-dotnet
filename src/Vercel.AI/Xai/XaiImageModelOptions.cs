// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Xai;

/// <summary>The output resolution of an xAI image. Maps to the <c>resolution</c> enum of <c>xaiImageModelOptions</c>.</summary>
public enum XaiImageResolution
{
    /// <summary><c>1k</c>.</summary>
    K1,

    /// <summary><c>1.5k</c>.</summary>
    K1_5,

    /// <summary><c>2k</c>.</summary>
    K2,
}

/// <summary>The quality of an xAI image. Maps to the <c>quality</c> enum of <c>xaiImageModelOptions</c>.</summary>
public enum XaiImageQuality
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>How an xAI image is returned. Maps to the <c>responseFormat</c> enum of <c>xaiImageModelOptions</c>.</summary>
public enum XaiImageResponseFormat
{
    /// <summary><c>url</c>: the image is stored in the xAI Files API and returned as a URL.</summary>
    Url,

    /// <summary><c>b64_json</c>.</summary>
    B64Json,
}

/// <summary>
/// The <c>xai</c> provider options of an image call. Assign it to <c>ProviderOptions</c> as it is.
/// Maps to <c>XaiImageModelOptions</c> of <c>xai-image-model-options.ts</c>.
/// </summary>
public sealed class XaiImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    private static readonly string[] Resolutions = { "1k", "1.5k", "2k" };
    private static readonly string[] Qualities = { "low", "medium", "high", "auto" };
    private static readonly string[] ResponseFormats = { "url", "b64_json" };

    /// <summary>The aspect ratio. Maps to <c>aspect_ratio</c>.</summary>
    public string? AspectRatio { get; set; }

    /// <summary>The output format of the image. Maps to <c>output_format</c>.</summary>
    public string? OutputFormat { get; set; }

    /// <summary>Whether the request waits for the image. Maps to <c>sync_mode</c>.</summary>
    public bool? SyncMode { get; set; }

    /// <summary>The output resolution.</summary>
    public XaiImageResolution? Resolution { get; set; }

    /// <summary>The quality of the image.</summary>
    public XaiImageQuality? Quality { get; set; }

    /// <summary>A unique identifier representing the end user, for abuse monitoring.</summary>
    public string? User { get; set; }

    /// <summary>Whether the image is returned as a URL or as base64 data.</summary>
    public XaiImageResponseFormat? ResponseFormat { get; set; }

    /// <summary>Stores the generated image in the xAI Files API.</summary>
    public XaiImageStorageOptions? StorageOptions { get; set; }

    internal static string ToWire(XaiImageResolution resolution) => Resolutions[(int)resolution];

    internal static string ToWire(XaiImageQuality quality) => Qualities[(int)quality];

    internal static string ToWire(XaiImageResponseFormat format) => ResponseFormats[(int)format];

    /// <summary>
    /// Validates the options and builds the <c>xai</c> provider options entry. Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has a value that xAI does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (AspectRatio is not null)
        {
            json["aspect_ratio"] = AspectRatio;
        }

        if (OutputFormat is not null)
        {
            json["output_format"] = OutputFormat;
        }

        if (SyncMode is { } syncMode)
        {
            json["sync_mode"] = syncMode;
        }

        if (Resolution is { } resolution)
        {
            json["resolution"] = ToWire(resolution);
        }

        if (Quality is { } quality)
        {
            json["quality"] = ToWire(quality);
        }

        if (User is not null)
        {
            json["user"] = User;
        }

        if (ResponseFormat is { } responseFormat)
        {
            json["responseFormat"] = ToWire(responseFormat);
        }

        if (StorageOptions is { } storage)
        {
            var storageJson = new JsonObject { ["filename"] = storage.Filename };
            if (storage.ExpiresAfter is { } expiresAfter)
            {
                storageJson["expiresAfter"] = expiresAfter;
            }

            if (storage.PublicUrlExpiresAfter is { } publicExpiresAfter)
            {
                storageJson["publicUrl"] = new JsonObject { ["expiresAfter"] = publicExpiresAfter };
            }
            else if (storage.PublicUrl is { } publicUrl)
            {
                storageJson["publicUrl"] = publicUrl;
            }
            else if (storage.PublicUrlIsObject)
            {
                storageJson["publicUrl"] = new JsonObject();
            }

            json["storageOptions"] = storageJson;
        }

        var result = new Dictionary<string, JsonElement>
        {
            [XaiProvider.ProviderId] = JsonSerializer.SerializeToElement(json),
        };

        // The parse path is the one validator of the option shape, so the options that are built here are the ones the model reads.
        Parse(JsonSerializer.SerializeToElement(result));
        return result;
    }

    /// <summary>Reads the <c>xai</c> entry of <paramref name="providerOptions"/>. Unknown keys are ignored.</summary>
    /// <exception cref="InvalidArgumentException">A known option has the wrong type or value.</exception>
    internal static XaiImageModelOptions Parse(JsonElement? providerOptions)
    {
        var options = new XaiImageModelOptions();
        var xai = OpenAIJson.Child(providerOptions, "xai");
        if (xai is not { ValueKind: JsonValueKind.Object } values)
        {
            return options;
        }

        options.AspectRatio = ReadString(values, "aspect_ratio", null);
        options.OutputFormat = ReadString(values, "output_format", null);
        options.Resolution = ReadString(values, "resolution", Resolutions) is { } resolution
            ? (XaiImageResolution)Array.IndexOf(Resolutions, resolution)
            : null;
        options.Quality = ReadString(values, "quality", Qualities) is { } quality
            ? (XaiImageQuality)Array.IndexOf(Qualities, quality)
            : null;
        options.User = ReadString(values, "user", null);
        options.ResponseFormat = ReadString(values, "responseFormat", ResponseFormats) is { } format
            ? (XaiImageResponseFormat)Array.IndexOf(ResponseFormats, format)
            : null;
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
            || filename.GetStringValue() is not { Length: > 0 } name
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

        var text = value.GetStringValue()!;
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
public sealed class XaiImageStorageOptions
{
    /// <summary>The name of the stored file.</summary>
    public string Filename { get; set; } = string.Empty;

    /// <summary>Seconds until the file expires, from 3600 to 2592000.</summary>
    public int? ExpiresAfter { get; set; }

    /// <summary>Whether the file gets a public URL.</summary>
    public bool? PublicUrl { get; set; }

    /// <summary>Seconds until the public URL expires, from 3600 to 2592000. Setting it turns the public URL on.</summary>
    public int? PublicUrlExpiresAfter { get; set; }

    /// <summary>True when <c>publicUrl</c> was given as an object, even an empty one.</summary>
    internal bool PublicUrlIsObject { get; set; }
}
