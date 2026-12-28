// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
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

    private static readonly Regex DataUrlPrefix = new(
        @"\Adata:image/\w+;base64,",
        RegexOptions.ECMAScript,
        TimeSpan.FromSeconds(1)
    );

    /// <inheritdoc />
    public async Task<ImageGenerationResult> DoGenerateAsync(
        ImageCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var timestamp = _clock?.Invoke() ?? DateTimeOffset.UtcNow;
        var warnings = new List<CallWarning>();
        DeepInfraImageModelOptions.DeepInfraImageModelOptionsSchema(options.ProviderOptions);
        if (options.Files != null && options.Files.Count > 0)
        {
            var headers = await _provider
                .CreateHeadersAsync(options.Headers, cancellationToken)
                .ConfigureAwait(false);
            var editUri = EditUri();
            var edited = await _provider
                .PostMultipartAsync(
                    editUri,
                    await BuildEditFormAsync(options, warnings, headers, cancellationToken)
                        .ConfigureAwait(false),
                    headers,
                    cancellationToken
                )
                .ConfigureAwait(false);
            return new ImageGenerationResult(
                ReadImages(
                    edited,
                    editUri,
                    DeepInfraEditResponseSchema,
                    edited.RequestBodyValues?.Invoke()
                ),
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
        var uri = new Uri(origin + "/" + ModelId);
        var response = await _provider
            .PostJsonAsync(
                uri,
                body.StringifyJson(),
                (
                    await _provider
                        .CreateHeadersAsync(options.Headers, cancellationToken)
                        .ConfigureAwait(false)
                ),
                cancellationToken
            )
            .ConfigureAwait(false);
        return new ImageGenerationResult(
            ReadImages(
                response,
                uri,
                value =>
                    DeepInfraImageResponseSchema(value)
                        .ConvertAll(image => DataUrlPrefix.Replace(image, string.Empty)),
                body
            ),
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
                var root = SecureJson.ParseNode(body!) as JsonObject;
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
            input[pair.Key] = pair.Value is JsonObject nested ? nested.StringifyJson() : pair.Value;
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

    // A response that fails the schema throws, so a call never returns fewer images than the provider sent.
    private static List<GeneratedImage> ReadImages(
        ProviderTextResponse response,
        Uri uri,
        Func<JsonElement, List<string>> schema,
        object? requestBodyValues = null
    ) =>
        ResponseHandlers
            .ParseJsonResponse(
                response.Body,
                200,
                uri.AbsoluteUri,
                response.Headers,
                schema,
                requestBodyValues
            )
            .ConvertAll(data => new GeneratedImage(
                "image/png",
                Convert.FromBase64String(data),
                null
            ));

    // Maps to `deepInfraImageResponseSchema`.
    private static List<string> DeepInfraImageResponseSchema(JsonElement value)
    {
        var images = new List<string>();
        foreach (var item in RequiredArray(value, "images"))
        {
            if (item.ValueKind != JsonValueKind.String)
            {
                throw new InvalidDataException("Expected string in \"images\".");
            }

            images.Add(item.GetStringValue()!);
        }

        return images;
    }

    // Maps to `deepInfraEditResponseSchema`.
    private static List<string> DeepInfraEditResponseSchema(JsonElement value)
    {
        var images = new List<string>();
        foreach (var item in RequiredArray(value, "data"))
        {
            if (
                item.ValueKind != JsonValueKind.Object
                || !item.TryGetProperty("b64_json", out var b64)
                || b64.ValueKind != JsonValueKind.String
            )
            {
                throw new InvalidDataException("Expected string at \"data[].b64_json\".");
            }

            images.Add(b64.GetStringValue()!);
        }

        return images;
    }

    private static JsonElement.ArrayEnumerator RequiredArray(JsonElement value, string name) =>
        value.ValueKind == JsonValueKind.Object
        && value.TryGetProperty(name, out var property)
        && property.ValueKind == JsonValueKind.Array
            ? property.EnumerateArray()
            : throw new InvalidDataException("Expected array at \"" + name + "\".");
}
