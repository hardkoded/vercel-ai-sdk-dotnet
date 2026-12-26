// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.Azure;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Image generation settings beyond the shared prompt and size.</summary>
public sealed class OpenAIImageCall
{
    /// <summary>Creates an image call.</summary>
    public OpenAIImageCall(string prompt)
    {
        Prompt = prompt ?? throw new ArgumentNullException(nameof(prompt));
    }

    /// <summary>Image prompt.</summary>
    public string Prompt { get; }

    /// <summary>How many images to generate.</summary>
    public int Count { get; set; } = 1;

    /// <summary>Size such as <c>1024x1024</c>.</summary>
    public string? Size { get; set; }

    /// <summary>Aspect ratio. OpenAI image models do not accept it.</summary>
    public string? AspectRatio { get; set; }

    /// <summary>Seed. OpenAI image models do not accept it.</summary>
    public int? Seed { get; set; }

    /// <summary>Provider options. The <c>openai</c> object is read.</summary>
    public IReadOnlyDictionary<string, JsonElement>? ProviderOptions { get; set; }

    internal JsonElement? ProviderOptionsElement =>
        Vercel.AI.Operations.OperationJson.ToElement(ProviderOptions);

    /// <summary>Source images for an edit.</summary>
    public IReadOnlyList<OpenAIImageFile>? Files { get; set; }

    /// <summary>Optional edit mask.</summary>
    public OpenAIImageFile? Mask { get; set; }

    /// <summary>Extra HTTP headers.</summary>
    public IReadOnlyDictionary<string, string?>? Headers { get; set; }
}

/// <summary>An image file sent to the edits endpoint.</summary>
public sealed class OpenAIImageFile
{
    /// <summary>Creates an inline image file.</summary>
    public OpenAIImageFile(byte[] data, string mediaType, string? fileName)
    {
        Data = data ?? throw new ArgumentNullException(nameof(data));
        MediaType = mediaType;
        FileName = fileName;
    }

    private OpenAIImageFile(string url)
    {
        Url = url;
        MediaType = "application/octet-stream";
    }

    /// <summary>Creates an image file that is downloaded from <paramref name="url"/> before the edit is sent.</summary>
    public static OpenAIImageFile FromUrl(string url)
    {
        return new OpenAIImageFile(url ?? throw new ArgumentNullException(nameof(url)));
    }

    /// <summary>Image bytes. Null for a file created with <see cref="FromUrl(string)"/>.</summary>
    public byte[]? Data { get; }

    /// <summary>URL to download when the file is a URL image.</summary>
    public string? Url { get; }

    /// <summary>IANA media type.</summary>
    public string MediaType { get; }

    /// <summary>File name used in the multipart body.</summary>
    public string? FileName { get; }
}

/// <summary>Image generation result, including usage and warnings.</summary>
public sealed class OpenAIImageGeneration
{
    internal OpenAIImageGeneration(
        IReadOnlyList<GeneratedImage> images,
        IReadOnlyList<OpenAICallWarning> warnings,
        int? inputTokens,
        int? outputTokens,
        int? totalTokens,
        JsonElement providerMetadata,
        DateTimeOffset timestamp,
        string modelId,
        IReadOnlyDictionary<string, string> headers
    )
    {
        Images = images;
        Warnings = warnings;
        InputTokens = inputTokens;
        OutputTokens = outputTokens;
        TotalTokens = totalTokens;
        ProviderMetadata = providerMetadata;
        Timestamp = timestamp;
        ModelId = modelId;
        Headers = headers;
    }

    /// <summary>Generated images.</summary>
    public IReadOnlyList<GeneratedImage> Images { get; }

    /// <summary>Warnings produced while preparing the request.</summary>
    public IReadOnlyList<OpenAICallWarning> Warnings { get; }

    /// <summary>Input tokens, when the provider reports them.</summary>
    public int? InputTokens { get; }

    /// <summary>Output tokens, when the provider reports them.</summary>
    public int? OutputTokens { get; }

    /// <summary>Total tokens, when the provider reports them.</summary>
    public int? TotalTokens { get; }

    /// <summary>Provider metadata, including per-image token details.</summary>
    public JsonElement ProviderMetadata { get; }

