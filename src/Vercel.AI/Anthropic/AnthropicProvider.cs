// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Anthropic;

/// <summary>Anthropic Messages API settings.</summary>
public class AnthropicOptions
{
    /// <summary>Settings for downloading JSON Lines batch results.</summary>
    public BatchResultDownloads? BatchResultDownloads { get; set; }

    /// <summary>Creates the ids of citation and search-result sources. Maps to upstream <c>generateId</c>. Defaults to a random id.</summary>
    public Func<string>? GenerateId { get; set; }

    /// <summary>API origin. The official host is normalized to <c>/v1</c>. Message calls append <c>/messages</c>.</summary>
    public string BaseUrl { get; set; } = "https://api.anthropic.com";

    /// <summary>
    /// Explicit API key. Mutually exclusive with <see cref="AuthToken"/>. A callback is resolved before each request
    /// (Anthropic AWS). Upstream types only the Anthropic AWS key as <c>Resolvable</c>; the shared options class accepts it for both.
    /// </summary>
    public Resolvable<string>? ApiKey { get; set; }

    /// <summary>Bearer token. Mutually exclusive with <see cref="ApiKey"/>.</summary>
    public string? AuthToken { get; set; }

    /// <summary>Resolves the bearer token on every request, for tokens that refresh. Mutually exclusive with <see cref="ApiKey"/>. Takes precedence over <see cref="AuthToken"/>.</summary>
    public Func<CancellationToken, Task<string>>? AuthTokenProvider { get; set; }

    /// <summary>Environment variable. Defaults to <c>ANTHROPIC_API_KEY</c>.</summary>
    public string ApiKeyEnvironmentVariable { get; set; } = "ANTHROPIC_API_KEY";

    /// <summary><c>anthropic-version</c> header.</summary>
    public string Version { get; set; } = "2023-06-01";

    /// <summary>Model provider id. Defaults to <c>anthropic.messages</c>.</summary>
    public string? Name { get; set; }

    /// <summary>
    /// Headers merged into every request. They replace the <c>anthropic-version</c>, <c>x-api-key</c> and <c>Authorization</c>
    /// headers the provider sets, and <c>user-agent</c> keeps its value with the SDK suffix appended.
    /// Claude Platform on AWS differs: its API key or auth token wins. It appends its own suffix and the runtime user
    /// agent to <c>user-agent</c> as each request is sent.
    /// </summary>
    public Dictionary<string, string?> Headers { get; private set; } =
        new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);

    /// <summary>Optional rewrite of the JSON body before it is sent. Receives the body and the betas of the request.</summary>
    public Func<JsonObject, ISet<string>, JsonObject>? TransformRequestBody { get; set; }

    /// <summary>Optional rewrite of the combined request headers. Receives the call's provider options and returns the headers to send.</summary>
    public Func<
        Dictionary<string, string?>,
        IReadOnlyDictionary<string, JsonElement>?,
        Dictionary<string, string?>
    >? TransformRequestHeaders { get; set; }

    /// <summary>
    /// AWS region of Claude Platform on AWS. Defaults to the <c>AWS_REGION</c> environment variable. Required to build
    /// the default host and to sign with SigV4; there is no default region.
    /// </summary>
    public string? Region { get; set; }

    /// <summary>
    /// Claude Platform on AWS workspace id, sent as <c>anthropic-workspace-id</c>. Defaults to <c>ANTHROPIC_AWS_WORKSPACE_ID</c>.
    /// Required for every request, also with a custom <see cref="BaseUrl"/>.
    /// </summary>
    public string? WorkspaceId { get; set; }

    /// <summary>AWS access key. Used when no Anthropic API key is configured.</summary>
    public string? AccessKeyId { get; set; }

    /// <summary>AWS secret key.</summary>
    public string? SecretAccessKey { get; set; }

    /// <summary>AWS session token.</summary>
    public string? SessionToken { get; set; }

    /// <summary>Supplies SigV4 credentials for one request. Their region is ignored: the request is signed with <see cref="Region"/> or <c>AWS_REGION</c>.</summary>
    public Func<CancellationToken, Task<AnthropicAwsCredentials>>? CredentialProvider { get; set; }

    /// <summary>Clock used when signing. Tests pin this.</summary>
    public Func<DateTimeOffset>? UtcNow { get; set; }

    /// <summary>Copies the options, so a provider can set defaults without changing the caller's object.</summary>
    internal AnthropicOptions Copy()
    {
        var copy = (AnthropicOptions)MemberwiseClone();
        copy.Headers = new Dictionary<string, string?>(Headers, StringComparer.OrdinalIgnoreCase);
        return copy;
    }
}

