// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateText;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using ProviderGeneratedImage = Vercel.AI.Provider.GeneratedImage;

namespace Vercel.AI.Xai;

/// <summary>Settings of <see cref="XaiImageModel"/>. Maps to <c>XaiImageModelConfig</c>.</summary>
public sealed class XaiImageModelConfig
{
    /// <summary>Creates a config. <paramref name="headers"/> maps <c>headers</c>: the model adds no headers of its own.</summary>
    public XaiImageModelConfig(
        string provider,
        string baseUrl,
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers,
        HttpClient httpClient
    )
    {
        Provider = provider ?? throw new ArgumentNullException(nameof(provider));
        BaseUrl = baseUrl ?? throw new ArgumentNullException(nameof(baseUrl));
        Headers = headers ?? throw new ArgumentNullException(nameof(headers));
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    /// <summary>Provider id, for example <c>xai.image</c>.</summary>
    public string Provider { get; }

    /// <summary>API base URL.</summary>
    public string BaseUrl { get; }

    /// <summary>Resolves the request headers, including the credential.</summary>
    public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }

    /// <summary>Maps <c>fetch</c>: the HTTP client for API calls.</summary>
    public HttpClient HttpClient { get; }

    /// <summary>HTTP client that downloads URL-only images. Defaults to a client that does not follow redirects.</summary>
    public HttpClient? DownloadHttpClient { get; set; }

    /// <summary>Sets the response timestamp and defaults to UTC now. Maps to <c>_internal.currentDate</c>.</summary>
    public Func<DateTime>? CurrentDate { get; set; }
}

/// <summary>xAI image model, over <c>/images/generations</c> and <c>/images/edits</c>. Maps to <c>XaiImageModel</c>.</summary>
public sealed class XaiImageModel : IImageModel
{
    private readonly XaiImageModelConfig _config;