    /// <summary>Timestamp recorded for the response.</summary>
    public DateTimeOffset Timestamp { get; }

    /// <summary>Model id used for the call.</summary>
    public string ModelId { get; }

    /// <summary>HTTP response headers.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }
}

/// <summary>OpenAI image generation and edit model.</summary>
public sealed class OpenAIImageModel : IImageModel, IImageCallOptionsModel
{
    // `data:` URL of a markup image: media type, optional base64 marker, payload.
    private static readonly Regex MarkupDataUrl = new(
        "^data:([^;,]*)(;base64)?,(.*)$",
        RegexOptions.Singleline | RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(5)
    );

    private static readonly string[] s_svgEfforts =
    {
        "none",
        "minimal",
        "low",
        "medium",
        "high",
        "xhigh",
        "max",
    };

    private readonly OpenAICompatibleProvider _provider;
    private readonly string _providerId;
    private readonly Func<string, Uri> _url;
    private readonly Func<
        IReadOnlyDictionary<string, string?>?,
        CancellationToken,
        Task<Dictionary<string, string?>>
    > _headers;
    private readonly Func<DateTimeOffset>? _clock;

    /// <summary>Creates an image model.</summary>
    public OpenAIImageModel(
        OpenAIProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock;
        _providerId = provider.Name + ".image";
        _url = path => ApiKeys.Combine(provider.Options.BaseUrl, path);
        _headers = provider.CreateOpenAIHeadersAsync;
    }

    /// <summary>
    /// Creates an Azure OpenAI image model for a deployment. The provider id is <c>azure.image</c>. Requests use the
    /// Azure routes and headers of <paramref name="provider"/>, and file URLs are downloaded without its credentials.
    /// </summary>
    public OpenAIImageModel(
        AzureOpenAIProvider provider,
        string deploymentId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = deploymentId ?? throw new ArgumentNullException(nameof(deploymentId));
        _clock = clock;
        _providerId = "azure.image";
        _url = path => provider.AzureUri(path, deploymentId);
        _headers = provider.CreateHeadersAsync;
    }

    /// <inheritdoc />
    public string Provider => _providerId;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Maximum images accepted by one call for this model id.</summary>
    public int MaxImagesPerCall => MaxImages(ModelId);

    /// <summary>
    /// True when the model takes input images, false for <c>dall-e-3</c>, null when the model id is unknown. Maps to
    /// <c>fileInput</c> of the image capabilities in <c>openai-model-catalog.ts</c>.
    /// </summary>
    public bool? SupportsFileInputs => EditingSupport(ModelId);

    /// <summary>
    /// True when the model takes a mask, false for <c>dall-e-3</c>, null when the model id is unknown. Maps to <c>maskInput</c>
    /// of the image capabilities in <c>openai-model-catalog.ts</c>.
    /// </summary>
    public bool? SupportsMaskInputs => EditingSupport(ModelId);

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

    /// <summary>Maximum images for <paramref name="modelId"/>.</summary>
    public static int MaxImages(string modelId)
    {
        if (modelId == "dall-e-2")
        {
            return 10;
        }

        if (
            modelId.StartsWith("gpt-image-", StringComparison.Ordinal)
            || modelId.StartsWith("chatgpt-image-", StringComparison.Ordinal)
        )
        {
            return 10;
        }

        if (modelId == "dall-e-3")
        {
            return 1;
        }

        return 1;
    }

    /// <summary>True when the model rejects an explicit <c>response_format</c>.</summary>
    public static bool OmitsResponseFormat(string modelId)
    {
        return modelId.StartsWith("gpt-image-", StringComparison.Ordinal)
            || modelId.StartsWith("chatgpt-image-", StringComparison.Ordinal);
    }