/// <summary>
/// A provider that speaks the Anthropic Messages API, such as <see cref="AnthropicProvider"/> or a host that serves
/// Anthropic models. It has no Files or Skills API of its own.
/// </summary>
/// <remarks>
/// Specific to .NET, with no upstream counterpart: it keeps <c>Files()</c> and <c>Skills()</c> off the hosts that
/// lack them, which a subclass of <see cref="AnthropicProvider"/> could not do.
/// </remarks>
public abstract class AnthropicMessagesProvider
    : ProviderBase,
        Operations.IBatchProvider,
        Operations.IDecisionProvider,
        Operations.IExtractionProvider
{
    /// <summary>Provider id used for dependency injection.</summary>
    public const string ProviderName = "anthropic";

    /// <summary>Provider tool ids, such as <c>anthropic.web_search_20250305</c>. Pass one as a provider tool id.</summary>
    public static IReadOnlyList<string> Tools { get; } =
        new[]
        {
            "anthropic.wait_20261101",
            "anthropic.advisor_20260301",
            "anthropic.bash_20241022",
            "anthropic.bash_20250124",
            "anthropic.code_execution_20250522",
            "anthropic.code_execution_20250825",
            "anthropic.code_execution_20260120",
            "anthropic.computer_20241022",
            "anthropic.computer_20250124",
            "anthropic.computer_20251124",
            "anthropic.computer_toolset_20260801",
            "anthropic.memory_20250818",
            "anthropic.text_editor_20241022",
            "anthropic.text_editor_20250124",
            "anthropic.text_editor_20250429",
            "anthropic.text_editor_20250728",
            "anthropic.web_fetch_20250910",
            "anthropic.web_fetch_20260209",
            "anthropic.web_fetch_20260318",
            "anthropic.web_search_20250305",
            "anthropic.web_search_20260209",
            "anthropic.web_search_20260318",
            "anthropic.tool_search_regex_20251119",
            "anthropic.tool_search_bm25_20251119",
        };

    /// <summary>User agent suffix for the Messages API.</summary>
    public static readonly string UserAgent = "ai-sdk-anthropic/" + Operations.AiSdkVersion.Version;

    private protected AnthropicMessagesProvider(HttpClient httpClient, AnthropicOptions? options)
        : base(ProviderName)
    {
        Options = options ?? new AnthropicOptions();
        if (string.IsNullOrWhiteSpace(Options.BaseUrl))
        {
            throw new ArgumentException("baseURL must be a non-empty string.", nameof(options));
        }

        if (
            Options.ApiKey is not null
            && (!string.IsNullOrEmpty(Options.AuthToken) || Options.AuthTokenProvider != null)
        )
        {
            throw new InvalidOperationException(
                "Both apiKey and authToken were provided. Please use only one authentication method."
            );
        }

        Http = new ProviderHttp(httpClient ?? throw new ArgumentNullException(nameof(httpClient)))
        {
            AnnotateRequestBody = static body =>
                RedactAnthropicRequestCredentials.WithAnthropicRequestTelemetryRedaction(body),
        };
        Http.PrepareRequest = SignRequestAsync;
    }

    /// <summary>Options.</summary>
    public AnthropicOptions Options { get; }

    // The suffix of `withUserAgentSuffix`. A provider built on Messages names its own package.
    private protected virtual string UserAgentSuffix => UserAgent;

    /// <summary>HTTP helper.</summary>
    public ProviderHttp Http { get; }

    /// <summary>True for Claude Platform on AWS.</summary>
    protected bool Aws { get; set; }

    /// <summary>True when the caller supplied a base URL other than the public Anthropic host.</summary>
    protected bool ExplicitBaseUrl { get; set; }

    /// <summary>Provider id reported by language models.</summary>
    public string ModelProvider
    {
        get
        {
            if (!string.IsNullOrEmpty(Options.Name))
            {
                return Options.Name!;
            }

            return Aws ? "anthropic-aws.messages" : "anthropic.messages";
        }
    }

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId)
    {
        if (Aws && !ExplicitBaseUrl)
        {
            ResolveRegion();
        }

        return new AnthropicLanguageModel(this, modelId, ThreadSettings);
    }

    internal static readonly AnthropicModelSettings ThreadSettings = new AnthropicModelSettings
    {
        SupportsMessageThreads = true,
    };

    /// <summary>Throws because the JavaScript provider function rejects <c>new</c>.</summary>
    public ILanguageModel New(string modelId)
    {
        throw new InvalidOperationException(
            "The Anthropic model function cannot be called with the new keyword."
        );
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        throw new AiSdkException("no such embeddingModel: " + modelId);
    }

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId)
    {
        throw new AiSdkException("no such imageModel: " + modelId);
    }

    /// <inheritdoc />
    public override IRubricModel RubricModel(string modelId)
    {
        return new AnthropicEvaluationModel(this, modelId);
    }

    /// <summary>Decision model. Wraps the Messages language model with structured output. The provider id is <c>anthropic.decision</c>.</summary>
    public Operations.DecisionLanguageModel DecisionModel(string modelId)
    {
        return new Operations.DecisionLanguageModel(LanguageModel(modelId), "anthropic.decision");
    }

    /// <summary>
    /// Experimental typed field extraction model that uses Messages. Anthropic caps structured output at 16 union parameters, so
    /// field maps larger than 16 are sent as parallel calls of up to 16 fields. The provider id is <c>anthropic.extraction</c>.
    /// </summary>
    public Operations.ExtractionLanguageModel ExtractionModel(string modelId)
    {
        return new Operations.ExtractionLanguageModel(
            LanguageModel(modelId),
            "anthropic.extraction",
            maxFieldsPerCall: 16
        );
    }

    Operations.IExtractionCaller? Operations.IExtractionProvider.ExtractionModel(string modelId)
    {
        return ExtractionModel(modelId);
    }

    Operations.IDecisionCaller? Operations.IDecisionProvider.DecisionModel(string modelId)
    {
        return DecisionModel(modelId);
    }

    /// <summary>Message Batches API. Starts a batch and downloads batch results.</summary>
    public Operations.IBatchApi? ExperimentalBatch()
    {
        return new AnthropicBatchApi(this);
    }

    /// <summary>Messages URL for the resolved base.</summary>
    public Uri MessagesUri()
    {
        var baseUrl = NormalizedBase().TrimEnd('/');
        if (baseUrl.EndsWith("/v1", StringComparison.OrdinalIgnoreCase))
        {
            return new Uri(baseUrl + "/messages");
        }

        return new Uri(baseUrl + "/v1/messages");
    }

    /// <summary>URL for one model call. Defaults to <see cref="MessagesUri"/>.</summary>
    protected internal virtual Uri RequestUri(string modelId, bool streaming)
    {
        return MessagesUri();
    }

    /// <summary>Rewrites the Messages body just before it is sent. Defaults to <see cref="AnthropicOptions.TransformRequestBody"/>.</summary>
    protected internal virtual JsonObject TransformRequestBody(
        JsonObject body,
        IReadOnlyList<string> betas
    )
    {
        return Options.TransformRequestBody == null
            ? body
            : Options.TransformRequestBody(
                body,
                new HashSet<string>(betas, StringComparer.Ordinal)
            );
    }

    /// <summary>False when the host does not accept the native output format. Structured output then uses the JSON tool.</summary>
    protected internal virtual bool SupportsNativeStructuredOutput => true;

    /// <summary>Per-model form of <see cref="SupportsNativeStructuredOutput"/>. Hosts that decide by model id override it.</summary>
    protected internal virtual bool SupportsNativeStructuredOutputFor(string modelId) =>
        SupportsNativeStructuredOutput;

    /// <summary>False when the host does not accept <c>strict</c> on tool definitions.</summary>
    protected internal virtual bool SupportsStrictTools => true;

    /// <summary>URL patterns that models of this provider accept for images and PDFs.</summary>
    protected internal virtual IReadOnlyDictionary<string, string> SupportedUrls { get; } =
        new Dictionary<string, string>
        {
            ["image/*"] = "^https?://.*\\z",
            ["application/pdf"] = "^https?://.*\\z",
        };

    /// <summary>Resolved API origin, including <c>/v1</c> when the host is the public Anthropic API or a regional AWS host.</summary>
    public string NormalizedBase()
    {
        var raw = Options.BaseUrl.Trim();
        if (Aws && !ExplicitBaseUrl)
        {
            raw = "https://aws-external-anthropic." + ResolveRegion() + ".api.aws/v1";
        }
        else if (!Aws && IsOfficial(raw))
        {
            var env = Environment.GetEnvironmentVariable("ANTHROPIC_BASE_URL");
            raw = string.IsNullOrWhiteSpace(env) ? "https://api.anthropic.com/v1" : env.Trim();
        }

        raw = raw.TrimEnd('/');
        if (IsOfficial(raw))
        {
            raw = "https://api.anthropic.com/v1";
        }

        return raw;
    }

    private protected async Task<IReadOnlyDictionary<string, string?>> ProviderHeadersAsync(
        CancellationToken cancellationToken
    )
    {
        return await CreateHeadersAsync(Array.Empty<string>(), null, null, cancellationToken)
            .ConfigureAwait(false);
    }

    /// <summary>Headers for a Messages call that already has an API key or auth token.</summary>
    public Dictionary<string, string?> CreateHeaders(
        IReadOnlyList<string> betas,
        IReadOnlyDictionary<string, string?>? callHeaders
    )
    {
        return CreateHeadersAsync(betas, callHeaders, null, CancellationToken.None)
            .GetAwaiter()
            .GetResult();
    }

    /// <summary>
    /// Headers for a Messages call. They carry no SigV4 signature: <see cref="AnthropicAwsProvider"/> signs each POST with a
    /// body as <see cref="Http"/> sends it. <paramref name="body"/> is for providers that override this method.
    /// </summary>
    public virtual async Task<Dictionary<string, string?>> CreateHeadersAsync(
        IReadOnlyList<string> betas,
        IReadOnlyDictionary<string, string?>? callHeaders,
        string? body,
        CancellationToken cancellationToken
    )
    {
        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase)
        {
            ["anthropic-version"] = Options.Version,
        };
        if (Aws)
        {
            headers["anthropic-workspace-id"] = SettingLoader.LoadSetting(
                Options.WorkspaceId,
                "ANTHROPIC_AWS_WORKSPACE_ID",
                "workspaceId",
                "Anthropic AWS workspace ID"
            );
        }

        // As upstream, the configured headers win over the headers above. On AWS the API key is added by
        // the fetch function, so it wins over them.
        if (Aws)
        {
            AddConfiguredHeaders(headers);
        }

        if (Options.AuthTokenProvider != null)
        {
            var token = await Options.AuthTokenProvider(cancellationToken).ConfigureAwait(false);
            headers["Authorization"] = "Bearer " + token;
        }
        else if (!string.IsNullOrEmpty(Options.AuthToken))
        {
            headers["Authorization"] = "Bearer " + Options.AuthToken;
        }
        else
        {
            var apiKey = await TryApiKeyAsync(cancellationToken).ConfigureAwait(false);
            if (apiKey != null)
            {
                headers["x-api-key"] = apiKey;
            }
            else if (!Aws)
            {
                headers["x-api-key"] = ApiKeys.Require(null, Options.ApiKeyEnvironmentVariable);
            }
        }

        // On AWS the fetch function adds the user-agent suffix, so it also follows the call headers.
        if (!Aws)
        {
            AddConfiguredHeaders(headers);
            headers = ProviderValues
                .WithUserAgentSuffix(headers, UserAgentSuffix)
                .ToDictionary(
                    pair => pair.Key,
                    pair => (string?)pair.Value,
                    StringComparer.OrdinalIgnoreCase
                );
        }

        if (betas != null && betas.Count > 0)
        {
            headers["anthropic-beta"] = string.Join(",", betas);
        }

        if (callHeaders != null)
        {
            foreach (var pair in callHeaders)
            {
                // The call's anthropic-beta header is already part of betas, so it must not replace the merged set.
                if (
                    betas != null
                    && betas.Count > 0
                    && pair.Key.Equals("anthropic-beta", StringComparison.OrdinalIgnoreCase)
                )
                {
                    continue;
                }

                headers[pair.Key] = pair.Value;
            }
        }

        return headers;
    }

    private void AddConfiguredHeaders(Dictionary<string, string?> headers)
    {
        foreach (var pair in Options.Headers)
        {
            headers[pair.Key] = pair.Value;
        }
    }

    internal static CallWarning ToCallWarning(AnthropicWarning warning)
    {
        if (warning.Feature != null && warning.Message == null)
        {
            return new CallWarning(warning.Type, warning.Feature, warning.Details);
        }

        return new CallWarning(
            warning.Type,
            warning.Details ?? warning.Message ?? warning.Feature ?? warning.Type
        );
    }

    private async Task<string?> TryApiKeyAsync(CancellationToken cancellationToken)
    {
        if (Options.ApiKey is not null)
        {
            var apiKey = await Options.ApiKey.ResolveAsync(cancellationToken).ConfigureAwait(false);
            if (!string.IsNullOrEmpty(apiKey))
            {
                return apiKey;
            }
        }

        var env = Environment.GetEnvironmentVariable(Options.ApiKeyEnvironmentVariable);
        return string.IsNullOrEmpty(env) ? null : env;
    }

    /// <summary>
    /// On AWS, appends the user-agent suffix to every request and signs a POST that has a body with SigV4. Any other
    /// request is not signed, and loads no credentials.
    /// Maps to <c>createSigV4FetchFunction</c>, and to the user agent of <c>createApiKeyFetchFunction</c>.
    /// </summary>
    private async Task SignRequestAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken
    )
    {
        if (!Aws)
        {
            return;
        }

        AppendUserAgentSuffix(request);
        if (
            request.Method != HttpMethod.Post
            || request.Content is null
            || Options.AuthTokenProvider != null
            || !string.IsNullOrEmpty(Options.AuthToken)
        )
        {
            return;
        }

        // Upstream picks the API key fetch function instead. A key callback that resolved to a blank key added no header.
        if (
            request.Headers.Contains("x-api-key")
            && (
                Options.ApiKey is not null
                || !string.IsNullOrEmpty(
                    Environment.GetEnvironmentVariable(Options.ApiKeyEnvironmentVariable)
                )
            )
        )
        {
            return;
        }

        // Buffers the content, so the signed bytes are the bytes that are sent. This also covers multipart uploads.
        var body = await CancellableReads
            .ReadAsByteArrayAsync(request.Content, cancellationToken)
            .ConfigureAwait(false);
        if (body.Length == 0)
        {
            return;
        }

        // As upstream, the region setting wins over the one a credential provider returns.
        var region = LoadRegion();
        var resolved = await ResolveCredentialsAsync(cancellationToken).ConfigureAwait(false);
        AnthropicAwsFetch.SignRequest(
            request,
            body,
            new AnthropicAwsCredentials(
                region,
                resolved.AccessKeyId,
                resolved.SecretAccessKey,
                resolved.SessionToken
            ),
            Options.UtcNow?.Invoke() ?? DateTimeOffset.UtcNow
        );
    }

    // Maps withUserAgentSuffix, on the headers of the request instead of a header map.
    private static void AppendUserAgentSuffix(HttpRequestMessage request)
    {
        var headers = new Dictionary<string, string?>();
        if (request.Headers.TryGetValues("user-agent", out var configured))
        {
            // HttpHeaders splits a user agent into its products.
            headers["user-agent"] = string.Join(" ", configured);
        }

        request.Headers.Remove("user-agent");
        request.Headers.TryAddWithoutValidation(
            "user-agent",
            ProviderValues.WithUserAgentSuffix(
                headers,
                AnthropicAwsFetch.UserAgent,
                ApiCall.GetRuntimeEnvironmentUserAgent()
            )["user-agent"]
        );
    }

    // Maps loadSetting for the region: the SigV4 credentials callback uses it as it is.
    private string LoadRegion() =>
        SettingLoader.LoadSetting(Options.Region, "AWS_REGION", "region", "AWS region");

    // Maps getRegion: only a region that goes into the default host is validated.
    private string ResolveRegion()
    {
        var region = LoadRegion();
        if (!HostnameParts.IsValidHostnamePart(region))
        {
            throw new ArgumentException("region is not a valid DNS label.", nameof(region));
        }

        return region;
    }

    private async Task<AnthropicAwsCredentials> ResolveCredentialsAsync(
        CancellationToken cancellationToken
    )
    {
        if (Options.CredentialProvider != null)
        {
            try
            {
                return await Options.CredentialProvider(cancellationToken).ConfigureAwait(false);
            }
            catch (Exception exception)
                when (exception is not (AiSdkException or OperationCanceledException))
            {
                throw new AiSdkException(
                    "AWS credential provider failed: " + exception.Message,
                    exception
                );
            }
        }

        var accessKey = string.IsNullOrEmpty(Options.AccessKeyId)
            ? Environment.GetEnvironmentVariable("AWS_ACCESS_KEY_ID")
            : Options.AccessKeyId;
        var secret = string.IsNullOrEmpty(Options.SecretAccessKey)
            ? Environment.GetEnvironmentVariable("AWS_SECRET_ACCESS_KEY")
            : Options.SecretAccessKey;
        var token = string.IsNullOrEmpty(Options.SessionToken)
            ? Environment.GetEnvironmentVariable("AWS_SESSION_TOKEN")
            : Options.SessionToken;
        if (string.IsNullOrEmpty(accessKey) || string.IsNullOrEmpty(secret))
        {
            throw new AiSdkException(
                "AWS SigV4 authentication requires AWS credentials. Pass accessKeyId and secretAccessKey, or a credentialProvider."
            );
        }

        // The signing branch sets the region.
        return new AnthropicAwsCredentials(string.Empty, accessKey!, secret!, token);
    }

    private static bool IsOfficial(string url)
    {
        var trimmed = url.Trim().TrimEnd('/');
        return trimmed.Equals("https://api.anthropic.com", StringComparison.OrdinalIgnoreCase)
            || trimmed.Equals("https://api.anthropic.com/v1", StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>Anthropic Messages language model.</summary>
public class AnthropicLanguageModel : ILanguageModel
{
    private readonly AnthropicMessagesProvider _provider;
    private readonly AnthropicModelSettings? _settings;

    /// <summary>Creates a model.</summary>
    public AnthropicLanguageModel(AnthropicMessagesProvider provider, string modelId)
        : this(provider, modelId, null) { }

    /// <summary>Creates a model for a Messages-compatible provider that adjusts the adapter with <paramref name="settings"/>.</summary>
    public AnthropicLanguageModel(
        AnthropicMessagesProvider provider,
        string modelId,
        AnthropicModelSettings? settings
    )
    {
        _provider = provider;
        _settings = settings;
        ModelId = modelId;
    }

    /// <inheritdoc />
    public string SpecificationVersion => "V4";

    /// <inheritdoc />
    public string Provider => _provider.ModelProvider;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <summary>URL patterns the model accepts for images and PDFs.</summary>
    public virtual IReadOnlyDictionary<string, string> SupportedUrls => _provider.SupportedUrls;

    /// <summary>True when <paramref name="url"/> is an http or https URL for a supported media type.</summary>
    public bool SupportsUrl(string mediaType, string url)
    {
        return SupportedUrls.ContainsKey(mediaType)
            && (
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase)
                || url.StartsWith("http://", StringComparison.OrdinalIgnoreCase)
            );
    }

    // Maps extractCitationDocuments.
    private static IReadOnlyList<CitationDocument> ExtractCitationDocuments(
        IReadOnlyList<ModelMessage> prompt
    )
    {
        var documents = new List<CitationDocument>();
        foreach (var message in prompt)
        {
            if (message is not UserModelMessage user)
            {
                continue;
            }

            foreach (var part in user.Content)
            {
                if (
                    part is not FileContentPart file
                    || (file.MediaType != "application/pdf" && file.MediaType != "text/plain")
                    || file.ProviderOptions == null
                    || !file.ProviderOptions.TryGetValue("anthropic", out var anthropic)
                    || anthropic.ValueKind != JsonValueKind.Object
                    || !anthropic.TryGetProperty("citations", out var citations)
                    || citations.ValueKind != JsonValueKind.Object
                    || !citations.TryGetProperty("enabled", out var enabled)
                    || enabled.ValueKind != JsonValueKind.True
                )
                {
                    continue;
                }

                documents.Add(
                    new CitationDocument(
                        file.FileName ?? "Untitled Document",
                        file.FileName,
                        file.MediaType
                    )
                );
            }
        }

        return documents;
    }

    /// <inheritdoc />
    public virtual async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(options, false);
        var body = prepared.Body.StringifyJson();
        var snapshot = Snapshot(body);
        var headers = await CreateHeadersAsync(prepared, options, body, cancellationToken)
            .ConfigureAwait(false);
        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                _provider.RequestUri(ModelId, false),
                body,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);

        var context = new AnthropicParseContext(
            prepared.UsesJsonResponseTool,
            prepared.ProviderOptionsName,
            prepared.UsedCustomProviderKey,
            Warnings(prepared)
        )
        {
            GenerateId = _provider.Options.GenerateId,
            MarkCodeExecutionDynamic = prepared.MarkCodeExecutionDynamic,
            PreparedTools = prepared.PreparedTools,
            ComputerToolsetName = prepared.ComputerToolsetName,
            CitationDocuments = ExtractCitationDocuments(options.Prompt),
        };
        foreach (var pair in prepared.ToolNames)
        {
            context.ToolNames[pair.Key] = pair.Value;
        }

        var message = ResponseHandlers.ParseJsonResponse(
            response.Body,
            response.StatusCode,
            response.Url,
            response.Headers,
            AnthropicResponseSchema.ValidateResponse,
            RedactAnthropicRequestCredentials.WithAnthropicRequestTelemetryRedaction(snapshot)
        );
        return AnthropicResponse.Parse(
            message,
            context,
            response.Body,
            response.Headers,
            RequestWithRedaction(snapshot)
        );
    }

    // The serialized request is the one snapshot of what was sent: the redaction and the error body come from it, not from the
    // mutable object a TransformRequestBody may keep.
    private static JsonElement Snapshot(string json)
    {
#pragma warning disable RS0030 // JSON the SDK wrote.
        using var document = JsonStrings.ParseDocument(
            json,
            new JsonDocumentOptions { MaxDepth = int.MaxValue }
        );
#pragma warning restore RS0030
        return document.RootElement.Clone();
    }

    private static LanguageModelStreamRequest RequestWithRedaction(JsonElement snapshot) =>
        new(snapshot)
        {
            RedactBody = RedactAnthropicRequestCredentials
                .WithAnthropicRequestTelemetryRedaction(snapshot)
                .Redact,
        };

    /// <inheritdoc />
    public virtual async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var prepared = Prepare(options, true);
        var body = prepared.Body.StringifyJson();
        var snapshot = Snapshot(body);
        var headers = await CreateHeadersAsync(prepared, options, body, cancellationToken)
            .ConfigureAwait(false);
        var sse = await _provider
            .Http.OpenSseResponseAsync(
                _provider.RequestUri(ModelId, true),
                body,
                headers,
                cancellationToken
            )
            .ConfigureAwait(false);

        try
        {
            // The first chunk needs to be pulled immediately to check if it is an error.
            var events = await ThrowIfFirstChunkIsErrorAsync(
                    sse,
                    _provider.RequestUri(ModelId, true),
                    snapshot,
                    cancellationToken
                )
                .ConfigureAwait(false);
            return sse.ToStreamResult(
                StreamAsync(
                    options,
                    prepared,
                    events,
                    _provider.Options.GenerateId,
                    cancellationToken
                ),
                body,
                RedactAnthropicRequestCredentials
                    .WithAnthropicRequestTelemetryRedaction(snapshot)
                    .Redact
            );
        }
        catch
        {
            sse.Resource.Dispose();
            throw;
        }
    }

    /// <summary>
    /// The Anthropic API returns 200 responses when there are overloaded errors.
    /// Reads the first provider event, skipping leading pings, and throws an API error when it is an error event.
    /// Returns the events with the ones read so far put back in front.
    /// </summary>
    private static async Task<IAsyncEnumerable<string>> ThrowIfFirstChunkIsErrorAsync(
        ProviderSseResponse sse,
        Uri url,
        JsonElement requestBodyValues,
        CancellationToken cancellationToken
    )
    {
        var read = new List<string>();
        var enumerator = sse.Events.GetAsyncEnumerator(cancellationToken);
        try
        {
            while (await enumerator.MoveNextAsync().ConfigureAwait(false))
            {
                var data = enumerator.Current;
                read.Add(data);
                JsonObject? node;
                try
                {
                    node = SecureJson.ParseNode(data) as JsonObject;
                }
                catch (JsonException)
                {
                    break;
                }

                var type =
                    node?["type"] is JsonValue typeValue
                    && typeValue.TryGetValue<string>(out var text)
                        ? text
                        : null;
                if (type == "ping")
                {
                    continue;
                }

                if (type == "error")
                {
                    var error = node!["error"] as JsonObject ?? new JsonObject();
                    var errorType =
                        error["type"] is JsonValue kind
                        && kind.TryGetValue<string>(out var kindText)
                            ? kindText
                            : null;
                    var message =
                        error["message"] is JsonValue messageValue
                        && messageValue.TryGetValue<string>(out var messageText)
                            ? messageText
                            : "Unknown provider error.";
                    var statusCode = AnthropicStreamError.StatusCode(errorType) ?? 500;
                    throw ProviderHttp.MapStatusWithHeaders(
                        statusCode,
                        message,
                        new JsonObject
                        {
                            ["type"] = errorType,
                            ["message"] = message,
                        }.StringifyJson(),
                        sse.Headers,
                        url.ToString(),
                        RedactAnthropicRequestCredentials.WithAnthropicRequestTelemetryRedaction(
                            requestBodyValues
                        )
                    );
                }

                break;
            }
        }
        catch
        {
            await enumerator.DisposeAsync().ConfigureAwait(false);
            throw;
        }

        return Replay(read, enumerator);
    }

    private static async IAsyncEnumerable<string> Replay(
        List<string> read,
        IAsyncEnumerator<string> source
    )
    {
        try
        {
            foreach (var data in read)
            {
                yield return data;
            }

            while (await source.MoveNextAsync().ConfigureAwait(false))
            {
                yield return source.Current;
            }
        }
        finally
        {
            await source.DisposeAsync().ConfigureAwait(false);
        }
    }

    private async IAsyncEnumerable<LanguageModelStreamPart> StreamAsync(
        LanguageModelCallOptions options,
        AnthropicPreparedRequest prepared,
        IAsyncEnumerable<string> events,
        Func<string>? generateId,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        yield return new StreamStartStreamPart(Warnings(prepared));
        var reader = new AnthropicStream(
            options.IncludeRawChunks,
            prepared.UsesJsonResponseTool,
            prepared.ProviderOptionsName,
            prepared.UsedCustomProviderKey,
            prepared.ToolNames
        )
        {
            MarkCodeExecutionDynamic = prepared.MarkCodeExecutionDynamic,
            PreparedTools = prepared.PreparedTools,
            ComputerToolsetName = prepared.ComputerToolsetName,
            IncludePings = prepared.IncludePings,
            DeferToolCalls = prepared.DeferToolCalls,
            GenerateId = generateId,
            CitationDocuments = ExtractCitationDocuments(options.Prompt),
        };
        await foreach (var data in events.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            foreach (var part in reader.Push(data))
            {
                yield return part;
            }
        }

        foreach (var part in reader.Complete())
        {
            yield return part;
        }
    }

    private async Task<Dictionary<string, string?>> CreateHeadersAsync(
        AnthropicPreparedRequest prepared,
        LanguageModelCallOptions options,
        string body,
        CancellationToken cancellationToken
    )
    {
        var headers = await _provider
            .CreateHeadersAsync(prepared.Betas, options.Headers, body, cancellationToken)
            .ConfigureAwait(false);
        var transform = _provider.Options.TransformRequestHeaders;
        return transform == null ? headers : transform(headers, options.ProviderOptions);
    }

    /// <summary>
    /// Lets a compatible provider rewrite the call options before the request is built.
    /// Warnings added to <paramref name="warnings"/> are reported after the request's own warnings.
    /// </summary>
    protected virtual LanguageModelCallOptions PrepareCallOptions(
        LanguageModelCallOptions options,
        IList<AnthropicWarning> warnings
    )
    {
        return options;
    }

    private AnthropicPreparedRequest Prepare(LanguageModelCallOptions options, bool stream)
    {
        var callWarnings = new List<AnthropicWarning>();
        var prepared = AnthropicMessagesRequest.Prepare(
            ModelId,
            PrepareCallOptions(options ?? new LanguageModelCallOptions(), callWarnings),
            stream,
            Provider,
            _provider.SupportsNativeStructuredOutputFor(ModelId),
            _provider.SupportsStrictTools,
            _settings,
            _provider.Options.Headers
        );
        var transformed = _provider.TransformRequestBody(prepared.Body, prepared.Betas);
        if (ReferenceEquals(transformed, prepared.Body) && callWarnings.Count == 0)
        {
            return prepared;
        }

        var warnings = new List<AnthropicWarning>(prepared.Warnings);
        warnings.AddRange(callWarnings);
        return new AnthropicPreparedRequest(
            transformed,
            warnings,
            prepared.Betas,
            prepared.UsesJsonResponseTool,
            prepared.ProviderOptionsName,
            prepared.UsedCustomProviderKey,
            prepared.MarkCodeExecutionDynamic,
            prepared.PreparedTools,
            prepared.ComputerToolsetName,
            prepared.IncludePings
        )
        {
            ToolNames = prepared.ToolNames,
            DeferToolCalls = prepared.DeferToolCalls,
        };
    }

    private static IReadOnlyList<CallWarning> Warnings(AnthropicPreparedRequest prepared)
    {
        var warnings = new List<CallWarning>(prepared.Warnings.Count);
        foreach (var warning in prepared.Warnings)
        {
            warnings.Add(AnthropicProvider.ToCallWarning(warning));
        }

        return warnings;
    }
}

