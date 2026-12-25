// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using ImageModelFile = Vercel.AI.Operations.ImageModelFile;

namespace Vercel.AI.DeepInfra;

/// <summary>
/// DeepInfra image model. Generation posts to <c>/inference/{model}</c>.
/// Edits post multipart to the OpenAI-compatible <c>/openai/images/edits</c> route.
/// </summary>
public sealed class DeepInfraImageModel : IImageModel, IImageCallOptionsModel
{
    private readonly DeepInfraProvider _provider;
    private readonly Func<DateTimeOffset>? _clock;

    /// <summary>Creates an image model. <paramref name="clock"/> sets the response timestamp and defaults to UTC now.</summary>
    public DeepInfraImageModel(
        DeepInfraProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock;
    }

    /// <inheritdoc />
    public string Provider => "deepinfra.image";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>DeepInfra accepts one image per call.</summary>
    public int MaxImagesPerCall => 1;

    /// <summary>True when the model takes input images, false when it does not, null when unknown. Maps to <c>supportsFileInputs</c>.</summary>
    public bool? SupportsFileInputs => FileInputModels.Contains(ModelId) ? true : null;

    /// <summary>True when the model takes a mask, false when it takes input images but no mask, null when unknown. Maps to <c>supportsMaskInputs</c>.</summary>
    public bool? SupportsMaskInputs => SupportsFileInputs;

    int? IImageModel.MaxImagesPerCall => MaxImagesPerCall;

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<bool?>(SupportsFileInputs);

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult<bool?>(SupportsMaskInputs);

