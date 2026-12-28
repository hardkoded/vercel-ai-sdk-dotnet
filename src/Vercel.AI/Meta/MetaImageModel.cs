// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Meta;

/// <summary>Settings of <see cref="MetaImageModel"/>. Maps to <c>MetaImageModelConfig</c>.</summary>
public sealed class MetaImageModelConfig
{
    /// <summary>Creates a config. <paramref name="headers"/> maps <c>headers</c>.</summary>
    public MetaImageModelConfig(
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

    /// <summary>Provider id, for example <c>meta.image</c>.</summary>
    public string Provider { get; }

    /// <summary>API base URL.</summary>
    public string BaseUrl { get; }

    /// <summary>Resolves the request headers, including the credential.</summary>
    public Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> Headers { get; }

    /// <summary>Maps <c>fetch</c>: the HTTP client for API calls.</summary>
    public HttpClient HttpClient { get; }

    /// <summary>Sets the response timestamp and defaults to UTC now. Maps to <c>_internal.currentDate</c>.</summary>
    public Func<DateTime>? CurrentDate { get; set; }
}

/// <summary>Meta image model, over <c>/images/generations</c> and <c>/images/edits</c>. Maps to <c>MetaImageModel</c>.</summary>
public sealed class MetaImageModel : IImageModel
{
    private readonly MetaImageModelConfig _config;

    /// <summary>Creates a model.</summary>
    public MetaImageModel(string modelId, MetaImageModelConfig config)
    {
        _config = config ?? throw new ArgumentNullException(nameof(config));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
    }

    /// <summary>
    /// Serializes the model id and config for a workflow boundary. Maps to <c>[WORKFLOW_SERIALIZE]</c>. The API key and
    /// headers are part of the serialized config, including the <c>Authorization</c> header with the API key, as
    /// upstream does. Store the result as a secret. A credential that resolves asynchronously cannot cross the
    /// boundary, so this throws.
    /// </summary>
    public SerializedModelOptions Serialize() =>
        ModelOptionsSerialization.SerializeModelOptions(
            ModelId,
            new Dictionary<string, object?>
            {
                ["provider"] = _config.Provider,
                ["baseURL"] = _config.BaseUrl,
                ["headers"] = ResolvedHeadersOf(_config.Headers),
            }
        );

    /// <summary>Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>.</summary>
    /// <param name="serialized">The serialized model id and config.</param>
    /// <param name="apiKey">API key. It replaces the serialized <c>Authorization</c> header. Without it, the serialized key is used, or the <c>META_API_KEY</c> environment variable when the config has none.</param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static MetaImageModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        serialized = serialized ?? throw new ArgumentNullException(nameof(serialized));
        return MetaProvider
            .Create(RestoredOptions(serialized, apiKey), handler)
            .Image(serialized.ModelId);
    }

    internal static Dictionary<string, object?> ResolvedHeadersOf(
        Func<CancellationToken, Task<IReadOnlyDictionary<string, string?>>> headers
    )
    {
        var resolved = headers(CancellationToken.None);
        if (!resolved.IsCompleted)
        {
            throw new AiSdkException(
                "An asynchronous API key cannot be serialized. Use a value or a synchronous callback."
            );
        }

        var result = new Dictionary<string, object?>(StringComparer.OrdinalIgnoreCase);
        foreach (var pair in resolved.GetAwaiter().GetResult())
        {
            if (pair.Value != null)
            {
                result[pair.Key] = pair.Value;
            }
        }

        return result;
    }

    internal static OpenAICompatibleOptions RestoredOptions(
        SerializedModelOptions serialized,
        string? apiKey
    )
    {
        var options = new OpenAICompatibleOptions
        {
            ApiKey = apiKey,
            BaseUrl = BaseUrlOf(serialized) ?? MetaProvider.DefaultBaseUrl,
        };
        foreach (var header in HeadersOf(serialized))
        {
            var name = header.Key;
            var value = header.Value;
            if (name.Equals("authorization", StringComparison.OrdinalIgnoreCase))
            {
                const string bearer = "Bearer ";
                if (apiKey is null && value.StartsWith(bearer, StringComparison.OrdinalIgnoreCase))
                {
                    options.ApiKey = value.Substring(bearer.Length);
                }
            }
            else if (!name.Equals("user-agent", StringComparison.OrdinalIgnoreCase))
            {
                options.Headers[name] = value;
            }
        }

        return options;
    }

    internal static string? BaseUrlOf(SerializedModelOptions serialized)
    {
        if (!serialized.Config.TryGetValue("baseURL", out var value))
        {
            return null;
        }

        return value switch
        {
            string text => text,
            JsonElement { ValueKind: JsonValueKind.String } json => json.GetStringValue(),
            _ => null,
        };
    }