/// <summary>Anthropic provider: the Messages, Files and Skills APIs.</summary>
public class AnthropicProvider : AnthropicMessagesProvider
{
    /// <summary>Creates a provider.</summary>
    public AnthropicProvider(HttpClient httpClient, AnthropicOptions? options = null)
        : base(httpClient, options) { }

    /// <summary>Creates a provider.</summary>
    public static AnthropicProvider Create(
        AnthropicOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new AnthropicProvider(client, options);
    }

    /// <summary>Files API client.</summary>
    public AnthropicFiles Files()
    {
        return new AnthropicFiles(Http, NormalizedBase, ProviderHeadersAsync, ModelProvider);
    }

    /// <summary>Skills API client.</summary>
    public AnthropicSkills Skills()
    {
        return new AnthropicSkills(
            Http,
            NormalizedBase,
            ProviderHeadersAsync,
            ModelProvider.Replace(".messages", string.Empty) + ".skills"
        );
    }

    /// <inheritdoc />
    public override Operations.IFileStore? FileStore()
    {
        return Files();
    }

    /// <inheritdoc />
    public override Operations.ISkillStore? SkillStore()
    {
        return Skills();
    }
}

/// <summary>Anthropic on AWS. Same Messages body, with regional hosts, workspace ids, and SigV4.</summary>
public sealed class AnthropicAwsProvider : AnthropicProvider
{
    /// <summary>Creates an Anthropic on AWS provider.</summary>
    public AnthropicAwsProvider(HttpClient httpClient, AnthropicOptions? options = null)
        : base(httpClient, PrepareAws(options))
    {
        Aws = true;
        var trimmed = Options.BaseUrl.Trim().TrimEnd('/');
        ExplicitBaseUrl =
            !trimmed.Equals("https://api.anthropic.com", StringComparison.OrdinalIgnoreCase)
            && !trimmed.Equals("https://api.anthropic.com/v1", StringComparison.OrdinalIgnoreCase);
    }

