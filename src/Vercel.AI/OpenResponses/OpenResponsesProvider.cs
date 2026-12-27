// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAI;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.OpenResponses;

/// <summary>Open Responses settings. The default origin is the AI Gateway Open Responses route.</summary>
public sealed class OpenResponsesOptions
{
    /// <summary>API origin. Requests are posted to <c>{BaseUrl}/responses</c>.</summary>
    public string BaseUrl { get; set; } = "https://ai-gateway.vercel.sh/v1";

    /// <summary>Explicit key. A callback is resolved before each request.</summary>
    public Resolvable<string>? ApiKey { get; set; }

    /// <summary>Environment variable.</summary>
    public string ApiKeyEnvironmentVariable { get; set; } = "AI_GATEWAY_API_KEY";

    /// <summary>Provider name. It is the key for provider options and provider metadata. Maps to <c>name</c>.</summary>
    public string Name { get; set; } = OpenResponsesProvider.ProviderName;

    /// <summary>
    /// Whether to serialize assistant history using the strict OpenAI Responses input schemas. Assistant messages
    /// without an item ID are sent as easy input messages. Maps to <c>strictResponseInput</c>.
    /// </summary>
    public bool StrictResponseInput { get; set; }

    /// <summary>
    /// Provider-tool ID used for caller-executed Open Responses custom tools, shaped <c>&lt;provider&gt;.&lt;tool&gt;</c>.
    /// Maps to <c>customToolId</c>.
    /// </summary>
    public string CustomToolId { get; set; } = "open-responses.custom";

    /// <summary>
    /// Whether the endpoint supports structured outputs (<c>text.format</c>). When false, a JSON response format is omitted
    /// and reported as an unsupported <c>responseFormat</c> warning. Maps to <c>structuredOutputs</c>.
    /// </summary>
    public bool StructuredOutputs { get; set; } = true;

    /// <summary>
    /// Suffix appended to the <c>User-Agent</c> header. Defaults to <c>ai-sdk-open-responses/{version}</c>. Maps to <c>userAgentSuffix</c>.
    /// </summary>
    public string? UserAgentSuffix { get; set; }

    /// <summary>
    /// Extra headers sent with every request. A callback is resolved before each request. A null value leaves the header out.
    /// </summary>
    public Resolvable<IReadOnlyDictionary<string, string?>>? Headers { get; set; }

    /// <summary>
    /// Reads HTTP status and retry metadata from an endpoint-specific response <c>error</c> object.
    /// Applies to both generation and streaming errors. Maps to <c>getResponseErrorMetadata</c>.
    /// </summary>
    public Func<JsonElement, OpenResponsesErrorMetadata?>? GetResponseErrorMetadata { get; set; }

    /// <summary>Codecs for Open Responses extension tools, items, and streaming events. Experimental.</summary>
    public IReadOnlyList<OpenResponsesExtension>? Extensions { get; set; }

    /// <summary>ID generator for generated parts such as URL citation sources. Maps to <c>generateId</c>.</summary>
    public Func<string>? GenerateId { get; set; }

    /// <summary>
    /// URL patterns by media type that the endpoint can fetch directly. Each value is a regular expression. Defaults to
    /// HTTP and HTTPS URLs of images. Maps to <c>supportedUrls</c>.
    /// </summary>
    public IReadOnlyDictionary<string, string>? SupportedUrls { get; set; }

    /// <summary>
    /// Returns the URL patterns when they are needed. When set, it wins over <see cref="SupportedUrls"/>. A model with
    /// this callback cannot be serialized. Maps to the function form of <c>supportedUrls</c>.
    /// </summary>
    public Func<IReadOnlyDictionary<string, string>>? SupportedUrlsProvider { get; set; }

    /// <summary>
    /// Changes the request body before it is sent to the endpoint, for example to add vendor-specific fields. A model
    /// with this hook cannot be serialized. Maps to <c>transformRequestBody</c>.
    /// </summary>
    public OpenResponsesTransformRequestBody? TransformRequestBody { get; set; }
}

/// <summary>Status and retry metadata read from an endpoint-specific response error.</summary>
public sealed class OpenResponsesErrorMetadata
{
    /// <summary>HTTP status of the error.</summary>
    public int? StatusCode { get; set; }

    /// <summary>Whether the call can be retried.</summary>
    public bool? IsRetryable { get; set; }
}

/// <summary>Open Responses provider.</summary>
public sealed class OpenResponsesProvider : ProviderBase
{
    /// <summary>Default provider name.</summary>
    public const string ProviderName = "open-responses";

    /// <summary>Creates a provider.</summary>
    public OpenResponsesProvider(HttpClient httpClient, OpenResponsesOptions? options = null)
        : base((options ?? new OpenResponsesOptions()).Name ?? ProviderName)
    {
        Options = options ?? new OpenResponsesOptions();
        ExtensionRegistry = OpenResponsesExtensions.CreateRegistry(Options.Extensions);
        Http = new ProviderHttp(httpClient ?? throw new ArgumentNullException(nameof(httpClient)));
        Tools = new OpenResponsesTools(Options.CustomToolId);
    }