    internal static IEnumerable<KeyValuePair<string, string>> HeadersOf(
        SerializedModelOptions serialized
    )
    {
        if (!serialized.Config.TryGetValue("headers", out var value))
        {
            yield break;
        }

        switch (value)
        {
            case JsonElement { ValueKind: JsonValueKind.Object } json:
                foreach (var property in json.EnumerateObject())
                {
                    if (property.Value.ValueKind == JsonValueKind.String)
                    {
                        yield return new(property.Name, property.Value.GetStringValue()!);
                    }
                }

                break;
            case IEnumerable<KeyValuePair<string, object?>> values:
                foreach (var pair in values)
                {
                    if (pair.Value is string text)
                    {
                        yield return new(pair.Key, text);
                    }
                }

                break;
        }
    }

    /// <summary>Specification version.</summary>
    public string SpecificationVersion => "v4";

    /// <inheritdoc cref="IImageModel.Provider" />
    public string Provider => _config.Provider;

    /// <inheritdoc cref="IImageModel.ModelId" />
    public string ModelId { get; }

    /// <summary>Maximum images in one call. Maps to <c>maxImagesPerCall</c>.</summary>
    public int? MaxImagesPerCall =>
        MetaModelCatalog.GetMetaImageModelEntry(ModelId).Capabilities.MaxImagesPerCall;

    /// <summary>Whether the model takes input images. Maps to <c>supportsFileInputs</c>.</summary>
    public bool? SupportsFileInputs =>
        Known(MetaModelCatalog.GetMetaImageModelEntry(ModelId).Capabilities.FileInput);

    /// <summary>Whether the model takes a mask. Maps to <c>supportsMaskInputs</c>.</summary>
    public bool? SupportsMaskInputs =>
        Known(MetaModelCatalog.GetMetaImageModelEntry(ModelId).Capabilities.MaskInput);

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsFileInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult(SupportsFileInputs);

    /// <inheritdoc />
    public Task<bool?> ResolveSupportsMaskInputsAsync(CancellationToken cancellationToken) =>
        Task.FromResult(SupportsMaskInputs);

    /// <inheritdoc />
    public Task<int?> ResolveMaxImagesPerCallAsync(CancellationToken cancellationToken) =>
        Task.FromResult(MaxImagesPerCall);

