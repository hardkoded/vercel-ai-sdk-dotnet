// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Net.Http.Headers;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>OpenAI provider settings.</summary>
public sealed class OpenAIOptions : OpenAICompatibleOptions
{
    private bool _baseUrlAssigned;

    /// <summary>Settings for downloading JSON Lines batch results.</summary>
    public BatchResultDownloads? BatchResultDownloads { get; set; }

    /// <summary>Custom WebSocket implementation for streaming transcription. Defaults to <c>ClientWebSocket</c>. Maps to <c>webSocket</c>.</summary>
    public WebSocketFactory? WebSocket { get; set; }

    /// <summary>Creates options aimed at <c>https://api.openai.com/v1</c> unless <c>OPENAI_BASE_URL</c> is set.</summary>
    public OpenAIOptions()
    {
        ProviderName = "openai";
        ApiKeyEnvironmentVariable = "OPENAI_API_KEY";
        SupportsEmbeddings = true;
        SupportsImages = true;
    }

    /// <summary>
    /// API origin. An assigned value wins over <c>OPENAI_BASE_URL</c>.
    /// A blank value is rejected when the provider is created.
    /// </summary>
    public new string BaseUrl
    {
        get => base.BaseUrl;
        set
        {
            _baseUrlAssigned = true;
            base.BaseUrl = value;
        }
    }

    /// <summary>True when the caller assigned <see cref="BaseUrl"/>.</summary>
    internal bool BaseUrlAssigned => _baseUrlAssigned;

    /// <summary>Sets the resolved origin without marking it as an explicit option.</summary>
    internal void UseResolvedBaseUrl(string value)
    {
        base.BaseUrl = value;
    }

    /// <summary>When true, <see cref="OpenAIProvider.LanguageModel"/> uses the Responses API.</summary>
    public bool UseResponsesApi { get; set; }

    /// <summary>Value of the <c>OpenAI-Organization</c> header.</summary>
    public string? Organization { get; set; }

    /// <summary>Value of the <c>OpenAI-Project</c> header.</summary>
    public string? Project { get; set; }
}

/// <summary>Tools prepared for the OpenAI Responses API.</summary>
public sealed class PreparedResponsesTools
{
    /// <summary>Creates a prepared tool list.</summary>
    public PreparedResponsesTools(
        JsonArray? tools,
        JsonNode? toolChoice,
        IReadOnlyList<CallWarning> toolWarnings
    )
    {
        Tools = tools;
        ToolChoice = toolChoice;
        ToolWarnings = toolWarnings ?? Array.Empty<CallWarning>();
    }

    /// <summary>Provider tool objects. Null when the request has no tools.</summary>
    public JsonArray? Tools { get; }

    /// <summary>
    /// The <c>tool_choice</c> request value. A named choice maps to the matching hosted tool, a custom tool, or a function tool. Null when unset.
    /// </summary>
    public JsonNode? ToolChoice { get; }

    /// <summary>Warnings produced while preparing tools.</summary>
    public IReadOnlyList<CallWarning> ToolWarnings { get; }
}