    private static AnthropicOptions PrepareAws(AnthropicOptions? options)
    {
        var copy = options?.Copy() ?? new AnthropicOptions();
        if (copy.ApiKeyEnvironmentVariable == "ANTHROPIC_API_KEY")
        {
            copy.ApiKeyEnvironmentVariable = "ANTHROPIC_AWS_API_KEY";
        }

        return copy;
    }

    /// <summary>Creates a provider.</summary>
    public static new AnthropicAwsProvider Create(
        AnthropicOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new AnthropicAwsProvider(client, options);
    }
}

/// <summary>Registers Anthropic.</summary>
public static class AnthropicServiceCollectionExtensions
{
    /// <summary>Adds <see cref="AnthropicProvider"/>.</summary>
    public static IServiceCollection AddAnthropic(
        this IServiceCollection services,
        Action<AnthropicOptions>? configure = null
    )
    {
        services.AddHttpClient(AnthropicProvider.ProviderName);
        services.AddSingleton(sp =>
        {
            var options = new AnthropicOptions();
            configure?.Invoke(options);
            return new AnthropicProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(AnthropicProvider.ProviderName),
                options
            );
        });
        return services;
    }

    /// <summary>Adds <see cref="AnthropicAwsProvider"/>.</summary>
    public static IServiceCollection AddAnthropicAws(
        this IServiceCollection services,
        Action<AnthropicOptions>? configure = null
    )
    {
        services.AddHttpClient("anthropic-aws");
        services.AddSingleton(sp =>
        {
            var options = new AnthropicOptions
            {
                ApiKeyEnvironmentVariable = "ANTHROPIC_AWS_API_KEY",
            };
            configure?.Invoke(options);
            return new AnthropicAwsProvider(
                sp.GetRequiredService<IHttpClientFactory>().CreateClient("anthropic-aws"),
                options
            );
        });
        return services;
    }
}