    /// <inheritdoc />
    public async Task<ImageModelResult> DoGenerateAsync(
        ImageModelCall call,
        CancellationToken cancellationToken
    )
    {
        call = call ?? throw new ArgumentNullException(nameof(call));
        var warnings = new List<OperationWarning>();

        if (call.AspectRatio != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "aspectRatio",
                    "This model does not support aspect ratio. Use `size` instead, which sets the aspect ratio."
                )
            );
        }

        if (call.Seed != null)
        {
            warnings.Add(OperationWarning.Unsupported("seed"));
        }

        if (call.Mask != null)
        {
            warnings.Add(
                OperationWarning.Unsupported(
                    "mask",
                    "Meta image edits do not support masks. The mask is not sent, so the edit applies to the whole image."
                )
            );
        }

        var metaOptions = MetaImageModelOptions.Parse(call.ProviderOptionsElement);

        var isEdit = call.Files is { Count: > 0 };
        var timestamp = _config.CurrentDate?.Invoke() ?? DateTime.UtcNow;

        var body = new JsonObject { ["model"] = ModelId, ["prompt"] = call.Prompt };
        if (isEdit)
        {
            // Edits take a JSON body with data URLs or URLs. The OpenAI multipart format is not used, because it
            // cannot carry Meta's own options.
            body["images"] = new JsonArray(
                call.Files!.Select(file =>
                        (JsonNode?)
                            new JsonObject
                            {
                                ["image_url"] = FileDataConversions.ConvertImageModelFileToDataUri(
                                    file
                                ),
                            }
                    )
                    .ToArray()
            );
        }

        body["n"] = call.N;
        if (call.Size != null)
        {
            body["size"] = call.Size;
        }

        body["response_format"] = "b64_json";
        if (metaOptions?.OutputFormatWire != null)
        {
            body["output_format"] = metaOptions.OutputFormatWire;
        }

        if (metaOptions?.ReasoningStrengthWire != null)
        {
            body["reasoning_strength"] = metaOptions.ReasoningStrengthWire;
        }

        if (metaOptions?.ModerationWire != null)
        {
            body["moderation"] = metaOptions.ModerationWire;
        }

        if (metaOptions?.Temperature != null)
        {
            body["temperature"] = metaOptions.Temperature;
        }

        if (metaOptions?.User != null)
        {
            body["user"] = metaOptions.User;
        }

        if (metaOptions?.ToolEnablement is { } tools)
        {
            var toolEnablement = new JsonObject();
            if (tools.EnableImageSearch != null)
            {
                toolEnablement["enable_image_search"] = tools.EnableImageSearch;
            }

            if (tools.EnableWebSearch != null)
            {
                toolEnablement["enable_web_search"] = tools.EnableWebSearch;
            }

            if (tools.EnableShell != null)
            {
                toolEnablement["enable_shell"] = tools.EnableShell;
            }

            body["tool_enablement"] = toolEnablement;
        }

        var headers = ProviderExchange.Merge(
            await _config.Headers(cancellationToken).ConfigureAwait(false),
            call.Headers
        );
        var response = await ProviderExchange
            .SendAsync(
                _config.HttpClient,
                HttpMethod.Post,
                ApiKeys.Combine(_config.BaseUrl, isEdit ? "images/edits" : "images/generations"),
                ProviderExchange.Json(body.StringifyJson()),
                headers,
                cancellationToken,
                MetaError.FailedResponseHandler
            )
            .ConfigureAwait(false);

        var root = ResponseHandlers.ParseJsonResponse(response, ValidateResponse);
        var data = root.GetProperty("data").EnumerateArray().ToList();

        var metadata = new JsonArray();
        foreach (var image in data)
        {
            var entry = new JsonObject();
            if (Text(image, "revised_prompt") is { } revisedPrompt)
            {
                entry["revisedPrompt"] = revisedPrompt;
            }

            // Meta reports the size and format that it generated, which can differ from the requested ones.
            if (Number(root, "created") is { } created)
            {
                entry["created"] = created;
            }

            if (Text(root, "size") is { } size)
            {
                entry["size"] = size;
            }

            if (Text(root, "background") is { } background)
            {
                entry["background"] = background;
            }

            if (Text(root, "output_format") is { } outputFormat)
            {
                entry["outputFormat"] = outputFormat;
            }

            metadata.Add(entry);
        }

        ImageModelUsage? usage = null;
        if (
            root.TryGetProperty("usage", out var usageElement)
            && usageElement.ValueKind == JsonValueKind.Object
        )
        {
            usage = new ImageModelUsage(
                JsonValues.GetNumber(usageElement, "input_tokens"),
                JsonValues.GetNumber(usageElement, "output_tokens"),
                JsonValues.GetNumber(usageElement, "total_tokens")
            );
        }

        return new ImageModelResult(
            data.Select(image => (object?)image.GetProperty("b64_json").GetStringValue()).ToArray(),
            warnings,
            usage,
            new JsonObject
            {
                [MetaProvider.ProviderId] = new JsonObject { ["images"] = metadata },
            }.ToElement(),
            new ProviderResponse(response.Headers, timestamp: timestamp, modelId: ModelId)
        );
    }

    private static bool? Known(ModelCapability capability) =>
        capability.IsUnknown || capability.Condition != null ? null : capability.IsSupported;

    // Maps to metaImageResponseSchema.
    private static JsonElement ValidateResponse(JsonElement root) =>
        root.ValueKind == JsonValueKind.Object
        && IsNullish(root, "created", JsonValueKind.Number)
        && IsNullish(root, "size", JsonValueKind.String)
        && IsNullish(root, "background", JsonValueKind.String)
        && IsNullish(root, "output_format", JsonValueKind.String)
        && root.TryGetProperty("data", out var data)
        && data.ValueKind == JsonValueKind.Array
        && data.EnumerateArray()
            .All(image =>
                image.ValueKind == JsonValueKind.Object
                && image.TryGetProperty("b64_json", out var b64)
                && b64.ValueKind == JsonValueKind.String
                && IsNullish(image, "revised_prompt", JsonValueKind.String)
            )
        && IsNullish(root, "usage", JsonValueKind.Object)
        && (
            !root.TryGetProperty("usage", out var usage)
            || usage.ValueKind == JsonValueKind.Null
            || (
                IsNullish(usage, "input_tokens", JsonValueKind.Number)
                && IsNullish(usage, "output_tokens", JsonValueKind.Number)
                && IsNullish(usage, "total_tokens", JsonValueKind.Number)
            )
        )
            ? root
            : throw new InvalidDataException("Invalid Meta image response.");

    private static bool IsNullish(JsonElement element, string name, JsonValueKind kind) =>
        !element.TryGetProperty(name, out var value)
        || value.ValueKind == JsonValueKind.Null
        || value.ValueKind == kind;

    private static string? Text(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;

    private static double? Number(JsonElement item, string name) =>
        item.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Number
            ? value.GetDouble()
            : null;
}