/// <summary>OpenAI provider: Chat Completions, Responses, embeddings, images, speech, transcription, files, and batches.</summary>
public sealed class OpenAIProvider
    : OpenAICompatibleProvider,
        Operations.IBatchProvider,
        Operations.IExtractionProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "openai";

    /// <summary>User-Agent suffix appended to every request. Tracks <c>@ai-sdk/openai</c> 4.0.73.</summary>
    public const string UserAgentSuffix = "ai-sdk-openai/4.0.73";

    private readonly OpenAIOptions _openAI;

    /// <summary>Creates an OpenAI provider.</summary>
    public OpenAIProvider(HttpClient httpClient, OpenAIOptions? options = null)
        : base(options?.Copy() ?? new OpenAIOptions(), httpClient)
    {
        _openAI = (OpenAIOptions)Options;
        HttpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        ResolveBaseUrl(_openAI);
    }

    /// <summary>HTTP client used for calls that need response headers.</summary>
    public HttpClient HttpClient { get; }

    /// <summary>Creates a provider. Pass a handler from tests.</summary>
    public static OpenAIProvider Create(
        OpenAIOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        options ??= new OpenAIOptions();
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        if (handler is not null)
        {
            // The configured transport also serves untrusted downloads: upstream uses `downloadFetch ?? config.fetch`.
            options = (OpenAIOptions)options.Copy();
            options.DownloadHttpClient ??= client;
        }

        return new OpenAIProvider(client, options);
    }

    /// <summary>Chat Completions model. The provider id is <c>openai.chat</c>.</summary>
    public OpenAIChatLanguageModel ChatModel(string modelId)
    {
        return new OpenAIChatLanguageModel(this, modelId);
    }

    /// <summary>Responses API model. The provider id is <c>openai.responses</c>.</summary>
    public OpenAIResponsesLanguageModel ResponsesModel(string modelId)
    {
        return new OpenAIResponsesLanguageModel(this, modelId);
    }

    /// <summary>Legacy completions model. The provider id is <c>openai.completion</c>.</summary>
    public new OpenAICompletionLanguageModel CompletionModel(string modelId)
    {
        return new OpenAICompletionLanguageModel(this, modelId);
    }

    /// <summary>Decisions API model. The provider id is <c>openai.decision</c>.</summary>
    public OpenAIDecisionModel DecisionModel(string modelId)
    {
        return new OpenAIDecisionModel(this, modelId);
    }

    Operations.IExtractionCaller? Operations.IExtractionProvider.ExtractionModel(string modelId)
    {
        return ExtractionModel(modelId);
    }

    /// <summary>Experimental typed field extraction model that uses the Responses API. The provider id is <c>openai.extraction</c>.</summary>
    public Operations.ExtractionLanguageModel ExtractionModel(string modelId)
    {
        return new Operations.ExtractionLanguageModel(ResponsesModel(modelId), "openai.extraction");
    }

    /// <summary>Deprecated alias of <see cref="DecisionModel"/>. Maps to <c>evaluationModel</c>.</summary>
    [Obsolete("Use DecisionModel instead.")]
    public OpenAIDecisionModel EvaluationModel(string modelId)
    {
        return DecisionModel(modelId);
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId)
    {
        if (_openAI.UseResponsesApi)
        {
            return ResponsesModel(modelId);
        }

        return ChatModel(modelId);
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        return new OpenAIEmbeddingModel(this, modelId);
    }

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId)
    {
        return new OpenAIImageModel(this, modelId);
    }

    /// <inheritdoc />
    public override ISpeechModel SpeechModel(string modelId)
    {
        return new OpenAISpeechModel(this, modelId);
    }

    /// <inheritdoc />
    public override ITranscriptionModel TranscriptionModel(string modelId)
    {
        return new OpenAITranscriptionModel(this, modelId);
    }

    /// <inheritdoc />
    public override ISpeechTranslationModel SpeechTranslationModel(string modelId)
    {
        return new OpenAISpeechTranslationModel(this, modelId);
    }

    /// <summary>Batch API. Downloads batch results.</summary>
    public Operations.IBatchApi? ExperimentalBatch()
    {
        return new OpenAIBatchApi(this);
    }

    internal WebSocketFactory? WebSocket => _openAI.WebSocket;

    internal int? MaxBatchLineBytes => _openAI.BatchResultDownloads?.MaxLineBytes;

    /// <inheritdoc />
    public override IBatchModel BatchModel()
    {
        return new OpenAIBatchModel(this);
    }

    /// <inheritdoc />
    public override IFileStore FileStore()
    {
        return new OpenAIFileStore(this);
    }

    /// <inheritdoc />
    public override ISkillStore SkillStore()
    {
        return new OpenAISkillStore(this);
    }

    /// <inheritdoc />
    public override IRealtimeModel RealtimeModel(string modelId)
    {
        return RealtimeModel(modelId, null);
    }

    /// <summary>
    /// Creates a realtime model. <c>gpt-live-1</c>, <c>gpt-live-1.1</c> and <c>gpt-live-1.2</c> route to
    /// <see cref="OpenAIRealtimeModelLive"/> and every other id to
    /// <see cref="OpenAIRealtimeModel"/>, unless <see cref="OpenAIRealtimeOptions.Api"/> overrides it.
    /// Maps to <c>experimental_realtime</c>.
    /// </summary>
    public IRealtimeModel RealtimeModel(string modelId, OpenAIRealtimeOptions? options)
    {
        return OpenAIRealtimeFactory.CreateModel(this, modelId, options);
    }

    /// <summary>
    /// Mints a short-lived client secret for a Realtime model. A Live model is rejected with
    /// <see cref="Vercel.AI.Operations.UnsupportedFunctionalityException"/>. Maps to <c>experimental_realtime.getToken</c>.
    /// </summary>
    public Task<OpenAIRealtimeClientSecret> ExperimentalRealtimeGetTokenAsync(
        string model,
        OpenAIRealtimeOptions? options = null,
        RealtimeModelV4SessionConfig? sessionConfig = null,
        int? expiresAfterSeconds = null,
        CancellationToken cancellationToken = default
    )
    {
        return OpenAIRealtimeFactory.GetTokenAsync(
            this,
            model,
            options,
            sessionConfig,
            expiresAfterSeconds,
            cancellationToken
        );
    }

    /// <summary>
    /// Builds request headers. Custom provider headers override the API key, organization, and project.
    /// The user-agent suffix is appended after that, and per-call headers override the result.
    /// </summary>
    public async Task<Dictionary<string, string?>> CreateOpenAIHeadersAsync(
        IReadOnlyDictionary<string, string?>? callHeaders = null,
        CancellationToken cancellationToken = default
    )
    {
        var key = await ApiKeys
            .RequireAsync(
                Options.ApiKey,
                Options.ApiKeyEnvironmentVariable,
                Options.AdditionalApiKeyEnvironmentVariables,
                cancellationToken
            )
            .ConfigureAwait(false);
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["Authorization"] = "Bearer " + key,
        };
        if (!string.IsNullOrEmpty(_openAI.Organization))
        {
            headers["OpenAI-Organization"] = _openAI.Organization;
        }

        if (!string.IsNullOrEmpty(_openAI.Project))
        {
            headers["OpenAI-Project"] = _openAI.Project;
        }

        foreach (var pair in Options.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        headers.TryGetValue("User-Agent", out var current);
        headers["user-agent"] = string.IsNullOrEmpty(current)
            ? UserAgentSuffix
            : current + " " + UserAgentSuffix;
        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                if (pair.Value == null)
                {
                    continue;
                }

                headers[pair.Key] = pair.Value;
            }
        }

        return headers;
    }

    private static void ResolveBaseUrl(OpenAIOptions options)
    {
        string? candidate;
        if (options.BaseUrlAssigned)
        {
            candidate = options.BaseUrl;
        }
        else
        {
            candidate = Environment.GetEnvironmentVariable("OPENAI_BASE_URL");
            if (candidate == null)
            {
                return;
            }
        }

        if (candidate.Trim().Length == 0)
        {
            throw new ArgumentException("baseURL must be a non-empty string.", "baseURL");
        }

        options.UseResolvedBaseUrl(StripOneTrailingSlash(candidate));
    }

    private static string StripOneTrailingSlash(string value)
    {
        if (value.Length > 0 && value[value.Length - 1] == '/')
        {
            return value.Substring(0, value.Length - 1);
        }

        return value;
    }
}