    /// <inheritdoc />
    public async Task<ImageGenerationResult> DoGenerateAsync(
        ImageCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var result = await GenerateAsync(
                new OpenAIImageCall(options.Prompt)
                {
                    Count = options.Count,
                    Size = options.Size,
                    AspectRatio = options.AspectRatio,
                    Seed = options.Seed,
                    ProviderOptions = Vercel.AI.Operations.OperationJson.ToDictionary(
                        OpenAIProviderOptions(options.ProviderOptions)
                    ),
                    Files = options.Files?.Select(ToOpenAIFile).ToList(),
                    Mask = options.Mask == null ? null : ToOpenAIFile(options.Mask),
                    Headers = options.Headers,
                },
                cancellationToken
            )
            .ConfigureAwait(false);
        var usage =
            result.InputTokens == null && result.OutputTokens == null && result.TotalTokens == null
                ? null
                : new LanguageModelUsage(
                    result.InputTokens,
                    result.OutputTokens,
                    result.TotalTokens
                );
        return new ImageGenerationResult(
            result.Images,
            result.Warnings.Select(warning => warning.ToCallWarning()).ToList(),
            new ImageResponseInfo(result.Timestamp, result.ModelId, result.Headers),
            usage,
            result.ProviderMetadata
        );
    }

    private static bool? EditingSupport(string modelId)
    {
        return modelId switch
        {
            "dall-e-2"
            or "gpt-image-1"
            or "gpt-image-1-mini"
            or "gpt-image-1.5"
            or "gpt-image-2"
            or "gpt-image-2.6-flare"
            or "gpt-image-2.6-sunburst"
            or "gpt-image-2.5-flare"
            or "gpt-image-2.5-flare-2026-09-08"
            or "gpt-image-2.5-sunburst"
            or "gpt-image-2.5-sunburst-2026-09-08"
            or "chatgpt-image-latest" => true,
            "dall-e-3" => false,
            _ => null,
        };
    }

