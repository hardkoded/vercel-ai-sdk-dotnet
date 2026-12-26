// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenResponses;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Meta;

/// <summary>
/// Meta's Responses API follows the Open Responses / OpenAI Responses protocol. This model adapts the call options to
/// where Meta differs and delegates the request and response handling to the Open Responses model, which reads and
/// writes the <c>meta</c> provider options and metadata. Maps to <c>MetaResponsesLanguageModel</c>.
/// </summary>
public sealed class MetaResponsesLanguageModel : ILanguageModel
{
    // Maps to `META_SUPPORTED_URLS`.
    private static readonly IReadOnlyDictionary<string, string> MetaSupportedUrls = new Dictionary<
        string,
        string
    >
    {
        ["image/*"] = "^https?://.*\\z",
        ["application/pdf"] = "^https?://.*\\z",
    };

    private readonly OpenResponsesLanguageModel _model;
    private readonly string _baseUrl;
    private readonly MetaProvider _provider;

    internal MetaResponsesLanguageModel(MetaProvider provider, string modelId)
    {
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _baseUrl = provider.Options.BaseUrl;
        _provider = provider;
        // Maps to `failedResponseHandler: metaFailedResponseHandler`. Calls are not retried here: `generateText` and
        // `streamText` retry them.
        var http = provider.Http.WithoutRetriesKeepingHooks();
        http.ParseErrorData = MetaError.ParseErrorData;
        var openResponses = new OpenResponsesProvider(
            provider.HttpClient,
            new OpenResponsesOptions
            {
                Name = MetaProvider.ProviderId,
                BaseUrl = _baseUrl,
                // The headers carry the key, so the Open Responses model reads none from the environment.
                ApiKeyEnvironmentVariable = string.Empty,
                Headers = Resolvable<IReadOnlyDictionary<string, string?>>.From(async ct =>
                    (IReadOnlyDictionary<string, string?>)
                        await provider.CreateAuthHeadersAsync(ct).ConfigureAwait(false)
                ),
                StrictResponseInput = true,
                SupportedUrls = MetaSupportedUrls,
                UserAgentSuffix = provider.Options.UserAgent,
                Extensions = [MetaWebSearchExtension.Instance],
                TransformRequestBody = TransformRequestBody,
            }
        )
        {
            Http = http,
        };
        _model = new OpenResponsesLanguageModel(openResponses, modelId);
    }

    // Maps to the `transformRequestBody` hook of `MetaResponsesLanguageModel`.
    private static JsonObject? TransformRequestBody(
        JsonObject body,
        OpenResponsesTransformRequestBodyContext context
    )
    {
        JsonElement meta = default;
        context.ProviderOptions?.TryGetValue(MetaProvider.ProviderId, out meta);
        var instructions = StringOption(meta, "instructions");
        var promptCacheRetention = StringOption(meta, "promptCacheRetention");
        var hasWebSearchTool =
            body["tools"] is JsonArray tools
            && tools.Any(tool =>
                tool is JsonObject definition && (string?)definition["type"] == "web_search"
            );

        var include = body["include"] is JsonArray current
            ? current.Select(item => (string?)item).ToList()
            : null;
        const string sources = "web_search_call.action.sources";
        if (hasWebSearchTool && include?.Contains(sources) != true)
        {
            include = [sources, .. include ?? []];
        }

        if (instructions != null)
        {
            body["instructions"] = instructions;
        }

        if (promptCacheRetention != null)
        {
            body["prompt_cache_retention"] = promptCacheRetention;
        }

        if (include != null)
        {
            body["include"] = new JsonArray(include.Select(item => (JsonNode?)item).ToArray());
        }

        return body;
    }

    private static string? StringOption(JsonElement options, string name) =>
        options.ValueKind == JsonValueKind.Object
        && options.TryGetProperty(name, out var value)
        && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;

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
                ["provider"] = Provider,
                ["baseURL"] = _baseUrl,
                ["headers"] = MetaImageModel.ResolvedHeadersOf(async ct =>
                    (IReadOnlyDictionary<string, string?>)
                        await _provider.CreateAuthHeadersAsync(ct).ConfigureAwait(false)
                ),
            }
        );

    /// <summary>Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>.</summary>
    /// <param name="serialized">The serialized model id and config.</param>
    /// <param name="apiKey">API key. It replaces the serialized <c>Authorization</c> header. Without it, the serialized key is used, or the <c>META_API_KEY</c> environment variable when the config has none.</param>
    /// <param name="handler">HTTP handler. Pass one from tests.</param>
    public static MetaResponsesLanguageModel Deserialize(
        SerializedModelOptions serialized,
        string? apiKey = null,
        HttpMessageHandler? handler = null
    )
    {
        serialized = serialized ?? throw new ArgumentNullException(nameof(serialized));
        return MetaProvider
            .Create(MetaImageModel.RestoredOptions(serialized, apiKey), handler)
            .Responses(serialized.ModelId);
    }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public string Provider => _model.Provider;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls => _model.SupportedUrls;

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = PrepareMetaResponsesCallOptions.Prepare(ModelId, options);

        var result = await _model
            .DoGenerateAsync(prepared.Options, cancellationToken)
            .ConfigureAwait(false);

        return prepared.Warnings.Count == 0
            ? result
            : result.WithWarnings([.. prepared.Warnings, .. result.Warnings]);
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = PrepareMetaResponsesCallOptions.Prepare(ModelId, options);

        var result = await _model
            .DoStreamAsync(prepared.Options, cancellationToken)
            .ConfigureAwait(false);

        if (prepared.Warnings.Count == 0)
        {
            return result;
        }

        result.Stream = AddWarningsAsync(result.Stream, prepared.Warnings, cancellationToken);
        return result;
    }

    private static async IAsyncEnumerable<LanguageModelStreamPart> AddWarningsAsync(
        IAsyncEnumerable<LanguageModelStreamPart> stream,
        IReadOnlyList<CallWarning> warnings,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        await foreach (var part in stream.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            yield return part is StreamStartStreamPart start
                ? new StreamStartStreamPart([.. warnings, .. start.Warnings])
                : part;
        }
    }
}