    /// <summary>The provider tools, such as caller-executed custom tools.</summary>
    public OpenResponsesTools Tools { get; }

    /// <summary>Options.</summary>
    public OpenResponsesOptions Options { get; }

    /// <summary>The registered extensions, indexed.</summary>
    public OpenResponsesExtensionRegistry ExtensionRegistry { get; }

    /// <summary>HTTP helper.</summary>
    public ProviderHttp Http { get; internal init; }

    /// <summary>Creates a provider.</summary>
    public static OpenResponsesProvider Create(
        OpenResponsesOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new OpenResponsesProvider(client, options);
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId) =>
        new OpenResponsesLanguageModel(this, modelId);
}

/// <summary>Posts to <c>/responses</c>.</summary>
public sealed class OpenResponsesLanguageModel : ILanguageModel
{
    // The Open Responses efforts, plus "max", which is passed through so that compatible servers can interpret it.
    private static readonly Dictionary<string, string> ReasoningEffortMap = new Dictionary<
        string,
        string
    >
    {
        { "none", "none" },
        { "low", "low" },
        { "medium", "medium" },
        { "high", "high" },
        { "xhigh", "xhigh" },
        { "max", "max" },
    };

    private readonly OpenResponsesProvider _provider;
    private readonly ProviderHttp _http;

    /// <summary>Creates a model.</summary>
    public OpenResponsesLanguageModel(OpenResponsesProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        // Calls are not retried here: `generateText` and `streamText` retry them.
        _http = provider.Http.WithoutRetriesKeepingHooks();
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    private static readonly IReadOnlyDictionary<string, string> DefaultSupportedUrls =
        new Dictionary<string, string> { ["image/*"] = "^https?://.*\\z" };

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls =>
        _provider.Options.SupportedUrlsProvider?.Invoke()
        ?? _provider.Options.SupportedUrls
        ?? DefaultSupportedUrls;

    /// <inheritdoc />
    public string Provider => _provider.Name + ".responses";

    /// <inheritdoc />
    public string ModelId { get; }

    private OpenResponsesExtensionRegistry Registry => _provider.ExtensionRegistry;

    /// <summary>
    /// Serializes the model id and config for a workflow boundary. Maps to <c>[WORKFLOW_SERIALIZE]</c>.
    /// Throws a <see cref="SerializationError"/> when extensions, a <c>TransformRequestBody</c> hook or a
    /// <c>SupportedUrlsProvider</c> are configured, because a function cannot cross the boundary.
    /// The config holds the resolved request headers, including the <c>Authorization</c> header with the API key, as
    /// upstream does. Store the result as a secret. An API key or headers that resolve asynchronously cannot cross the
    /// boundary, so this throws a <see cref="SerializationError"/>.
    /// </summary>
    public SerializedModelOptions Serialize()
    {
        if (Registry.ByExtensionId.Count > 0)
        {
            throw new SerializationError(
                "Open Responses models with registered extensions cannot be serialized across workflow boundaries. Recreate the provider with its extension codecs inside the workflow step."
            );
        }

        var options = _provider.Options;
        if (options.TransformRequestBody != null)
        {
            throw new SerializationError(
                "Open Responses models with a transformRequestBody hook cannot be serialized across workflow boundaries. Recreate the provider inside the workflow step."
            );
        }

        if (options.SupportedUrlsProvider != null)
        {
            throw new SerializationError(
                "Open Responses models with a supportedUrls callback cannot be serialized across workflow boundaries. Pass a static dictionary or recreate the provider inside the workflow step."
            );
        }

        var headers = HeadersAsync(null, CancellationToken.None);
        if (!headers.IsCompleted)
        {
            throw new SerializationError("Cannot serialize asynchronous model options.");
        }

        var config = new Dictionary<string, object?>
        {
            ["provider"] = Provider,
            ["headers"] = headers.GetAwaiter().GetResult(),
            ["providerOptionsName"] = _provider.Name,
            ["url"] = RequestUri().ToString(),
            ["strictResponseInput"] = options.StrictResponseInput,
            ["structuredOutputs"] = options.StructuredOutputs,
            ["customToolId"] = options.CustomToolId,
        };
        if (options.SupportedUrls is { } supportedUrls)
        {
            config["supportedUrls"] = supportedUrls.ToDictionary(
                pair => pair.Key,
                pair => (object?)pair.Value
            );
        }

        return ModelOptionsSerialization.SerializeModelOptions(ModelId, config);
    }

    /// <summary>Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>.</summary>
    /// <param name="serialized">The serialized model id and config.</param>
    /// <param name="configure">
    /// Sets what is not serialized, such as the ID generator. The restored model sends the serialized headers.
    /// <c>ApiKey</c> replaces the serialized <c>Authorization</c> header. <c>Headers</c>, or a <c>BaseUrl</c> of another
    /// origin, drops all serialized headers. When the config holds headers, no environment variable is read for the key,
    /// unless <c>ApiKeyEnvironmentVariable</c> is set here.
    /// </param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static OpenResponsesLanguageModel Deserialize(
        SerializedModelOptions serialized,
        Action<OpenResponsesOptions>? configure = null,
        HttpMessageHandler? handler = null
    )
    {
        if (serialized is null)
        {
            throw new ArgumentNullException(nameof(serialized));
        }

        var config = serialized.Config;
        var options = new OpenResponsesOptions();
        if (Text(config, "providerOptionsName") is { } name)
        {
            options.Name = name;
        }

        if (Text(config, "url") is { } url)
        {
            options.BaseUrl = url.EndsWith("/responses", StringComparison.Ordinal)
                ? url.Substring(0, url.Length - "/responses".Length)
                : url;
        }

        options.StrictResponseInput = Flag(config, "strictResponseInput") ?? false;
        options.StructuredOutputs = Flag(config, "structuredOutputs") ?? true;
        options.CustomToolId = Text(config, "customToolId") ?? options.CustomToolId;
        options.SupportedUrls = config.TryGetValue("supportedUrls", out var urls)
            ? urls switch
            {
                JsonElement { ValueKind: JsonValueKind.Object } json => json.EnumerateObject()
                    .ToDictionary(
                        property => property.Name,
                        property => property.Value.GetStringValue()!
                    ),
                IEnumerable<KeyValuePair<string, object?>> pairs => pairs.ToDictionary(
                    pair => pair.Key,
                    pair => Text(pair.Value) ?? string.Empty
                ),
                _ => null,
            }
            : null;

        // The serialized headers are the complete resolved set, so no environment variable adds to them.
        var headers = Headers(config);
        if (headers != null)
        {
            options.ApiKeyEnvironmentVariable = string.Empty;
        }

        var serializedBaseUrl = options.BaseUrl;
        configure?.Invoke(options);

        // They hold credentials, so they are not sent to an origin that configure changed.
        if (
            headers != null
            && options.Headers is null
            && ProviderValues.IsSameOrigin(options.BaseUrl, serializedBaseUrl)
        )
        {
            if (headers.ContainsKey("user-agent"))
            {
                options.UserAgentSuffix ??= string.Empty;
            }

            if (options.ApiKey != null)
            {
                headers.Remove("authorization");
            }

            options.Headers = Resolvable<IReadOnlyDictionary<string, string?>>.From(headers);
        }

        return (OpenResponsesLanguageModel)
            OpenResponsesProvider.Create(options, handler).LanguageModel(serialized.ModelId);
    }