    // Maps to the z.number().int().min().max() bounds of openaiImageModelGenerationOptionsShape.
    private static void ValidateRange(int? value, string name, int min, int max)
    {
        if (value is { } number && (number < min || number > max))
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions.openai." + name,
                number,
                name + " must be between " + min + " and " + max + "."
            );
        }
    }

    // Maps to the `svg` object of baseImageModelOptionsObject: model is a non-empty string, effort one of the listed values.
    private static SvgOptions? ReadSvgOptions(JsonElement? openai)
    {
        if (openai is not { } options || !options.TryGetProperty("svg", out var svg))
        {
            return null;
        }

        if (svg.ValueKind != JsonValueKind.Object)
        {
            throw SvgTypeError("svg", svg, "an object");
        }

        string? model = null;
        if (svg.TryGetProperty("model", out var modelElement))
        {
            if (modelElement.ValueKind != JsonValueKind.String)
            {
                throw SvgTypeError("svg.model", modelElement, "a string");
            }

            model = modelElement.GetStringValue();
        }

        if (model is { Length: 0 })
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions.openai.svg.model",
                model,
                "svg.model must not be empty."
            );
        }

        string? effort = null;
        if (svg.TryGetProperty("reasoning", out var reasoning))
        {
            if (reasoning.ValueKind != JsonValueKind.Object)
            {
                throw SvgTypeError("svg.reasoning", reasoning, "an object");
            }

            if (reasoning.TryGetProperty("effort", out var effortElement))
            {
                if (effortElement.ValueKind != JsonValueKind.String)
                {
                    throw SvgTypeError("svg.reasoning.effort", effortElement, "a string");
                }

                effort = effortElement.GetStringValue();
            }

            if (effort != null && Array.IndexOf(s_svgEfforts, effort) < 0)
            {
                throw new Operations.InvalidArgumentException(
                    "providerOptions.openai.svg.reasoning.effort",
                    effort,
                    "svg.reasoning.effort must be one of: " + string.Join(", ", s_svgEfforts) + "."
                );
            }
        }

        return model == null && effort == null ? null : new SvgOptions(model, effort);
    }

    private static Operations.InvalidArgumentException SvgTypeError(
        string name,
        JsonElement value,
        string expected
    ) =>
        new(
            "providerOptions.openai." + name,
            value.GetRawText(),
            name + " must be " + expected + "."
        );

    // OpenAI returns one SVG per request, so n > 1 is rejected before a request is sent.
    private static void ValidateSvgCount(string? outputFormat, int count)
    {
        if (outputFormat == "svg" && count > 1)
        {
            throw new Operations.InvalidArgumentException(
                "n",
                count,
                "OpenAI SVG output only supports `n: 1` per request. Set `maxImagesPerCall: 1` in `generateImage` to generate multiple SVGs."
            );
        }
    }

    // Maps to getImageMediaType.
    private static string? GetImageMediaType(string? outputFormat)
    {
        return outputFormat switch
        {
            "png" => "image/png",
            "jpeg" => "image/jpeg",
            "webp" => "image/webp",
            "gif" => "image/gif",
            "svg" => "image/svg+xml",
            _ => null,
        };
    }

    // Maps to z.string().max(128) of safetyIdentifier.
    private static void ValidateSafetyIdentifier(string? safetyIdentifier)
    {
        if (safetyIdentifier is { Length: > 128 })
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions.openai.safetyIdentifier",
                safetyIdentifier,
                "safetyIdentifier must be at most 128 characters."
            );
        }
    }

    private static JsonElement? OpenAIProviderOptions(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        return providerOptions != null && providerOptions.TryGetValue("openai", out var openai)
            ? openai
            : null;
    }

    private static OpenAIImageFile ToOpenAIFile(Operations.ImageModelFile file)
    {
        if (file.Type == "url")
        {
            return OpenAIImageFile.FromUrl(
                file.Url ?? throw new AiSdkException("A URL image needs a url.")
            );
        }

        return new OpenAIImageFile(
            file.Data ?? throw new AiSdkException("OpenAI image edits need image data."),
            file.MediaType ?? "image/png",
            file.FileName
        );
    }

    /// <summary>Generates or edits images.</summary>
    public async Task<OpenAIImageGeneration> GenerateAsync(
        OpenAIImageCall call,
        CancellationToken cancellationToken
    )
    {
        var warnings = new List<OpenAICallWarning>();
        if (call.AspectRatio != null)
        {
            warnings.Add(
                new OpenAICallWarning(
                    "unsupported",
                    "aspectRatio",
                    "This model does not support aspect ratio. Use `size` instead."
                )
            );
        }

        if (call.Seed != null)
        {
            warnings.Add(new OpenAICallWarning("unsupported", "seed", null));
        }

        var timestamp = OpenAIClock.Now(_clock);
        if (call.Files is { Count: > 0 })
        {
            return await EditAsync(call, warnings, timestamp, cancellationToken)
                .ConfigureAwait(false);
        }

        var openai = OpenAIJson.OpenAIObject(call.ProviderOptionsElement);
        ValidateRange(OpenAIJson.Int(openai, "frameCount"), "frameCount", 2, 64);
        ValidateRange(OpenAIJson.Int(openai, "frameDurationMs"), "frameDurationMs", 20, 2000);
        ValidateSafetyIdentifier(OpenAIJson.String(openai, "safetyIdentifier"));
        var svg = ReadSvgOptions(openai);
        ValidateSvgCount(OpenAIJson.String(openai, "outputFormat"), call.Count);
        var body = new JsonObject
        {
            ["model"] = ModelId,
            ["prompt"] = call.Prompt,
            ["n"] = call.Count,
        };
        if (call.Size != null)
        {
            body["size"] = call.Size;
        }

        Copy(body, "quality", OpenAIJson.String(openai, "quality"));
        Copy(body, "style", OpenAIJson.String(openai, "style"));
        Copy(body, "background", OpenAIJson.String(openai, "background"));
        Copy(body, "moderation", OpenAIJson.String(openai, "moderation"));
        Copy(body, "output_format", OpenAIJson.String(openai, "outputFormat"));
        if (OpenAIJson.Int(openai, "outputCompression") is { } compression)
        {
            body["output_compression"] = compression;
        }

        Copy(body, "complexity", OpenAIJson.String(openai, "complexity"));
        if (svg != null)
        {
            var svgBody = new JsonObject();
            Copy(svgBody, "model", svg.Model);
            if (svg.Effort != null)
            {
                svgBody["reasoning"] = new JsonObject { ["effort"] = svg.Effort };
            }

            body["svg"] = svgBody;
        }

        if (OpenAIJson.Int(openai, "frameCount") is { } frameCount)
        {
            body["frame_count"] = frameCount;
        }

        if (OpenAIJson.Int(openai, "frameDurationMs") is { } frameDurationMs)
        {
            body["frame_duration_ms"] = frameDurationMs;
        }

        Copy(body, "user", OpenAIJson.String(openai, "user"));
        Copy(body, "safety_identifier", OpenAIJson.String(openai, "safetyIdentifier"));
        if (!OmitsResponseFormat(ModelId))
        {
            body["response_format"] = "b64_json";
        }

        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                _url("images/generations"),
                body.StringifyJson(),
                await _headers(call.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        using var document = JsonStrings.ParseDocument(
            string.IsNullOrWhiteSpace(response.Body) ? "{}" : response.Body
        );
        return Read(
            document.RootElement,
            OpenAIJson.String(openai, "outputFormat"),
            warnings,
            timestamp,
            response.Headers
        );
    }

    private async Task<OpenAIImageGeneration> EditAsync(
        OpenAIImageCall call,
        List<OpenAICallWarning> warnings,
        DateTimeOffset timestamp,
        CancellationToken cancellationToken
    )
    {
        var openai = OpenAIJson.OpenAIObject(call.ProviderOptionsElement);
        ValidateSafetyIdentifier(OpenAIJson.String(openai, "safetyIdentifier"));
        var outputFormat = OpenAIJson.String(openai, "outputFormat");
        if (outputFormat == "gif")
        {
            // The edit options accept png, jpeg and webp only. GIF output is generation only.
            throw new Operations.InvalidArgumentException(
                "providerOptions.openai.outputFormat",
                outputFormat,
                "`gif` output is only supported for image generation, not edits."
            );
        }

        var svg = ReadSvgOptions(openai);
        ValidateSvgCount(outputFormat, call.Count);
        var markup = OpenAIJson.String(openai, "markup");
        if (call.Mask != null && markup != null)
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions.openai.markup",
                markup,
                "`markup` cannot be combined with `mask`."
            );
        }

        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(ModelId), "model");
        content.Add(new StringContent(call.Prompt), "prompt");
        content.Add(
            new StringContent(
                call.Count.ToString(System.Globalization.CultureInfo.InvariantCulture)
            ),
            "n"
        );
        if (call.Size != null)
        {
            content.Add(new StringContent(call.Size), "size");
        }

        Add(content, "quality", OpenAIJson.String(openai, "quality"));
        Add(content, "background", OpenAIJson.String(openai, "background"));
        Add(content, "output_format", OpenAIJson.String(openai, "outputFormat"));
        Add(
            content,
            "output_compression",
            OpenAIJson
                .Int(openai, "outputCompression")
                ?.ToString(System.Globalization.CultureInfo.InvariantCulture)
        );
        Add(content, "complexity", OpenAIJson.String(openai, "complexity"));
        Add(content, "svg[model]", svg?.Model);
        Add(content, "svg[reasoning][effort]", svg?.Effort);
        Add(content, "input_fidelity", OpenAIJson.String(openai, "inputFidelity"));
        Add(content, "moderation", OpenAIJson.String(openai, "moderation"));
        Add(content, "user", OpenAIJson.String(openai, "user"));
        Add(content, "safety_identifier", OpenAIJson.String(openai, "safetyIdentifier"));

        // Several source images are sent as an image[] array.
        var imageField = call.Files!.Count > 1 ? "image[]" : "image";
        var images = await Task.WhenAll(
                call.Files!.Select(file => ResolveFileAsync(file, "image.png", cancellationToken))
            )
            .ConfigureAwait(false);
        foreach (var image in images)
        {
            content.Add(ToContent(image), imageField, image.FileName);
        }

        if (call.Mask != null)
        {
            var mask = await ResolveFileAsync(call.Mask, "mask.png", cancellationToken)
                .ConfigureAwait(false);
            content.Add(ToContent(mask), "mask", mask.FileName);
        }

        if (markup != null)
        {
            var blob = await MarkupToBlobAsync(markup, cancellationToken).ConfigureAwait(false);
            content.Add(ToContent(blob), "markup", blob.FileName);
        }

        var response = await _provider
            .Http.SendBinaryAsync(
                HttpMethod.Post,
                _url("images/edits"),
                content,
                await _headers(call.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        using var document = OpenAIJson.ParseResponse(
            System.Text.Encoding.UTF8.GetString(response.Body)
        );
        return Read(
            document.RootElement,
            OpenAIJson.String(openai, "outputFormat"),
            warnings,
            timestamp,
            response.Headers
        );
    }

    private static ByteArrayContent ToContent(ImageBlob blob)
    {
        var bytes = new ByteArrayContent(blob.Data);
        bytes.Headers.ContentType = System.Net.Http.Headers.MediaTypeHeaderValue.TryParse(
            blob.MediaType,
            out var type
        )
            ? type
            : new System.Net.Http.Headers.MediaTypeHeaderValue("application/octet-stream");
        return bytes;
    }

    private async Task<ImageBlob> ResolveFileAsync(
        OpenAIImageFile file,
        string defaultName,
        CancellationToken cancellationToken
    )
    {
        if (file.Url == null)
        {
            return new ImageBlob(file.Data!, file.MediaType, file.FileName ?? defaultName);
        }

        return await DownloadBlobAsync(file.Url, defaultName, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>
    /// Maps to <c>markupToBlob</c>: a base64 <c>data:</c> URL is decoded, any other value is downloaded.
    /// </summary>
    private async Task<ImageBlob> MarkupToBlobAsync(
        string markup,
        CancellationToken cancellationToken
    )
    {
        var dataUrl = MarkupDataUrl.Match(markup);
        if (!dataUrl.Success)
        {
            return await DownloadBlobAsync(markup, "markup.png", cancellationToken)
                .ConfigureAwait(false);
        }

        if (!dataUrl.Groups[2].Success)
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions.openai.markup",
                markup,
                "`markup` data URLs must be base64 encoded."
            );
        }

        var mediaType = dataUrl.Groups[1].Value.Length == 0 ? "image/png" : dataUrl.Groups[1].Value;
        byte[] decoded;
        try
        {
            decoded = Convert.FromBase64String(dataUrl.Groups[3].Value);
        }
        catch (FormatException)
        {
            throw new Operations.InvalidArgumentException(
                "providerOptions.openai.markup",
                markup,
                "`markup` data URLs must contain valid base64."
            );
        }

        return new ImageBlob(decoded, mediaType, "markup.png");
    }

    /// <summary>
    /// Maps to <c>downloadBlob</c> with <c>downloadFetch</c>: the URL is untrusted, so the request carries only the user agent,
    /// never the provider credentials, and every redirect hop is validated before it is requested.
    /// </summary>
    private async Task<ImageBlob> DownloadBlobAsync(
        string url,
        string defaultName,
        CancellationToken cancellationToken
    )
    {
        var (data, mediaType) = await ImageFileDownload
            .DownloadBlobAsync(
                _provider,
                await _headers(null, cancellationToken).ConfigureAwait(false),
                url,
                cancellationToken
            )
            .ConfigureAwait(false);
        return new ImageBlob(data, mediaType, defaultName);
    }

    private OpenAIImageGeneration Read(
        JsonElement root,
        string? requestedOutputFormat,
        IReadOnlyList<OpenAICallWarning> warnings,
        DateTimeOffset timestamp,
        IReadOnlyDictionary<string, string> headers
    )
    {
        var images = new List<GeneratedImage>();
        var resolvedMediaType = GetImageMediaType(
            root.TryGetProperty("output_format", out var format)
            && format.ValueKind == JsonValueKind.String
                ? format.GetStringValue()
            : requestedOutputFormat == "svg" ? "svg"
            : null
        );
        var metadataImages = new JsonArray();
        var count =
            root.TryGetProperty("data", out var data) && data.ValueKind == JsonValueKind.Array
                ? data.GetArrayLength()
                : 0;
        int? imageTokens = Nested(root, "image_tokens");
        int? textTokens = Nested(root, "text_tokens");
        if (data.ValueKind == JsonValueKind.Array)
        {
            var index = 0;
            foreach (var item in data.EnumerateArray())
            {
                if (
                    item.TryGetProperty("b64_json", out var b64)
                    && b64.ValueKind == JsonValueKind.String
                )
                {
                    images.Add(
                        new GeneratedImage(
                            resolvedMediaType,
                            Convert.FromBase64String(b64.GetStringValue() ?? string.Empty),
                            null
                        )
                    );
                }
                else if (
                    item.TryGetProperty("url", out var url)
                    && url.ValueKind == JsonValueKind.String
                )
                {
                    images.Add(new GeneratedImage(resolvedMediaType, null, url.GetStringValue()));
                }

                var entry = new JsonObject();
                if (
                    item.TryGetProperty("revised_prompt", out var revised)
                    && revised.ValueKind == JsonValueKind.String
                )
                {
                    entry["revisedPrompt"] = revised.GetStringValue();
                }

                if (
                    root.TryGetProperty("created", out var created)
                    && created.TryGetInt64(out var createdSeconds)
                )
                {
                    entry["created"] = createdSeconds;
                }

                CopyString(root, "size", entry, "size");
                CopyString(root, "quality", entry, "quality");
                CopyString(root, "background", entry, "background");
                CopyString(root, "output_format", entry, "outputFormat");
                AddSvgUsage(root, entry);

                if (imageTokens != null)
                {
                    entry["imageTokens"] = Share(imageTokens.Value, index, count);
                }

                if (textTokens != null)
                {
                    entry["textTokens"] = Share(textTokens.Value, index, count);
                }

                metadataImages.Add(entry);
                index++;
            }
        }

        int? input = Token(root, "input_tokens");
        int? output = Token(root, "output_tokens");
        int? total = Token(root, "total_tokens");
        return new OpenAIImageGeneration(
            images,
            warnings,
            input,
            output,
            total,
            OpenAIJson.ProviderMetadata(new JsonObject { ["images"] = metadataImages }),
            timestamp,
            ModelId,
            headers
        );
    }

    // Maps to mapSvgUsage: `svg_usage` of the response becomes `svgUsage`, keeping only the fields that are present.
    private static void AddSvgUsage(JsonElement root, JsonObject entry)
    {
        if (
            !root.TryGetProperty("svg_usage", out var svgUsage)
            || svgUsage.ValueKind != JsonValueKind.Object
        )
        {
            return;
        }

        var usage = new JsonObject();
        CopyString(svgUsage, "model", usage, "model");
        CopyNumber(svgUsage, "input_tokens", usage, "inputTokens");
        CopyNumber(svgUsage, "output_tokens", usage, "outputTokens");
        CopyNumber(svgUsage, "reasoning_tokens", usage, "reasoningTokens");
        CopyNumber(svgUsage, "total_tokens", usage, "totalTokens");
        entry["svgUsage"] = usage;
    }

    private static void CopyNumber(
        JsonElement source,
        string sourceName,
        JsonObject target,
        string targetName
    )
    {
        if (
            source.TryGetProperty(sourceName, out var value)
            && value.ValueKind == JsonValueKind.Number
        )
        {
            target[targetName] = value.ToNode();
        }
    }

    private static void CopyString(
        JsonElement source,
        string sourceName,
        JsonObject target,
        string targetName
    )
    {
        if (
            source.TryGetProperty(sourceName, out var value)
            && value.ValueKind == JsonValueKind.String
        )
        {
            target[targetName] = value.GetStringValue();
        }
    }

    private static int Share(int total, int index, int count)
    {
        if (count <= 0)
        {
            return total;
        }

        var baseCount = total / count;
        var remainder = total - (baseCount * (count - 1));
        return index == count - 1 ? remainder : baseCount;
    }

    private static int? Token(JsonElement root, string name)
    {
        if (!root.TryGetProperty("usage", out var usage) || usage.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        return usage.TryGetProperty(name, out var value) && value.TryGetInt32(out var number)
            ? number
            : null;
    }

    private static int? Nested(JsonElement root, string name)
    {
        if (
            !root.TryGetProperty("usage", out var usage)
            || !usage.TryGetProperty("input_tokens_details", out var details)
        )
        {
            return null;
        }

        return
            details.ValueKind == JsonValueKind.Object
            && details.TryGetProperty(name, out var value)
            && value.TryGetInt32(out var number)
            ? number
            : null;
    }

    private static void Copy(JsonObject body, string name, string? value)
    {
        if (value != null)
        {
            body[name] = value;
        }
    }

    private static void Add(MultipartFormDataContent content, string name, string? value)
    {
        if (value != null)
        {
            content.Add(new StringContent(value), name);
        }
    }

    private sealed record SvgOptions(string? Model, string? Effort);

    private sealed record ImageBlob(byte[] Data, string MediaType, string FileName);
}