    /// <summary>Creates a model.</summary>
    public XaiImageModel(string modelId, XaiImageModelConfig config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        MaxImagesPerCall = XaiModelCatalog
            .GetXaiImageModelEntry(modelId)
            .Capabilities.MaxImagesPerCall;
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

    /// <inheritdoc cref="IImageModel.Provider" />
    public string Provider => _config.Provider;

    /// <inheritdoc cref="IImageModel.ModelId" />
    public string ModelId { get; }

    /// <summary>Maximum images in one call. Maps to <c>maxImagesPerCall</c>.</summary>
    public int? MaxImagesPerCall { get; }

    /// <summary>Whether the model takes input images. Null when the catalog does not say. Maps to <c>supportsFileInputs</c>.</summary>
    public bool? SupportsFileInputs =>
        Known(XaiModelCatalog.GetXaiImageModelEntry(ModelId).Capabilities.FileInput);

    /// <summary>Whether the model takes a mask. Null when the catalog does not say. Maps to <c>supportsMaskInputs</c>.</summary>
    public bool? SupportsMaskInputs =>
        Known(XaiModelCatalog.GetXaiImageModelEntry(ModelId).Capabilities.MaskInput);

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(SupportsFileInputs);
    }

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(SupportsMaskInputs);
    }

    /// <inheritdoc />
    public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken)
    {
        return Task.FromResult(MaxImagesPerCall);
    }

    /// <inheritdoc />
    public async Task<ImageModelResult> DoGenerateAsync(
        ImageModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var warnings = new List<OperationWarning>();

        if (call.Size != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "size",
                    "This model does not support the `size` option. Use `aspectRatio` instead."
                )
            );
        }

        if (call.Seed != null)
        {
            warnings.Add(OperationWarning.Unsupported("seed"));
        }

        if (call.Mask != null)
        {
            warnings.Add(OperationWarning.Unsupported("mask"));
        }

        var xaiOptions = XaiImageModelOptions.Parse(call.ProviderOptionsElement);

        var imageUrls = (call.Files ?? [])
            .Select(FileDataConversions.ConvertImageModelFileToDataUri)
            .ToList();
        var endpoint = imageUrls.Count > 0 ? "images/edits" : "images/generations";

        var body = new JsonObject
        {
            ["model"] = ModelId,
            ["prompt"] = call.Prompt,
            ["n"] = call.N,
            ["response_format"] = xaiOptions?.ResponseFormat is { } responseFormat
                ? XaiImageModelOptions.ToWire(responseFormat)
                : "b64_json",
        };

        if (call.AspectRatio != null)
        {
            body["aspect_ratio"] = call.AspectRatio;
        }

        if (xaiOptions?.OutputFormat != null)
        {
            body["output_format"] = xaiOptions.OutputFormat;
        }

        if (xaiOptions?.SyncMode != null)
        {
            body["sync_mode"] = xaiOptions.SyncMode;
        }

        if (xaiOptions?.AspectRatio != null && call.AspectRatio == null)
        {
            body["aspect_ratio"] = xaiOptions.AspectRatio;
        }

        if (xaiOptions?.Resolution != null)
        {
            body["resolution"] = XaiImageModelOptions.ToWire(xaiOptions.Resolution.Value);
        }

        if (xaiOptions?.Quality != null)
        {
            body["quality"] = XaiImageModelOptions.ToWire(xaiOptions.Quality.Value);
        }

        if (xaiOptions?.User != null)
        {
            body["user"] = xaiOptions.User;
        }

        if (xaiOptions?.StorageOptions is { } storage)
        {
            var storageOptions = new JsonObject { ["filename"] = storage.Filename };
            if (storage.ExpiresAfter != null)
            {
                storageOptions["expires_after"] = storage.ExpiresAfter;
            }

            if (storage.PublicUrlIsObject)
            {
                var publicUrl = new JsonObject();
                if (storage.PublicUrlExpiresAfter != null)
                {
                    publicUrl["expires_after"] = storage.PublicUrlExpiresAfter;
                }

                storageOptions["public_url"] = publicUrl;
            }
            else if (storage.PublicUrl != null)
            {
                storageOptions["public_url"] = storage.PublicUrl;
            }

            body["storage_options"] = storageOptions;
        }

        if (imageUrls.Count == 1)
        {
            body["image"] = ImageUrl(imageUrls[0]);
        }
        else if (imageUrls.Count > 1)
        {
            body["images"] = new JsonArray(imageUrls.Select(ImageUrl).ToArray<JsonNode?>());
        }

        var timestamp = _config.CurrentDate?.Invoke() ?? DateTime.UtcNow;
        var headers = ProviderExchange.Merge(
            await _config.Headers(cancellationToken).ConfigureAwait(false),
            call.Headers
        );
        var response = await ProviderExchange
            .SendAsync(
                _config.HttpClient,
                HttpMethod.Post,
                ApiKeys.Combine(_config.BaseUrl, endpoint),
                ProviderExchange.Json(body.StringifyJson()),
                headers,
                cancellationToken,
                XaiError.FailedResponseHandler
            )
            .ConfigureAwait(false);

        var root = ResponseHandlers.ParseJsonResponse(response, ValidateResponse);
        var data = ReadImages(root);
        if (data.Any(image => image.RespectModeration == false))
        {
            throw new AiSdkException(
                "Image generation was blocked due to a content policy violation."
            );
        }

        var hasAllBase64 = data.All(image => image.B64Json != null);
        // Upstream downloads URL-only images with Promise.all.
        object?[] images = hasAllBase64
            ? data.Select(image => (object?)image.B64Json).ToArray()
            : await Task.WhenAll(
                    data.Select(async image =>
                        (object?)
                            await DownloadImageAsync(image.Url!, headers, cancellationToken)
                                .ConfigureAwait(false)
                    )
                )
                .ConfigureAwait(false);

        var metadata = new JsonObject
        {
            ["images"] = new JsonArray(
                data.Select(image => (JsonNode?)ImageMetadata(image)).ToArray()
            ),
        };
        if (ReadCost(root) is { } cost)
        {
            metadata["costInUsdTicks"] = cost;
        }

        return new ImageModelResult(
            images,
            warnings,
            providerMetadata: new JsonObject { [XaiProvider.ProviderId] = metadata }.ToElement(),
            response: new ProviderResponse(response.Headers, timestamp: timestamp, modelId: ModelId)
        );
    }

    private static bool? Known(ModelCapability capability)
    {
        return capability.IsUnknown || capability.Condition != null ? null : capability.IsSupported;
    }

    private static JsonObject ImageMetadata(XaiImageData image)
    {
        var entry = new JsonObject();
        if (!string.IsNullOrEmpty(image.RevisedPrompt))
        {
            entry["revisedPrompt"] = image.RevisedPrompt;
        }

        if (image.Url != null)
        {
            entry["url"] = image.Url;
        }

        if (image.FileOutput is { } file)
        {
            var fileOutput = new JsonObject
            {
                ["fileId"] = file.FileId,
                ["filename"] = file.Filename,
            };
            if (file.ExpiresAt != null)
            {
                fileOutput["expiresAt"] = file.ExpiresAt;
            }

            if (file.PublicUrl != null)
            {
                fileOutput["publicUrl"] = file.PublicUrl;
            }

            if (file.PublicUrlError != null)
            {
                fileOutput["publicUrlError"] = file.PublicUrlError;
            }

            if (file.PublicUrlExpiresAt != null)
            {
                fileOutput["publicUrlExpiresAt"] = file.PublicUrlExpiresAt;
            }

            entry["fileOutput"] = fileOutput;
        }

        if (image.StorageError != null)
        {
            entry["storageError"] = image.StorageError;
        }

        return entry;
    }

    private static JsonObject ImageUrl(string url)
    {
        return new JsonObject { ["url"] = url, ["type"] = "image_url" };
    }

    // Maps to xaiImageResponseSchema.
    private static JsonElement ValidateResponse(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && root.TryGetProperty("data", out var data)
        && data.ValueKind == JsonValueKind.Array
        && data.EnumerateArray().All(IsImage)
        && IsNullish(root, "usage", JsonValueKind.Object)
        && (
            !root.TryGetProperty("usage", out var usage)
            || usage.ValueKind == JsonValueKind.Null
            || IsNullish(usage, "cost_in_usd_ticks", JsonValueKind.Number)
        )
            ? root
            : throw new InvalidDataException("Invalid xAI image response.");

    private static bool IsImage(JsonElement image) =>
        image.ValueKind == JsonValueKind.Object
        && IsNullish(image, "url", JsonValueKind.String)
        && IsNullish(image, "b64_json", JsonValueKind.String)
        && IsNullish(image, "revised_prompt", JsonValueKind.String)
        && (
            IsNullish(image, "respect_moderation", JsonValueKind.True)
            || IsNullish(image, "respect_moderation", JsonValueKind.False)
        )
        && IsNullish(image, "storage_error", JsonValueKind.String)
        && IsNullish(image, "file_output", JsonValueKind.Object)
        && (
            !image.TryGetProperty("file_output", out var file)
            || file.ValueKind == JsonValueKind.Null
            || (
                file.TryGetProperty("file_id", out var fileId)
                && fileId.ValueKind == JsonValueKind.String
                && file.TryGetProperty("filename", out var filename)
                && filename.ValueKind == JsonValueKind.String
                && IsNullish(file, "expires_at", JsonValueKind.Number)
                && IsNullish(file, "public_url", JsonValueKind.String)
                && IsNullish(file, "public_url_error", JsonValueKind.String)
                && IsNullish(file, "public_url_expires_at", JsonValueKind.Number)
            )
        );

    private static bool IsNullish(JsonElement element, string name, JsonValueKind kind) =>
        !element.TryGetProperty(name, out var value)
        || value.ValueKind == JsonValueKind.Null
        || value.ValueKind == kind;

    private static List<XaiImageData> ReadImages(JsonElement root)
    {
        var items = new List<XaiImageData>();
        foreach (var item in root.GetProperty("data").EnumerateArray())
        {
            items.Add(
                new XaiImageData(
                    Text(item, "url"),
                    Text(item, "b64_json"),
                    Text(item, "revised_prompt"),
                    item.TryGetProperty("respect_moderation", out var moderation)
                    && moderation.ValueKind is JsonValueKind.True or JsonValueKind.False
                        ? moderation.GetBoolean()
                        : null,
                    item.TryGetProperty("file_output", out var fileOutput)
                    && fileOutput.ValueKind == JsonValueKind.Object
                        ? new XaiFileOutput(
                            fileOutput.GetProperty("file_id").GetStringValue()!,
                            fileOutput.GetProperty("filename").GetStringValue()!,
                            Number(fileOutput, "expires_at"),
                            Text(fileOutput, "public_url"),
                            Text(fileOutput, "public_url_error"),
                            Number(fileOutput, "public_url_expires_at")
                        )
                        : null,
                    Text(item, "storage_error")
                )
            );
        }

        return items;
    }

    private static double? ReadCost(JsonElement root)
    {
        return
            root.TryGetProperty("usage", out var usage)
            && usage.ValueKind == JsonValueKind.Object
            && usage.TryGetProperty("cost_in_usd_ticks", out var cost)
            && cost.ValueKind == JsonValueKind.Number
            ? cost.GetDouble()
            : null;
    }

    private static double? Number(JsonElement item, string name)
    {
        return item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;
    }

    private static string? Text(JsonElement item, string name)
    {
        return item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }

    private async Task<byte[]> DownloadImageAsync(
        string url,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        // The URL is a generated-image URL from the provider response; validate it.
        var image = await ProviderExchange
            .GetResponseUrlAsync(
                _config.HttpClient,
                url,
                _config.BaseUrl,
                DownloadUrls.ValidateDownloadUrl,
                null,
                cancellationToken,
                ProviderExchange.DownloadClient(_config.DownloadHttpClient),
                ProviderExchange.UserAgentOnly(headers)
            )
            .ConfigureAwait(false);
        return image.Bytes;
    }

    private sealed record XaiImageData(
        string? Url,
        string? B64Json,
        string? RevisedPrompt,
        bool? RespectModeration,
        XaiFileOutput? FileOutput,
        string? StorageError
    );

    private sealed record XaiFileOutput(
        string FileId,
        string Filename,
        double? ExpiresAt,
        string? PublicUrl,
        string? PublicUrlError,
        double? PublicUrlExpiresAt
    );
}