    /// <inheritdoc />
    public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken) =>
        Task.FromResult<int?>(MaxImagesPerCall);

    /// <inheritdoc />
    public Task<global::Vercel.AI.Operations.ImageModelResult> DoGenerateAsync(
        global::Vercel.AI.Operations.ImageModelCall call,
        CancellationToken cancellationToken
    ) => ImageModelBridge.GenerateAsync(this, call, cancellationToken);

    private static readonly HashSet<string> FileInputModels = new(StringComparer.Ordinal)
    {
        "stabilityai/sd3.5",
        "black-forest-labs/FLUX-1.1-pro",
        "black-forest-labs/FLUX-1-schnell",
        "black-forest-labs/FLUX-1-dev",
        "black-forest-labs/FLUX-pro",
        "black-forest-labs/FLUX.1-Kontext-dev",
        "black-forest-labs/FLUX.1-Kontext-pro",
        "Qwen/Qwen-Image-Edit",
        "stabilityai/sd3.5-medium",
        "stabilityai/sdxl-turbo",
    };

    /// <inheritdoc />
    public async Task<ImageGenerationResult> DoGenerateAsync(
        ImageCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var timestamp = _clock?.Invoke() ?? DateTimeOffset.UtcNow;
        var warnings = new List<CallWarning>();
        if (options.Files != null && options.Files.Count > 0)
        {
            var headers = await _provider
                .CreateHeadersAsync(options.Headers, cancellationToken)
                .ConfigureAwait(false);
            var edited = await _provider
                .PostMultipartAsync(
                    EditUri(),
                    await BuildEditFormAsync(options, warnings, headers, cancellationToken)
                        .ConfigureAwait(false),
                    headers,
                    cancellationToken
                )
                .ConfigureAwait(false);
            return ReadEditedImages(
                edited.Body,
                warnings,
                new ImageResponseInfo(timestamp, ModelId, edited.Headers)
            );
        }

        var body = new JsonObject { ["prompt"] = options.Prompt, ["num_images"] = options.Count };
        if (!string.IsNullOrEmpty(options.AspectRatio))
        {
            body["aspect_ratio"] = options.AspectRatio;
        }

        var size = SplitSize(options.Size);
        if (size != null)
        {
            body["width"] = size.Value.Width;
            body["height"] = size.Value.Height;
        }

        if (options.Seed != null)
        {
            body["seed"] = options.Seed.Value;
        }

        OpenAICompatibleImages.MergeOptions(body, Provider, options.ProviderOptions, warnings);
        var origin = string.IsNullOrEmpty(_provider.Options.ImageBaseUrl)
            ? "https://api.deepinfra.com/v1/inference"
            : _provider.Options.ImageBaseUrl!.TrimEnd('/');
        var response = await _provider
            .PostJsonAsync(
                new Uri(origin + "/" + ModelId),
                body.ToJsonString(),
                (
                    await _provider
                        .CreateHeadersAsync(options.Headers, cancellationToken)
                        .ConfigureAwait(false)
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
        return ReadImages(
            response.Body,
            warnings,
            new ImageResponseInfo(timestamp, ModelId, response.Headers)
        );
    }

    /// <summary>Reads <c>detail.error</c>, then the shared OpenAI-compatible error message.</summary>
    public static string? ReadError(string? body)
    {
        if (!string.IsNullOrWhiteSpace(body))
        {
            try
            {
                var root = JsonStrings.ParseNode(body!) as JsonObject;
                if (
                    root?["detail"] is JsonObject detail
                    && detail["error"] is JsonValue value
                    && value.TryGetValue<string>(out var text)
                    && !string.IsNullOrEmpty(text)
                )
                {
                    return text;
                }
            }
            catch (JsonException) { }
        }

        return OpenAICompatibleChat.ReadErrorMessage(body);
    }

    private Uri EditUri()
    {
        var origin = string.IsNullOrEmpty(_provider.Options.ImageBaseUrl)
            ? "https://api.deepinfra.com/v1/inference"
            : _provider.Options.ImageBaseUrl!.TrimEnd('/');
        return new Uri(origin.Replace("/inference", "/openai") + "/images/edits");
    }

    // Maps to the `convertToFormData` call for `/images/edits`, with `useArrayBrackets: false`. Provider
    // options come last, so they can replace a field, and a null one removes it.
    private async Task<MultipartFormDataContent> BuildEditFormAsync(
        ImageCallOptions options,
        List<CallWarning> warnings,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        var args = new JsonObject();
        OpenAICompatibleImages.MergeOptions(args, Provider, options.ProviderOptions, warnings);

        var images = new List<MultipartFile>();
        foreach (var file in options.Files!)
        {
            images.Add(
                await FileToBlobAsync(file, headers, cancellationToken).ConfigureAwait(false)
            );
        }

        var input = new Dictionary<string, object?>
        {
            ["model"] = ModelId,
            ["prompt"] = options.Prompt,
            ["image"] = images,
            ["mask"] =
                options.Mask == null
                    ? null
                    : await FileToBlobAsync(options.Mask, headers, cancellationToken)
                        .ConfigureAwait(false),
            ["n"] = options.Count,
            ["size"] = string.IsNullOrEmpty(options.Size) ? null : options.Size,
        };
        foreach (var pair in args)
        {
            input[pair.Key] = pair.Value is JsonObject nested ? nested.ToJsonString() : pair.Value;
        }

        return MultipartForm.ConvertToFormData(input, useArrayBrackets: false);
    }

    // Maps to `fileToBlob`.
    private async Task<MultipartFile> FileToBlobAsync(
        ImageModelFile file,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        if (file.Type == "url")
        {
            var (data, mediaType) = await ImageFileDownload
                .DownloadBlobAsync(
                    _provider,
                    headers,
                    file.Url!,
                    cancellationToken,
                    ImageFileDownload.ConfigFetch(_provider.Options)
                )
                .ConfigureAwait(false);
            return new MultipartFile(
                OpenAICompatibleImages.FileContent(ImageModelFile.FromFile(data, mediaType))
            );
        }

        return new MultipartFile(OpenAICompatibleImages.FileContent(file), file.FileName ?? "blob");
    }

    private static ImageGenerationResult ReadEditedImages(
        string? json,
        IReadOnlyList<CallWarning> warnings,
        ImageResponseInfo response
    )
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json!);
        var images = new List<GeneratedImage>();
        if (
            document.RootElement.TryGetProperty("data", out var data)
            && data.ValueKind == JsonValueKind.Array
        )
        {
            foreach (var item in data.EnumerateArray())
            {
                if (
                    item.TryGetProperty("b64_json", out var b64)
                    && b64.ValueKind == JsonValueKind.String
                )
                {
                    images.Add(
                        new GeneratedImage(
                            "image/png",
                            Convert.FromBase64String(b64.GetStringValue() ?? string.Empty),
                            null
                        )
                    );
                }
            }
        }

        return new ImageGenerationResult(images, warnings, response);
    }

    private static (string Width, string Height)? SplitSize(string? size)
    {
        if (string.IsNullOrEmpty(size))
        {
            return null;
        }

        var parts = size!.Split('x');
        if (parts.Length != 2)
        {
            return null;
        }

        return (parts[0], parts[1]);
    }

    private static ImageGenerationResult ReadImages(
        string? json,
        IReadOnlyList<CallWarning> warnings,
        ImageResponseInfo response
    )
    {
        using var document = JsonDocument.Parse(string.IsNullOrWhiteSpace(json) ? "{}" : json!);
        var images = new List<GeneratedImage>();
        if (
            !document.RootElement.TryGetProperty("images", out var items)
            || items.ValueKind != JsonValueKind.Array
        )
        {
            return new ImageGenerationResult(images, warnings, response);
        }

        foreach (var item in items.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String)
            {
                continue;
            }

            var value = item.GetStringValue() ?? string.Empty;
            var comma = value.IndexOf(",", StringComparison.Ordinal);
            if (value.StartsWith("data:", StringComparison.Ordinal) && comma >= 0)
            {
                value = value.Substring(comma + 1);
            }

            images.Add(new GeneratedImage("image/png", Convert.FromBase64String(value), null));
        }

        return new ImageGenerationResult(images, warnings, response);
    }
}