    private static Dictionary<string, string?>? Headers(IReadOnlyDictionary<string, object?> config)
    {
        if (!config.TryGetValue("headers", out var value))
        {
            return null;
        }

        IEnumerable<KeyValuePair<string, object?>>? pairs = value switch
        {
            JsonElement { ValueKind: JsonValueKind.Object } json => json.EnumerateObject()
                .Select(property => new KeyValuePair<string, object?>(
                    property.Name,
                    property.Value
                )),
            IEnumerable<KeyValuePair<string, object?>> dictionary => dictionary,
            _ => null,
        };
        return pairs?.ToDictionary(
            pair => pair.Key,
            pair => Text(pair.Value),
            StringComparer.OrdinalIgnoreCase
        );
    }

    private static string? Text(IReadOnlyDictionary<string, object?> config, string key) =>
        config.TryGetValue(key, out var value) ? Text(value) : null;

    private static string? Text(object? value) =>
        value switch
        {
            string text => text,
            JsonElement { ValueKind: JsonValueKind.String } json => json.GetStringValue(),
            _ => null,
        };

    private static bool? Flag(IReadOnlyDictionary<string, object?> config, string key) =>
        config.TryGetValue(key, out var value)
            ? value switch
            {
                bool flag => flag,
                JsonElement { ValueKind: JsonValueKind.True } => true,
                JsonElement { ValueKind: JsonValueKind.False } => false,
                _ => null,
            }
            : null;

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(options);
        var warnings = prepared.Warnings;
        var body = Transform(prepared.Body, options, warnings);
        var uri = RequestUri();
        var http = await _http
            .SendJsonStringAsync(
                HttpMethod.Post,
                uri,
                body.StringifyJson(),
                await HeadersAsync(options.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        JsonDocument document;
        try
        {
            document = SecureJson.ParseDocument(
                string.IsNullOrWhiteSpace(http.Body) ? "null" : http.Body
            );
        }
        catch (JsonException exception)
        {
            throw new ApiException("Invalid JSON response", 200, http.Body, exception);
        }

        using (document)
        {
            return Parse(document.RootElement, body, prepared, uri, http);
        }
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(options);
        var warnings = prepared.Warnings;
        prepared.Body["stream"] = true;
        if (prepared.StreamOptions != null)
        {
            prepared.Body["stream_options"] = prepared.StreamOptions;
        }

        var body = Transform(prepared.Body, options, warnings);
        var json = body.StringifyJson();
        var sse = await _http
            .OpenSseResponseAsync(
                RequestUri(),
                json,
                await HeadersAsync(options.Headers, cancellationToken).ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return sse.ToStreamResult(
            StreamAsync(options, prepared, sse.Events, cancellationToken),
            json
        );
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        PreparedRequest prepared,
        IAsyncEnumerable<string> events,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var session = new OpenResponsesStream(
            _provider.Name,
            Registry,
            GenerateId,
            prepared.LogprobsRequested,
            prepared.ExtensionToolNamesById,
            _provider.Options.GetResponseErrorMetadata
        );
        var enumerator = events.GetAsyncEnumerator(cancellationToken);
        try
        {
            var more = await enumerator.MoveNextAsync().ConfigureAwait(false);
            yield return new StreamStartStreamPart(prepared.Warnings);
            while (more)
            {
                foreach (var part in session.Accept(enumerator.Current, options.IncludeRawChunks))
                {
                    yield return part;
                }

                more = await enumerator.MoveNextAsync().ConfigureAwait(false);
            }
        }
        finally
        {
            await enumerator.DisposeAsync().ConfigureAwait(false);
        }

        foreach (var part in session.Flush())
        {
            yield return part;
        }
    }

    private Func<string> GenerateId => _provider.Options.GenerateId ?? IdGenerator.Generate;

    private JsonObject Transform(
        JsonObject body,
        LanguageModelCallOptions options,
        List<CallWarning> warnings
    ) =>
        _provider.Options.TransformRequestBody?.Invoke(
            body,
            new OpenResponsesTransformRequestBodyContext(options.ProviderOptions, warnings)
        ) ?? body;

    private sealed record PreparedRequest(
        JsonObject Body,
        JsonObject? StreamOptions,
        bool LogprobsRequested,
        Dictionary<string, string> ExtensionToolNamesById,
        List<CallWarning> Warnings
    );

    private PreparedRequest Prepare(LanguageModelCallOptions options)
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var warnings = new List<CallWarning>();
        if (options.StopSequences != null)
        {
            warnings.Add(new CallWarning("unsupported", "stopSequences", null));
        }

        if (options.TopK.HasValue)
        {
            warnings.Add(new CallWarning("unsupported", "topK", null));
        }

        if (options.Seed.HasValue)
        {
            warnings.Add(new CallWarning("unsupported", "seed", null));
        }

        var openResponsesOptions = OpenResponsesLanguageModelOptions.Parse(
            options.ProviderOptions,
            _provider.Name
        );

        var providerToolsByName = new Dictionary<string, LanguageModelTool>(StringComparer.Ordinal);
        foreach (var tool in options.Tools ?? Array.Empty<LanguageModelTool>())
        {
            if (tool.IsProviderDefined)
            {
                providerToolsByName[tool.Name] = tool;
            }
        }

        var converted = OpenResponsesInput.Convert(
            options.Prompt,
            _provider.Name,
            _provider.Options.StrictResponseInput,
            Registry,
            providerToolsByName,
            _provider.Options.CustomToolId,
            openResponsesOptions?.SystemMessageMode,
            openResponsesOptions?.Store
        );
        warnings.AddRange(converted.Warnings);
        var encodedProviderTools = new Dictionary<string, OpenResponsesExtension>(
            StringComparer.Ordinal
        );

        var body = new JsonObject { ["model"] = ModelId, ["input"] = converted.Input };
        var include = (openResponsesOptions?.Include ?? []).ToList();
        if (
            openResponsesOptions?.TopLogprobs != null
            && !include.Contains(OpenResponsesInclude.MessageOutputTextLogprobs)
        )
        {
            include.Add(OpenResponsesInclude.MessageOutputTextLogprobs);
        }

        OpenAIJson.Set(body, "instructions", converted.Instructions);
        OpenAIJson.Set(body, "previous_response_id", openResponsesOptions?.PreviousResponseId);
        if (include.Count > 0)
        {
            body["include"] = OpenResponsesLanguageModelOptions.IncludeValues(include);
        }

        ProviderOptionsJson.Set(body, "store", openResponsesOptions?.Store);
        if (openResponsesOptions?.Metadata is { } metadata)
        {
            body["metadata"] = ProviderOptionsJson.StringMap(metadata);
        }

        ProviderOptionsJson.Set(
            body,
            "parallel_tool_calls",
            openResponsesOptions?.ParallelToolCalls
        );
        ProviderOptionsJson.Set(body, "max_tool_calls", openResponsesOptions?.MaxToolCalls);
        ProviderOptionsJson.Set(body, "safety_identifier", openResponsesOptions?.SafetyIdentifier);
        ProviderOptionsJson.Set(body, "prompt_cache_key", openResponsesOptions?.PromptCacheKey);
        ProviderOptionsJson.Set(
            body,
            "truncation",
            openResponsesOptions?.Truncation is { } truncation
                ? ProviderOptionsJson.Lower(truncation)
                : null
        );
        ProviderOptionsJson.Set(
            body,
            "service_tier",
            openResponsesOptions?.ServiceTier is { } tier ? ProviderOptionsJson.Lower(tier) : null
        );
        ProviderOptionsJson.Set(body, "top_logprobs", openResponsesOptions?.TopLogprobs);
        OpenAIJson.Set(body, "max_output_tokens", options.MaxOutputTokens);
        OpenAIJson.Set(body, "temperature", options.Temperature);
        OpenAIJson.Set(body, "top_p", options.TopP);
        OpenAIJson.Set(body, "presence_penalty", options.PresencePenalty);
        OpenAIJson.Set(body, "frequency_penalty", options.FrequencyPenalty);
        OpenAIJson.Set(body, "reasoning", Reasoning(options, openResponsesOptions, warnings));
        OpenAIJson.Set(
            body,
            "tools",
            Tools(
                options.Tools,
                encodedProviderTools,
                openResponsesOptions?.StrictJsonSchema,
                warnings
            )
        );
        OpenAIJson.Set(
            body,
            "tool_choice",
            ToolChoice(
                options.Tools,
                options.ToolChoice,
                encodedProviderTools,
                warnings,
                _provider.Options.CustomToolId
            )
        );
        var isJson =
            options.JsonResponse
            || options.JsonSchema
                is { ValueKind: not JsonValueKind.Undefined and not JsonValueKind.Null };
        JsonObject? format = null;
        if (isJson && !_provider.Options.StructuredOutputs)
        {
            warnings.Add(new CallWarning("unsupported", "responseFormat", null));
        }
        else if (
            options.JsonSchema is
            { ValueKind: not JsonValueKind.Undefined and not JsonValueKind.Null } schema
        )
        {
            format = new JsonObject
            {
                ["type"] = "json_schema",
                ["name"] = options.JsonSchemaName ?? "response",
            };
            OpenAIJson.Set(format, "description", options.JsonSchemaDescription);
            format["schema"] = schema.ToNode();
            format["strict"] = openResponsesOptions?.StrictJsonSchema ?? true;
        }
        else if (options.JsonResponse)
        {
            format = new JsonObject { ["type"] = "json_object" };
        }

        if (format != null || openResponsesOptions?.TextVerbosity != null)
        {
            var text = new JsonObject();
            ProviderOptionsJson.Set(text, "format", format);
            if (openResponsesOptions?.TextVerbosity is { } verbosity)
            {
                text["verbosity"] = ProviderOptionsJson.Lower(verbosity);
            }

            body["text"] = text;
        }

        JsonObject? streamOptions = null;
        if (openResponsesOptions?.StreamOptions?.IncludeObfuscation is { } obfuscation)
        {
            streamOptions = new JsonObject { ["include_obfuscation"] = obfuscation };
        }

        return new PreparedRequest(
            body,
            streamOptions,
            include.Contains(OpenResponsesInclude.MessageOutputTextLogprobs),
            encodedProviderTools
                .GroupBy(pair => pair.Value.Id, StringComparer.Ordinal)
                .ToDictionary(
                    group => group.Key,
                    group => group.Last().Key,
                    StringComparer.Ordinal
                ),
            warnings
        );
    }

    private JsonObject? Reasoning(
        LanguageModelCallOptions options,
        OpenResponsesLanguageModelOptions? openResponsesOptions,
        List<CallWarning> warnings
    )
    {
        var providerEffort = openResponsesOptions?.ReasoningEffort;
        var providerSummary = openResponsesOptions?.ReasoningSummary is { } summary
            ? ProviderOptionsJson.Lower(summary)
            : null;

        var mappingWarnings = new List<ModelWarning>();
        var effort = ReasoningMap.MapReasoningToProviderEffort(
            options.Reasoning,
            ReasoningEffortMap,
            mappingWarnings,
            providerEffort
        );
        foreach (var warning in mappingWarnings)
        {
            if (ReasoningMap.ToCallWarning(warning) is { } callWarning)
            {
                warnings.Add(callWarning);
            }
        }

        if (effort == null && providerSummary == null)
        {
            return null;
        }

        var reasoning = new JsonObject();
        OpenAIJson.Set(reasoning, "effort", effort);
        OpenAIJson.Set(reasoning, "summary", providerSummary);
        return reasoning;
    }

    /// <summary>
    /// Converts function tools, and provider-defined tools through their extension. A provider tool that no extension
    /// encodes is dropped with a warning. <paramref name="encodedProviderTools"/> receives the encoded provider tools by name.
    /// </summary>
    private JsonArray? Tools(
        IReadOnlyList<LanguageModelTool>? tools,
        Dictionary<string, OpenResponsesExtension> encodedProviderTools,
        bool? strictJsonSchema,
        List<CallWarning> warnings
    )
    {
        if (tools == null || tools.Count == 0)
        {
            return null;
        }

        var converted = new JsonArray();
        foreach (var tool in tools)
        {
            if (tool.IsProviderDefined)
            {
                if (tool.ProviderToolId == _provider.Options.CustomToolId)
                {
                    converted.Add(CustomTool(tool));
                    continue;
                }

                JsonObject? encoded = null;
                if (Registry.ByProviderToolId.TryGetValue(tool.ProviderToolId!, out var extension))
                {
                    try
                    {
                        if (
                            extension.EncodeTool!(
                                new OpenResponsesToolContext(tool.Name, tool.Args)
                            ) is
                            { } fields
                        )
                        {
                            encoded = WithType(
                                fields,
                                OpenResponsesExtensions.GetOpenResponsesExtensionToolType(
                                    extension
                                )!
                            );
                        }
                    }
                    catch (Exception)
                    {
                        // Encoding failures are reported as unsupported below.
                    }
                }

                if (encoded == null)
                {
                    warnings.Add(
                        new CallWarning(
                            "unsupported",
                            "provider-defined tool " + tool.ProviderToolId,
                            null
                        )
                    );
                }
                else
                {
                    converted.Add(encoded);
                    encodedProviderTools[tool.Name] = extension!;
                }

                continue;
            }

            var function = new JsonObject { ["type"] = "function", ["name"] = tool.Name };
            OpenAIJson.Set(function, "description", tool.Description);
            function["parameters"] = OpenAIJson.Node(tool.InputSchema);
            if ((tool.Strict ?? strictJsonSchema) is { } strict)
            {
                function["strict"] = strict;
            }

            converted.Add(function);
        }

        return converted.Count > 0 ? converted : null;
    }

    private static JsonObject CustomTool(LanguageModelTool tool)
    {
        var custom = new JsonObject { ["type"] = "custom", ["name"] = tool.Name };
        if (tool.Args.ValueKind == JsonValueKind.Object)
        {
            if (
                tool.Args.TryGetProperty("description", out var description)
                && description.ValueKind == JsonValueKind.String
            )
            {
                custom["description"] = description.GetStringValue();
            }

            if (
                tool.Args.TryGetProperty("format", out var format)
                && format.ValueKind == JsonValueKind.Object
                && format.TryGetProperty("type", out var type)
                && type.ValueKind == JsonValueKind.String
            )
            {
                if (
                    type.GetStringValue() == "grammar"
                    && format.TryGetProperty("syntax", out var syntax)
                    && syntax.ValueKind == JsonValueKind.String
                    && syntax.GetStringValue() is "regex" or "lark"
                    && format.TryGetProperty("definition", out var definition)
                    && definition.ValueKind == JsonValueKind.String
                )
                {
                    custom["format"] = new JsonObject
                    {
                        ["type"] = "grammar",
                        ["syntax"] = syntax.GetStringValue(),
                        ["definition"] = definition.GetStringValue(),
                    };
                }
                else if (type.GetStringValue() == "text")
                {
                    custom["format"] = new JsonObject { ["type"] = "text" };
                }
            }
        }

        return custom;
    }

    /// <summary>
    /// Converts the tool choice. A named provider tool is encoded through its extension, and omitted when that tool was not
    /// encoded or its extension cannot encode the choice.
    /// </summary>
    private static JsonNode? ToolChoice(
        IReadOnlyList<LanguageModelTool>? tools,
        ToolChoice? toolChoice,
        Dictionary<string, OpenResponsesExtension> encodedProviderTools,
        List<CallWarning> warnings,
        string customToolId
    )
    {
        if (toolChoice is not ToolChoice.NamedChoice named)
        {
            return toolChoice?.Type;
        }

        var tool = tools?.FirstOrDefault(candidate =>
            candidate.IsProviderDefined && candidate.Name == named.ToolName
        );
        if (tool == null)
        {
            return new JsonObject { ["type"] = "function", ["name"] = named.ToolName };
        }

        if (tool.ProviderToolId == customToolId)
        {
            return new JsonObject { ["type"] = "custom", ["name"] = named.ToolName };
        }

        if (!encodedProviderTools.TryGetValue(named.ToolName, out var extension))
        {
            return null;
        }

        JsonObject? fields = new JsonObject();
        if (extension.EncodeToolChoice != null)
        {
            try
            {
                fields = extension.EncodeToolChoice(
                    new OpenResponsesToolContext(tool.Name, tool.Args)
                );
            }
            catch (Exception)
            {
                fields = null;
            }

            if (fields == null)
            {
                warnings.Add(
                    new CallWarning(
                        "unsupported",
                        "tool choice for provider-defined tool " + tool.ProviderToolId,
                        null
                    )
                );
                return null;
            }
        }

        return WithType(
            fields!,
            OpenResponsesExtensions.GetOpenResponsesExtensionToolType(extension)!
        );
    }

    private static JsonObject WithType(JsonObject fields, string type)
    {
        var result = new JsonObject { ["type"] = type };
        foreach (var pair in fields)
        {
            if (pair.Key != "type")
            {
                result[pair.Key] = pair.Value?.DeepClone();
            }
        }

        return result;
    }

    private LanguageModelGenerateResult Parse(
        JsonElement response,
        JsonObject body,
        PreparedRequest prepared,
        Uri uri,
        ProviderTextResponse http
    )
    {
        if (OpenAIJson.Child(response, "error") is { } error)
        {
            var errorMetadata = _provider.Options.GetResponseErrorMetadata?.Invoke(error);
            var statusCode = errorMetadata?.StatusCode ?? 400;
            throw new ApiException(
                OpenAIJson.String(error, "message") ?? string.Empty,
                statusCode,
                http.Body
            )
            {
                Url = uri.ToString(),
                RequestBodyValues = body,
                ResponseHeaders = http.Headers,
                IsRetryable = errorMetadata?.IsRetryable
                    ?? (
                        statusCode == 408
                        || statusCode == 409
                        || statusCode == 429
                        || statusCode >= 500
                    ),
                ErrorData = error.Clone(),
            };
        }

        if (OpenAIJson.Child(response, "output") is not { ValueKind: JsonValueKind.Array } output)
        {
            var detail = OpenAIJson.String(
                OpenAIJson.Child(response, "incomplete_details"),
                "reason"
            ) ?? OpenAIJson.String(response, "status");
            throw new ApiException(
                detail != null
                    ? "Responses API returned no output (" + detail + ")"
                    : "Responses API returned no output",
                500,
                http.Body
            )
            {
                Url = uri.ToString(),
                RequestBodyValues = body,
                ResponseHeaders = http.Headers,
                IsRetryable = false,
            };
        }

        var content = new List<GeneratedContent>();
        var logprobs = new JsonArray();
        var hasToolCalls = false;
        var hasRefusal = false;
        foreach (var part in output.EnumerateArray())
        {
            switch (OpenAIJson.String(part, "type"))
            {
                case "reasoning":
                    if (
                        OpenAIJson.Child(part, "content")
                            is { ValueKind: JsonValueKind.Array } reasoningContent
                        && reasoningContent.GetArrayLength() > 0
                    )
                    {
                        foreach (var contentPart in reasoningContent.EnumerateArray())
                        {
                            content.Add(
                                new GeneratedReasoning(
                                    OpenAIJson.String(contentPart, "text") ?? string.Empty,
                                    OpenResponsesResults.ReasoningMetadata(
                                        _provider.Name,
                                        part,
                                        new[] { contentPart }
                                    )
                                )
                            );
                        }
                    }
                    else
                    {
                        var summary = new List<string>();
                        if (
                            OpenAIJson.Child(part, "summary") is
                            { ValueKind: JsonValueKind.Array } summaryParts
                        )
                        {
                            foreach (var summaryPart in summaryParts.EnumerateArray())
                            {
                                summary.Add(OpenAIJson.String(summaryPart, "text") ?? string.Empty);
                            }
                        }

                        content.Add(
                            new GeneratedReasoning(
                                string.Concat(summary),
                                OpenResponsesResults.ReasoningMetadata(_provider.Name, part)
                            )
                        );
                    }

                    break;
                case "message":
                    if (
                        OpenAIJson.Child(part, "content") is
                        { ValueKind: JsonValueKind.Array } messageContent
                    )
                    {
                        var messageId = OpenAIJson.String(part, "id");
                        var phase = OpenAIJson.String(part, "phase");
                        foreach (var contentPart in messageContent.EnumerateArray())
                        {
                            if (OpenAIJson.String(contentPart, "type") == "refusal")
                            {
                                hasRefusal = true;
                                content.Add(
                                    new GeneratedText(
                                        OpenAIJson.String(contentPart, "refusal") ?? string.Empty,
                                        providerMetadata: OpenResponsesResults.MessageMetadata(
                                            _provider.Name,
                                            messageId,
                                            phase
                                        )
                                    )
                                );
                                continue;
                            }

                            if (OpenAIJson.String(contentPart, "text") is not { } text)
                            {
                                continue;
                            }

                            var annotations = OpenResponsesResults.GetOutputTextAnnotations(
                                contentPart
                            );
                            if (
                                prepared.LogprobsRequested
                                && OpenResponsesResults.Logprobs(contentPart) is { } textLogprobs
                            )
                            {
                                logprobs.Add((JsonNode)textLogprobs);
                            }

                            content.Add(
                                new GeneratedText(
                                    text,
                                    OpenResponsesResults.MapOpenResponsesCitations(annotations),
                                    OpenResponsesResults.MessageMetadata(
                                        _provider.Name,
                                        messageId,
                                        phase,
                                        annotations
                                    )
                                )
                            );
                            foreach (var annotation in annotations)
                            {
                                content.Add(
                                    new GeneratedSource(
                                        GenerateId(),
                                        annotation.Url,
                                        annotation.Title
                                    )
                                );
                            }
                        }
                    }

                    break;
                case "custom_tool_call":
                    hasToolCalls = true;
                    content.Add(
                        new GeneratedToolCall(
                            OpenAIJson.String(part, "call_id") ?? string.Empty,
                            OpenAIJson.String(part, "name") ?? string.Empty,
                            JsonStrings.Serialize(
                                OpenAIJson.Child(part, "input"),
                                OpenResponsesStream.RelaxedJson
                            ),
                            OpenResponsesResults.ItemMetadata(
                                _provider.Name,
                                OpenAIJson.String(part, "id")
                            )
                        )
                    );
                    break;
                case "function_call":
                    hasToolCalls = true;
                    content.Add(
                        new GeneratedToolCall(
                            OpenAIJson.String(part, "call_id") ?? string.Empty,
                            OpenAIJson.String(part, "name") ?? string.Empty,
                            OpenAIJson.String(part, "arguments") ?? string.Empty,
                            OpenResponsesResults.ItemMetadata(
                                _provider.Name,
                                OpenAIJson.String(part, "id")
                            )
                        )
                    );
                    break;
                default:
                    if (
                        OpenAIJson.Node(part) is JsonObject item
                        && OpenResponsesJson.IsExtensionItem(item)
                        && OpenResponsesExtensionItems.Decode(
                            Registry,
                            _provider.Name,
                            item,
                            OpenResponsesItemMode.Generate,
                            Registry.ByItemType.TryGetValue((string)item["type"]!, out var owner)
                            && prepared.ExtensionToolNamesById.TryGetValue(owner.Id, out var called)
                                ? called
                                : null,
                            GenerateId
                        )
                            is { } decoded
                    )
                    {
                        content.AddRange(decoded);
                        hasToolCalls |= decoded.Any(decodedPart =>
                            decodedPart is GeneratedToolCall { ProviderExecuted: not true }
                        );
                    }

                    break;
            }
        }

        var rawFinishReason = OpenAIJson.String(
            OpenAIJson.Child(response, "incomplete_details"),
            "reason"
        );
        return new LanguageModelGenerateResult(
            content,
            OpenResponsesFinishReason.Map(rawFinishReason, hasToolCalls, hasRefusal),
            OpenAIJson.Child(response, "usage") is { ValueKind: JsonValueKind.Object } usage
                ? OpenResponsesResults.Usage(usage)
                : LanguageModelUsage.Null,
            rawFinishReason,
            prepared.Warnings,
            OpenAIJson.String(response, "id"),
            OpenResponsesResults.ResponseMetadata(
                _provider.Name,
                OpenAIJson.String(response, "id"),
                OpenAIJson.String(response, "service_tier"),
                logprobs
            ),
            rawResponse: http.Body,
            responseModelId: OpenAIJson.String(response, "model"),
            responseTimestamp: OpenAIJson.UnixSeconds(OpenAIJson.Unix(response, "created_at")),
            responseHeaders: http.Headers
        );
    }

    private Uri RequestUri()
    {
        return ApiKeys.Combine(_provider.Options.BaseUrl, "responses");
    }

    private async Task<Dictionary<string, string?>> HeadersAsync(
        IReadOnlyDictionary<string, string?>? callHeaders,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        var apiKey = _provider.Options.ApiKey is null
            ? null
            : await _provider.Options.ApiKey.ResolveAsync(cancellationToken).ConfigureAwait(false);
        if (
            string.IsNullOrWhiteSpace(apiKey)
            && !string.IsNullOrEmpty(_provider.Options.ApiKeyEnvironmentVariable)
        )
        {
            apiKey = Environment.GetEnvironmentVariable(
                _provider.Options.ApiKeyEnvironmentVariable
            );
        }

        if (!string.IsNullOrWhiteSpace(apiKey))
        {
            headers["Authorization"] = "Bearer " + apiKey;
        }

        var configured = _provider.Options.Headers is null
            ? null
            : await _provider.Options.Headers.ResolveAsync(cancellationToken).ConfigureAwait(false);
        foreach (var pair in configured ?? new Dictionary<string, string?>())
        {
            headers[pair.Key] = pair.Value;
        }

        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        return ProviderValues
            .WithUserAgentSuffix(
                headers,
                _provider.Options.UserAgentSuffix
                    ?? "ai-sdk-open-responses/" + Operations.AiSdkVersion.Version
            )
            .ToDictionary(
                pair => pair.Key,
                pair => (string?)pair.Value,
                StringComparer.OrdinalIgnoreCase
            );
    }
}

/// <summary>Registers Open Responses.</summary>
public static class OpenResponsesServiceCollectionExtensions
{
    /// <summary>Adds <see cref="OpenResponsesProvider"/>.</summary>
    public static IServiceCollection AddOpenResponses(
        this IServiceCollection services,
        Action<OpenResponsesOptions>? configure = null
    )
    {
        services.AddHttpClient(OpenResponsesProvider.ProviderName);
        services.AddSingleton(sp =>
        {
            var options = new OpenResponsesOptions();
            configure?.Invoke(options);
            return new OpenResponsesProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(OpenResponsesProvider.ProviderName),
                options
            );
        });
        return services;
    }
}