internal sealed class OpenAIBatchModel : IBatchModel
{
    private readonly OpenAIProvider _provider;

    public OpenAIBatchModel(OpenAIProvider provider)
    {
        _provider = provider;
    }

    public string Provider => _provider.Name + ".batch";

    public async Task<BatchJob> SubmitAsync(
        string inputFileId,
        string endpoint,
        CancellationToken cancellationToken
    )
    {
        var body = new JsonObject
        {
            ["input_file_id"] = inputFileId,
            ["endpoint"] = endpoint,
            ["completion_window"] = "24h",
        };
        using var document = await _provider
            .Http.SendJsonAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_provider.Options.BaseUrl, "batches"),
                body.StringifyJson(),
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return Read(document.RootElement);
    }

    public async Task<BatchJob> GetAsync(string id, CancellationToken cancellationToken)
    {
        using var document = await _provider
            .Http.SendJsonAsync(
                HttpMethod.Get,
                ApiKeys.Combine(_provider.Options.BaseUrl, "batches/" + id),
                null,
                await _provider
                    .CreateOpenAIHeadersAsync(null, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        return Read(document.RootElement);
    }

    private static BatchJob Read(JsonElement root)
    {
        return new BatchJob(
            root.GetProperty("id").GetStringValue() ?? string.Empty,
            root.TryGetProperty("status", out var status)
                ? status.GetStringValue() ?? "unknown"
                : "unknown"
        );
    }
}

internal sealed class WebSocketRealtimeSession : IRealtimeSession
{
    private readonly System.Net.WebSockets.ClientWebSocket _socket;

    public WebSocketRealtimeSession(System.Net.WebSockets.ClientWebSocket socket)
    {
        _socket = socket;
    }

    public async IAsyncEnumerable<string> Events(
        [EnumeratorCancellation] CancellationToken cancellationToken = default
    )
    {
        var buffer = new byte[8192];
        while (_socket.State == System.Net.WebSockets.WebSocketState.Open)
        {
            var builder = new StringBuilder();
            System.Net.WebSockets.WebSocketReceiveResult result;
            do
            {
                result = await _socket
                    .ReceiveAsync(new ArraySegment<byte>(buffer), cancellationToken)
                    .ConfigureAwait(false);
                if (result.MessageType == System.Net.WebSockets.WebSocketMessageType.Close)
                {
                    yield break;
                }

                builder.Append(Encoding.UTF8.GetString(buffer, 0, result.Count));
            } while (!result.EndOfMessage);

            yield return builder.ToString();
        }
    }

    IAsyncEnumerable<string> IRealtimeSession.Events => Events();

    public Task SendAsync(string json, CancellationToken cancellationToken)
    {
        var bytes = Encoding.UTF8.GetBytes(json);
        return _socket.SendAsync(
            new ArraySegment<byte>(bytes),
            System.Net.WebSockets.WebSocketMessageType.Text,
            true,
            cancellationToken
        );
    }

    public ValueTask DisposeAsync()
    {
        _socket.Dispose();
        return default;
    }
}

/// <summary>Registers <see cref="OpenAIProvider"/>.</summary>
public static class OpenAIServiceCollectionExtensions
{
    /// <summary>Adds the OpenAI provider.</summary>
    public static IServiceCollection AddOpenAI(
        this IServiceCollection services,
        Action<OpenAIOptions>? configure = null
    )
    {
        services.AddHttpClient(OpenAIProvider.ProviderId);
        services.AddSingleton(sp =>
        {
            var options = new OpenAIOptions();
            configure?.Invoke(options);
            return new OpenAIProvider(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient(OpenAIProvider.ProviderId),
                options
            );
        });
        return services;
    }
}
