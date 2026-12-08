// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.GenerateText;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using static Vercel.AI.Topaz.TopazApi;
using ProviderGeneratedImage = Vercel.AI.Provider.GeneratedImage;

namespace Vercel.AI.Topaz;

/// <summary>
/// Topaz image model. It enhances an image the caller supplies, so <c>files</c> is required and exactly one image is
/// processed per call. It submits multipart form data to <c>/image/v1/enhance-gen/async</c>, polls the process status,
/// then downloads the resulting image.
/// </summary>
public sealed class TopazImageModel : IImageModel, IImageCaller
{
    private const int DefaultPollIntervalMillis = 2000;
    private const int DefaultPollTimeoutMillis = 600000;

    private static readonly Dictionary<string, string> ApiModelIds = new Dictionary<string, string>(
        StringComparer.Ordinal
    )
    {
        { "wonder-3.5", "Wonder 3.5" },
    };

    private readonly TopazProvider _provider;
    private readonly Func<DateTimeOffset> _clock;

    /// <summary>Creates a model. <paramref name="clock"/> sets the response timestamp.</summary>
    public TopazImageModel(
        TopazProvider provider,
        string modelId,
        Func<DateTimeOffset>? clock = null
    )
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _clock = clock ?? (() => DateTimeOffset.UtcNow);
    }

    /// <summary>
    /// Maps an AI SDK image model id onto the Topaz API model name sent in the <c>model</c> form field.
    /// Unknown ids are forwarded unchanged, so a raw Topaz name such as <c>Wonder 3.5</c> also works.
    /// </summary>
    /// <param name="modelId">The AI SDK model id.</param>
    public static string ResolveTopazImageApiModelId(string modelId)
    {
        return ResolveApiModelId(modelId);
    }

    /// <summary>Called each time the provider options are parsed. Tests count the calls.</summary>
    internal Action? OnProviderOptionsParsed { get; set; }

    /// <summary>
    /// Serializes the model id and config for a workflow boundary. Maps to <c>[WORKFLOW_SERIALIZE]</c>.
    /// Like upstream, the config carries the resolved request headers, including the <c>X-API-Key</c> API key.
    /// An asynchronous API key cannot cross the boundary and throws.
    /// </summary>
    public SerializedModelOptions Serialize()
    {
        var headers = new Dictionary<string, object?>();
        foreach (var pair in _provider.CreateHeadersForSerialization())
        {
            // The provider adds the user agent to every request, so it is not part of the config.
            if (
                pair.Value != null
                && !pair.Key.Equals("User-Agent", StringComparison.OrdinalIgnoreCase)
            )
            {
                headers[pair.Key] = pair.Value;
            }
        }

        var config = new Dictionary<string, object?>
        {
            ["provider"] = Provider,
            ["baseURL"] = _provider.Options.BaseUrl,
            ["headers"] = headers,
        };
        if (_provider.PollIntervalMillis is { } interval)
        {
            config["pollIntervalMillis"] = interval;
        }

        if (_provider.PollTimeoutMillis is { } timeout)
        {
            config["pollTimeoutMillis"] = timeout;
        }

        return ModelOptionsSerialization.SerializeModelOptions(ModelId, config);
    }

    /// <summary>Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>.</summary>
    /// <param name="serialized">The serialized model id and config.</param>
    /// <param name="apiKey">API key. Overrides the serialized <c>X-API-Key</c> header. Defaults to the header, then the <c>TOPAZ_API_KEY</c> environment variable.</param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static TopazImageModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        if (serialized is null)
        {
            throw new ArgumentNullException(nameof(serialized));
        }

        var options = new OpenAICompatibleOptions
        {
            ApiKey = apiKey is null ? null : Resolvable<string>.From(apiKey),
        };
        var baseUrl = ConfigString(serialized.Config, "baseURL");
        if (!string.IsNullOrEmpty(baseUrl))
        {
            options.BaseUrl = baseUrl;
        }

        if (serialized.Config.TryGetValue("headers", out var headers))
        {
            if (headers is JsonElement { ValueKind: JsonValueKind.Object } json)
            {
                foreach (var property in json.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        RestoreHeader(options, property.Name, property.Value.GetString()!);
                    }
                }
            }
            else if (headers is System.Collections.IDictionary map)
            {
                foreach (System.Collections.DictionaryEntry entry in map)
                {
                    if (entry.Value is string value)
                    {
                        RestoreHeader(options, (string)entry.Key, value);
                    }
                }
            }
        }

        if (apiKey is not null)
        {
            options.ApiKey = Resolvable<string>.From(apiKey);
        }

        var provider = TopazProvider.Create(
            options,
            handler,
            ConfigInt(serialized.Config, "pollIntervalMillis"),
            ConfigInt(serialized.Config, "pollTimeoutMillis")
        );
        return new TopazImageModel(provider, serialized.ModelId);
    }

    private static void RestoreHeader(OpenAICompatibleOptions options, string name, string value)
    {
        if (name.Equals("X-API-Key", StringComparison.OrdinalIgnoreCase))
        {
            options.ApiKey = Resolvable<string>.From(value);
        }
        else
        {
            options.Headers[name] = value;
        }
    }

    private static string? ConfigString(IReadOnlyDictionary<string, object?> config, string key)
    {
        return config.TryGetValue(key, out var value)
            ? value is JsonElement { ValueKind: JsonValueKind.String } element
                ? element.GetString()
                : value as string
            : null;
    }

    private static int? ConfigInt(IReadOnlyDictionary<string, object?> config, string key)
    {
        if (!config.TryGetValue(key, out var value))
        {
            return null;
        }

        return value switch
        {
            JsonElement { ValueKind: JsonValueKind.Number } element => element.GetInt32(),
            int number => number,
            long number => checked((int)number),
            _ => null,
        };
    }

    /// <inheritdoc />
    public string Provider => "topaz.image";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>Specification version. Always <c>V4</c>.</summary>
    public string SpecificationVersion => "V4";

    /// <summary>Topaz enhances one image per call.</summary>
    public int? MaxImagesPerCall => 1;

    /// <summary>True when the model takes input images. Topaz enhances a caller-supplied image.</summary>
    public bool? SupportsFileInputs => true;

    /// <summary>False. Topaz does not support masks.</summary>
    public bool? SupportsMaskInputs => false;

    private string ApiModelId => ResolveApiModelId(ModelId);

    private static string ResolveApiModelId(string modelId)
    {
        return ApiModelIds.TryGetValue(modelId, out var apiModelId) ? apiModelId : modelId;
    }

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
    public async Task<ImageGenerationResult> DoGenerateAsync(
        ImageCallOptions options,
        CancellationToken cancellationToken
    )
    {
        options = options ?? throw new ArgumentNullException(nameof(options));
        var result = await DoGenerateAsync(
                options.ToModelCall(cancellationToken),
                cancellationToken
            )
            .ConfigureAwait(false);
        var data = (byte[])result.Images[0]!;
        var info = new ImageResponseInfo(
            new DateTimeOffset(result.Response.Timestamp ?? DateTime.UtcNow),
            result.Response.ModelId,
            result.Response.Headers
        );
        return new ImageGenerationResult(
            new[]
            {
                new ProviderGeneratedImage(
                    MediaTypes.DetectMediaType(data, "image") ?? "image/png",
                    data,
                    null
                ),
            },
            result.Warnings.Select(warning => warning.ToCallWarning()).ToList(),
            info,
            providerMetadata: result.ProviderMetadata
        );
    }

    /// <inheritdoc />
    public async Task<ImageModelResult> DoGenerateAsync(
        ImageModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var warnings = new List<OperationWarning>();
        AddUnsupportedWarnings(call, warnings);
        var options = TopazImageModelOptions.Parse(call.ProviderOptions);
        OnProviderOptionsParsed?.Invoke();

        var timestamp = _clock();
        var headers = (
            await _provider
                .CreateHeadersAsync(
                    call.Headers.ToDictionary(pair => pair.Key, pair => (string?)pair.Value),
                    cancellationToken
                )
                .ConfigureAwait(false)
        );
        var baseUrl = _provider.Options.BaseUrl.TrimEnd('/');

        string processId;
        using (var formData = BuildFormData(call, options, warnings))
        {
            var submitUrl = baseUrl + "/image/v1/enhance-gen/async";
            ProviderExchangeResult submitted;
            try
            {
                submitted = await ProviderExchange
                    .SendAsync(
                        _provider.HttpClient,
                        HttpMethod.Post,
                        new Uri(submitUrl),
                        formData,
                        headers,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (ApiException exception)
            {
                throw Failed(exception, submitUrl);
            }

            processId = ParseSubmit(submitted.Body);
        }

        TopazStatus status;
        try
        {
            status = await WaitForCompletionAsync(
                    processId,
                    baseUrl,
                    headers,
                    options,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // Topaz charges on completion, so a job nobody will download should not be left running after the caller aborts.
            await CancelQuietlyAsync(processId, baseUrl, headers).ConfigureAwait(false);
            throw;
        }

        var image = await DownloadAsync(processId, baseUrl, headers, cancellationToken)
            .ConfigureAwait(false);

        var entry = new JsonObject { ["processId"] = processId };
        AddNumber(entry, "credits", status.Credits);
        if (status.Width != null)
        {
            entry["width"] = status.Width.Value;
        }

        if (status.Height != null)
        {
            entry["height"] = status.Height.Value;
        }

        if (status.Format != null)
        {
            entry["format"] = status.Format;
        }

        var providerMetadata = new JsonObject
        {
            ["topaz"] = new JsonObject { ["images"] = new JsonArray(entry) },
        };
        return new ImageModelResult(
            new object?[] { image.Bytes },
            warnings,
            providerMetadata: OperationJson.Parse(providerMetadata.ToJsonString()),
            response: new ProviderResponse(
                image.Headers,
                timestamp: timestamp.UtcDateTime,
                modelId: ModelId
            )
        );
    }

    private static void AddUnsupportedWarnings(ImageModelCall call, List<OperationWarning> warnings)
    {
        if (!string.IsNullOrEmpty(call.Prompt))
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "prompt",
                    "Topaz image models enhance an existing image and do not take a text prompt. "
                        + "The prompt was ignored."
                )
            );
        }

        if (call.AspectRatio != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "aspectRatio",
                    "Topaz image models do not support aspectRatio. Use `size`, or the "
                        + "`outputWidth` / `outputHeight` provider options, to set output dimensions."
                )
            );
        }

        if (call.Seed != null)
        {
            warnings.Add(
                OperationWarning.Unsupported("seed", "Topaz image models do not support seed.")
            );
        }

        if (call.Mask != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "mask",
                    "Topaz image models do not support masks. The mask was ignored."
                )
            );
        }

        if (call.N > 1)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "n",
                    "Topaz image models enhance one image per call. Only 1 image will be returned."
                )
            );
        }
    }

    private MultipartFormDataContent BuildFormData(
        ImageModelCall call,
        TopazImageModelOptions options,
        List<OperationWarning> warnings
    )
    {
        var file = call.Files != null && call.Files.Count > 0 ? call.Files[0] : null;

        if (file == null)
        {
            throw new InvalidArgumentException(
                "files",
                null,
                "Topaz image models enhance an existing image. Pass the input image via "
                    + "`prompt.images`."
            );
        }

        if (call.Files != null && call.Files.Count > 1)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "files",
                    "Topaz image models enhance one image per call. Only the first file was used."
                )
            );
        }

        var formData = new MultipartFormDataContent();
        try
        {
#if NET
            // The WHATWG FormData encoder upstream uses writes names as UTF-8; the default is Latin-1.
            formData.HeaderEncodingSelector = static (_, _) => System.Text.Encoding.UTF8;
#endif
            AppendString(formData, "model", ApiModelId);

            if (file.Type == "url")
            {
                // Topaz fetches the source itself when given a URL, so the bytes never need to pass through the SDK.
                AppendString(formData, "source_url", file.Url ?? string.Empty);
            }
            else
            {
                var extension = ProviderValues.MediaTypeToExtension(file.MediaType ?? string.Empty);
                if (string.IsNullOrEmpty(extension))
                {
                    extension = "png";
                }

                var content = new ByteArrayContent(file.Data ?? Array.Empty<byte>());
                if (
                    !string.IsNullOrEmpty(file.MediaType)
                    && MediaTypeHeaderValue.TryParse(file.MediaType, out var mediaType)
                )
                {
                    content.Headers.ContentType = mediaType;
                }

                formData.Add(content, "image", "image." + extension);
            }

            var (width, height) = ParseSize(call.Size);

            AppendIfDefined(formData, "output_width", options.OutputWidth ?? width);
            AppendIfDefined(formData, "output_height", options.OutputHeight ?? height);
            AppendIfDefined(formData, "output_format", options.OutputFormat);
            AppendIfDefined(formData, "crop_to_fill", options.CropToFill);
            AppendIfDefined(formData, "webhook_url", options.WebhookUrl);

            // Model-specific settings use camelCase, unlike the request schema fields above.
            AppendIfDefined(formData, "enhancementStrength", options.EnhancementStrength);
            AppendIfDefined(formData, "grain", options.Grain);
            AppendIfDefined(formData, "grainDensity", options.GrainDensity);
            AppendIfDefined(formData, "grainModel", options.GrainModel);
            AppendIfDefined(formData, "grainSize", options.GrainSize);
            AppendIfDefined(formData, "grainStrength", options.GrainStrength);
            AppendIfDefined(formData, "inputWidth", options.InputWidth);
            AppendIfDefined(formData, "inputHeight", options.InputHeight);

            return formData;
        }
        catch
        {
            formData.Dispose();
            throw;
        }
    }

    private async Task<TopazStatus> WaitForCompletionAsync(
        string processId,
        string baseUrl,
        IReadOnlyDictionary<string, string?> headers,
        TopazImageModelOptions options,
        CancellationToken cancellationToken
    )
    {
        var pollIntervalMillis = options.PollIntervalMillis
            ?? _provider.PollIntervalMillis
            ?? DefaultPollIntervalMillis;
        var pollTimeoutMillis = options.PollTimeoutMillis
            ?? _provider.PollTimeoutMillis
            ?? DefaultPollTimeoutMillis;
        var deadline = DateTimeOffset.UtcNow.AddMilliseconds(pollTimeoutMillis);

        while (true)
        {
            // Built from the configured base URL, not from response data.
            var statusUrl = baseUrl + "/image/v1/status/" + processId;
            ProviderExchangeResult response;
            try
            {
                response = await ProviderExchange
                    .SendAsync(
                        _provider.HttpClient,
                        HttpMethod.Get,
                        new Uri(statusUrl),
                        null,
                        headers,
                        cancellationToken
                    )
                    .ConfigureAwait(false);
            }
            catch (ApiException exception)
            {
                throw Failed(exception, statusUrl);
            }

            var status = ParseStatus(response.Body, out var statusText);
            if (statusText == "Completed")
            {
                return status;
            }

            if (statusText == "Failed" || statusText == "Cancelled")
            {
                throw new AiSdkException(
                    "Topaz image enhancement "
                        + statusText.ToLowerInvariant()
                        + " for process "
                        + processId
                        + "."
                );
            }

            if (DateTimeOffset.UtcNow.AddMilliseconds(pollIntervalMillis) > deadline)
            {
                await CancelQuietlyAsync(processId, baseUrl, headers).ConfigureAwait(false);
                throw new AiSdkException(
                    "Topaz image enhancement did not finish within "
                        + pollTimeoutMillis.ToString(CultureInfo.InvariantCulture)
                        + "ms (process "
                        + processId
                        + ", last status "
                        + (statusText ?? "unknown")
                        + "). Increase the `pollTimeoutMillis` provider option if the job needs longer."
                );
            }

            await Task.Delay(pollIntervalMillis, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task<ProviderExchangeResult> DownloadAsync(
        string processId,
        string baseUrl,
        IReadOnlyDictionary<string, string?> headers,
        CancellationToken cancellationToken
    )
    {
        // Built from the configured base URL, not from response data.
        var downloadInfoUrl = baseUrl + "/image/v1/download/" + processId;
        ProviderExchangeResult info;
        try
        {
            info = await ProviderExchange
                .SendAsync(
                    _provider.HttpClient,
                    HttpMethod.Get,
                    new Uri(downloadInfoUrl),
                    null,
                    headers,
                    cancellationToken
                )
                .ConfigureAwait(false);
        }
        catch (ApiException exception)
        {
            throw Failed(exception, downloadInfoUrl);
        }

        var downloadUrl = ParseDownload(info.Body);
        if (downloadUrl == null)
        {
            throw new InvalidResponseDataException(
                info.Body,
                "Topaz did not return a download URL for process " + processId + "."
            );
        }

        try
        {
            // The download URL comes from the Topaz response body and normally points at object storage, so it is
            // validated and the API key is withheld off-origin.
            return await ProviderExchange
                .GetResponseUrlAsync(
                    _provider.HttpClient,
                    downloadUrl,
                    baseUrl,
                    DownloadUrls.ValidateDownloadUrl,
                    headers,
                    cancellationToken,
                    ProviderExchange.DownloadClient(_provider.Options),
                    ProviderExchange.UserAgentOnly(headers)
                )
                .ConfigureAwait(false);
        }
        catch (ApiException exception)
        {
            throw Failed(exception, downloadUrl);
        }
    }

    private async Task CancelQuietlyAsync(
        string processId,
        string baseUrl,
        IReadOnlyDictionary<string, string?> headers
    )
    {
        try
        {
            // Deliberately not tied to the caller's cancellation token, which may be the reason polling stopped.
            await ProviderExchange
                .SendAsync(
                    _provider.HttpClient,
                    HttpMethod.Delete,
                    new Uri(baseUrl + "/image/v1/cancel/" + processId),
                    null,
                    headers,
                    CancellationToken.None
                )
                .ConfigureAwait(false);
        }
        catch (Exception)
        {
            // Best effort: the original error is more useful to the caller.
        }
    }

    private static string ParseSubmit(string text)
    {
        using var document = Parse(text);
        var root = document.RootElement;
        var processId =
            root.ValueKind == JsonValueKind.Object ? StringProperty(root, "process_id") : null;
        if (string.IsNullOrEmpty(processId))
        {
            throw new InvalidResponseDataException(
                text,
                "Topaz did not return a process_id for the enhance request."
            );
        }

        return processId!;
    }

    private static TopazStatus ParseStatus(string text, out string? statusText)
    {
        using var document = Parse(text);
        var root = document.RootElement;
        var valid =
            root.ValueKind == JsonValueKind.Object
            && NullableString(root, "status")
            && NullableNumber(root, "credits")
            && NullableNumber(root, "output_width")
            && NullableNumber(root, "output_height")
            && NullableString(root, "output_format");
        if (!valid)
        {
            throw new InvalidResponseDataException(text, "Invalid Topaz image status response");
        }

        statusText = StringProperty(root, "status");
        return new TopazStatus(
            NumberProperty(root, "credits"),
            NumberProperty(root, "output_width"),
            NumberProperty(root, "output_height"),
            StringProperty(root, "output_format")
        );
    }

    private static string? ParseDownload(string text)
    {
        using var document = Parse(text);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object || !NullableString(root, "download_url"))
        {
            throw new InvalidResponseDataException(text, "Invalid Topaz image download response");
        }

        var downloadUrl = StringProperty(root, "download_url");
        return string.IsNullOrEmpty(downloadUrl) ? null : downloadUrl;
    }

    private static (int? Width, int? Height) ParseSize(string? size)
    {
        if (string.IsNullOrEmpty(size))
        {
            return (null, null);
        }

        var parts = size!.Split('x');
        int? width = null;
        int? height = null;
        if (
            parts.Length > 0
            && int.TryParse(
                parts[0],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsedWidth
            )
        )
        {
            width = parsedWidth;
        }

        if (
            parts.Length > 1
            && int.TryParse(
                parts[1],
                NumberStyles.Integer,
                CultureInfo.InvariantCulture,
                out var parsedHeight
            )
        )
        {
            height = parsedHeight;
        }

        return (width, height);
    }

    private static void AppendString(MultipartFormDataContent formData, string name, string value)
    {
        var content = new StringContent(value);
        content.Headers.ContentType = null;
        formData.Add(content, name);
    }

    private static void AppendIfDefined(
        MultipartFormDataContent formData,
        string name,
        string? value
    )
    {
        if (value != null)
        {
            AppendString(formData, name, value);
        }
    }

    private static void AppendIfDefined(MultipartFormDataContent formData, string name, int? value)
    {
        if (value != null)
        {
            AppendString(formData, name, value.Value.ToString(CultureInfo.InvariantCulture));
        }
    }

    private static void AppendIfDefined(MultipartFormDataContent formData, string name, bool? value)
    {
        if (value != null)
        {
            AppendString(formData, name, value.Value ? "true" : "false");
        }
    }

    private static void AppendIfDefined(
        MultipartFormDataContent formData,
        string name,
        double? value
    )
    {
        if (value != null)
        {
            AppendString(formData, name, value.Value.ToString("R", CultureInfo.InvariantCulture));
        }
    }

    private static void AddNumber(JsonObject target, string name, JsonElement? value)
    {
        if (value != null)
        {
            target[name] = JsonNode.Parse(value.Value.GetRawText());
        }
    }

    private sealed class TopazStatus
    {
        public TopazStatus(
            JsonElement? credits,
            JsonElement? width,
            JsonElement? height,
            string? format
        )
        {
            Credits = credits;
            Width = ToInt(width);
            Height = ToInt(height);
            Format = format;
        }

        public JsonElement? Credits { get; }

        public int? Width { get; }

        public int? Height { get; }

        public string? Format { get; }

        private static int? ToInt(JsonElement? value)
        {
            if (value == null)
            {
                return null;
            }

            return value.Value.TryGetInt32(out var integer)
                ? integer
                : (int)value.Value.GetDouble();
        }
    }
}
