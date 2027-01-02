// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Vertex host and URL construction. Locations are single DNS labels so they cannot rewrite the host.</summary>
public static class GoogleVertexEndpoints
{
    /// <summary>Express Mode origin used when an API key is supplied.</summary>
    public const string ExpressModeBaseUrl =
        "https://aiplatform.googleapis.com/v1/publishers/google";

    /// <summary>
    /// Returns the Vertex AI host for <paramref name="location"/>.
    /// <c>global</c> uses the unprefixed host. <c>eu</c> and <c>us</c> use the multi-region REP host.
    /// </summary>
    public static string Host(string location)
    {
        var label = RequireLabel(location, "location");
        if (label == "global")
        {
            return "aiplatform.googleapis.com";
        }

        if (label == "eu" || label == "us")
        {
            return "aiplatform." + label + ".rep.googleapis.com";
        }

        return label + "-aiplatform.googleapis.com";
    }

    /// <summary>Speech-to-Text host. <c>global</c> is <c>speech.googleapis.com</c>.</summary>
    public static string SpeechHost(string location)
    {
        var label = RequireLabel(location, "location");
        return label == "global" ? "speech.googleapis.com" : label + "-speech.googleapis.com";
    }

    /// <summary>Publisher base URL for Gemini on Vertex. Tuned <c>endpoints/</c> ids omit <c>/publishers/google</c>.</summary>
    public static string GeminiBaseUrl(
        string project,
        string location,
        string? baseUrl,
        bool expressMode,
        bool endpointModel
    )
    {
        if (expressMode)
        {
            if (endpointModel)
            {
                throw new InvalidOperationException(
                    "Google Vertex tuned models do not support Express Mode API keys. Use standard Google Cloud credentials instead."
                );
            }

            return Trim(baseUrl) ?? ExpressModeBaseUrl;
        }

        var custom = Trim(baseUrl);
        if (custom != null)
        {
            return custom;
        }

        var label = RequireLabel(location, "location");
        var suffix = endpointModel ? string.Empty : "/publishers/google";
        return "https://"
            + Host(label)
            + "/v1beta1/projects/"
            + project
            + "/locations/"
            + label
            + suffix;
    }

    /// <summary>Anthropic on Vertex publisher URL.</summary>
    public static string AnthropicBaseUrl(string? project, string? location, string? baseUrl)
    {
        var custom = Trim(baseUrl);
        if (custom != null)
        {
            return custom;
        }

        var label = RequireLabel(location ?? string.Empty, "location");
        return "https://"
            + Host(label)
            + "/v1/projects/"
            + (project ?? string.Empty)
            + "/locations/"
            + label
            + "/publishers/anthropic/models";
    }

    /// <summary>OpenAI-compatible MaaS URL. An empty base URL is rebuilt from the project and location.</summary>
    public static string MaasBaseUrl(string project, string? location, string? baseUrl)
    {
        var custom = Trim(baseUrl);
        if (custom != null)
        {
            return custom;
        }

        var label = RequireLabel(location ?? "global", "location");
        return "https://"
            + Host(label)
            + "/v1/projects/"
            + project
            + "/locations/"
            + label
            + "/endpoints/openapi";
    }

    /// <summary>xAI on Vertex always uses the global AI Platform host.</summary>
    public static string XaiBaseUrl(string project, string? location, string? baseUrl)
    {
        var custom = Trim(baseUrl);
        if (custom != null)
        {
            return custom;
        }

        var label = string.IsNullOrEmpty(location) ? "global" : RequireLabel(location!, "location");
        return "https://aiplatform.googleapis.com/v1/projects/"
            + project
            + "/locations/"
            + label
            + "/endpoints/openapi";
    }

    /// <summary>Cloud Speech-to-Text recognize URL.</summary>
    public static string RecognizeUrl(string project, string location)
    {
        var label = RequireLabel(location, "location");
        return "https://"
            + SpeechHost(label)
            + "/v2/projects/"
            + project
            + "/locations/"
            + label
            + "/recognizers/_:recognize";
    }

    /// <summary>True when the model id addresses a deployed endpoint.</summary>
    public static bool IsEndpointModel(string modelId)
    {
        return GoogleVertexModelMatrix.GetGoogleVertexRequestConfig(modelId).Language!.Endpoint;
    }

    /// <summary>Rejects a location that is not one DNS label.</summary>
    public static string RequireLabel(string location, string name)
    {
        if (!HostnameParts.IsValidHostnamePart(location))
        {
            throw new ArgumentException("A Vertex location must be a single DNS label.", name);
        }

        return location;
    }

    private static string? Trim(string? baseUrl)
    {
        if (string.IsNullOrWhiteSpace(baseUrl))
        {
            return null;
        }

        return baseUrl!.TrimEnd('/');
    }
}

/// <summary>Header construction for Vertex. Live Application Default Credentials are not contacted.</summary>
public static class GoogleVertexAuth
{
    /// <summary>Bearer header for an access token that the caller already obtained.</summary>
    public static IReadOnlyDictionary<string, string?> Bearer(
        string accessToken,
        IReadOnlyDictionary<string, string?>? headers = null
    )
    {
        var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (headers != null)
        {
            foreach (var pair in headers)
            {
                result[pair.Key] = pair.Value;
            }
        }

        if (!result.ContainsKey("Authorization"))
        {
            result["Authorization"] = "Bearer " + accessToken;
        }

        return result;
    }

    /// <summary>Express Mode sends the API key and does not add a bearer token.</summary>
    public static IReadOnlyDictionary<string, string?> Express(
        string apiKey,
        IReadOnlyDictionary<string, string?>? headers = null
    )
    {
        var result = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (headers != null)
        {
            foreach (var pair in headers)
            {
                result[pair.Key] = pair.Value;
            }
        }

        result["x-goog-api-key"] = apiKey;
        return result;
    }
}

/// <summary>Vertex settings. The default route stays compatible with the regional <c>v1</c> publisher URL.</summary>
public sealed class VertexOptions : GoogleOptions
{
    /// <summary>
    /// Creates Vertex options. An empty <see cref="GoogleOptions.BaseUrl"/> is replaced with the regional publisher host.
    /// </summary>
    public VertexOptions()
    {
        UseBearerToken = true;
        ApiKeyEnvironmentVariable = "GOOGLE_VERTEX_API_KEY";
        BaseUrl = string.Empty;
        UserAgent = "ai-sdk-google-vertex/" + Operations.AiSdkVersion.Version;
    }

    /// <summary>GCP project id.</summary>
    public string Project { get; set; } = string.Empty;

    /// <summary>Vertex location. One DNS label.</summary>
    public string Region { get; set; } = "us-central1";

    /// <summary>
    /// When true, URLs follow the upstream host rules (<c>global</c>, <c>eu</c>, <c>us</c>, Express Mode, <c>v1beta1</c>).
    /// The default keeps the regional <c>v1</c> publisher URL.
    /// </summary>
    public bool UpstreamRoutes { get; set; }

    /// <summary>
    /// Returns a bearer token. Called once per request when <see cref="GoogleOptions.ApiKey"/> is empty.
    /// A caller-supplied Authorization header wins over the generated token.
    /// </summary>
    public Func<CancellationToken, Task<string>>? GenerateAuthToken { get; set; }

    /// <summary>
    /// Authentication options for Application Default Credentials. Used only by
    /// <see cref="GoogleVertexNode.CreateGoogleVertex(VertexOptions, HttpMessageHandler)"/>. Maps to <c>googleAuthOptions</c>.
    /// </summary>
    public GoogleAuthOptions? GoogleAuthOptions { get; set; }

    /// <summary>
    /// The service account that <see cref="GoogleVertexEdge"/> signs in with. When null, it is read from the environment.
    /// Maps to <c>googleCredentials</c>.
    /// </summary>
    public GoogleCredentials? GoogleCredentials { get; set; }

    /// <summary>Settings for downloading remote files that a tool result returns. Maps to <c>toolResultDownloads</c>.</summary>
    public ToolResultDownloads? ToolResultDownloads { get; set; }

    /// <summary>
    /// Transport for untrusted file URLs in tool results, without provider authentication. Null uses the runtime transport.
    /// Upstream forwards the one <c>fetch</c> option. A .NET provider authenticates through its <see cref="HttpClient"/> handler,
    /// so the raw transport is a separate option.
    /// </summary>
    public Vercel.AI.Util.DownloadFetch? DownloadFetch { get; set; }

    /// <summary>Returns a copy. The provider changes the copy, so the options the caller passed in are left as they were.</summary>
    public VertexOptions Copy()
    {
        var copy = new VertexOptions
        {
            BatchResultDownloads = BatchResultDownloads,
            BaseUrl = BaseUrl,
            ApiKey = ApiKey,
            ApiKeyEnvironmentVariable = ApiKeyEnvironmentVariable,
            UseBearerToken = UseBearerToken,
            UserAgent = UserAgent,
            GenerateId = GenerateId,
            EmbeddingProviderOptions = EmbeddingProviderOptions,
            Project = Project,
            Region = Region,
            UpstreamRoutes = UpstreamRoutes,
            GenerateAuthToken = GenerateAuthToken,
            GoogleAuthOptions = GoogleAuthOptions,
            GoogleCredentials = GoogleCredentials,
            ToolResultDownloads = ToolResultDownloads,
            DownloadFetch = DownloadFetch,
            WebSocket = WebSocket,
            FinishGraceMs = FinishGraceMs,
        };
        foreach (var pair in Headers)
        {
            copy.Headers[pair.Key] = pair.Value;
        }

        return copy;
    }
}

/// <summary>Google Vertex AI provider.</summary>
public sealed class GoogleVertexProvider : GoogleProvider
{
    /// <summary>Creates a Vertex provider.</summary>
    public GoogleVertexProvider(HttpClient httpClient, VertexOptions? options = null)
        : base(httpClient, Prepare(options), "google.vertex.chat")
    {
        Vertex = (VertexOptions)Options;
    }

    /// <summary>Vertex options.</summary>
    public VertexOptions Vertex { get; }

    /// <summary>Tool-result file downloads. The size limit defaults to 7 MiB. Direct Google Cloud Storage URLs are forwarded.</summary>
    internal override GoogleToolResultDownloadSettings? ToolResultDownloadSettings =>
        new GoogleToolResultDownloadSettings(
            Vertex.ToolResultDownloads?.MaxBytes ?? 7L * 1024 * 1024,
            true,
            Vertex.DownloadFetch
        );

    /// <summary>Vertex models read any http(s) URL and Google Cloud Storage URLs themselves.</summary>
    internal override IReadOnlyDictionary<string, string> GetSupportedUrls(
        string? modelId,
        bool? includeExternalUrls = null
    )
    {
        return new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["*"] = "^https?://.*\\z|^gs://.*\\z",
        };
    }

    /// <summary>Creates a provider.</summary>
    public static GoogleVertexProvider Create(
        VertexOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new GoogleVertexProvider(client, options);
    }

    /// <summary>Returns null: the Vertex provider has no Files API.</summary>
    public override Operations.IFileStore? FileStore()
    {
        return null;
    }

    /// <summary>Throws because the JavaScript provider function rejects <c>new</c>.</summary>
    public ILanguageModel New(string modelId)
    {
        throw new InvalidOperationException(
            "The Google Vertex AI model function cannot be called with the new keyword."
        );
    }

    /// <summary>Tuned <c>endpoints/</c> models reject Express Mode and omit <c>/publishers/google</c>.</summary>
    public override ILanguageModel LanguageModel(string modelId)
    {
        if (
            Vertex.UpstreamRoutes
            && Options.ApiKey is not null
            && GoogleVertexEndpoints.IsEndpointModel(modelId)
        )
        {
            throw new InvalidOperationException(
                "Google Vertex tuned models do not support Express Mode API keys. Use standard Google Cloud credentials instead."
            );
        }

        return base.LanguageModel(modelId);
    }

    /// <summary>Interactions use the location resource and reject Express Mode.</summary>
    public override ILanguageModel Interactions(string modelId)
    {
        if (Vertex.UpstreamRoutes && Options.ApiKey is not null)
        {
            throw new InvalidOperationException(
                "Google Vertex interactions models do not support Express Mode API keys. Use standard Google Cloud credentials instead."
            );
        }

        return base.Interactions(modelId);
    }

    /// <summary>Interactions use the location resource and reject Express Mode.</summary>
    public override ILanguageModel Interactions(GoogleInteractionsAgent agent)
    {
        if (Vertex.UpstreamRoutes && Options.ApiKey is not null)
        {
            throw new InvalidOperationException(
                "Google Vertex interactions models do not support Express Mode API keys. Use standard Google Cloud credentials instead."
            );
        }

        return base.Interactions(agent);
    }

    /// <summary>
    /// Decision models use the location resource (<c>.../locations/{location}/decisions</c>) and reject Express Mode.
    /// The provider id is <c>google.vertex.decision</c>. Maps to <c>decisionModel</c>.
    /// </summary>
    public override GoogleDecisionModel DecisionModel(string modelId)
    {
        if (Vertex.UpstreamRoutes && Options.ApiKey is not null)
        {
            throw new InvalidOperationException(
                "Google Vertex decision models do not support Express Mode API keys. Use standard Google Cloud credentials instead."
            );
        }

        // The Decisions API is a location-scoped resource, so the base URL has no /publishers/google suffix.
        const string suffix = "/publishers/google";
        var baseUrl = Options.BaseUrl;
        if (baseUrl.EndsWith(suffix, StringComparison.Ordinal))
        {
            baseUrl = baseUrl.Substring(0, baseUrl.Length - suffix.Length);
        }

        return new GoogleDecisionModel(this, modelId, "google.vertex.decision", baseUrl);
    }

    /// <summary>Vertex image models call the Gemini image endpoint. The provider id is <c>google.vertex.image</c>.</summary>
    public override IImageModel ImageModel(string modelId)
    {
        return new GoogleVertexImageModel(this, modelId);
    }

    /// <summary>Vertex embedding models use <c>:predict</c>, or <c>:embedContent</c> for <c>gemini-embedding-2</c>.</summary>
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        return new GoogleVertexEmbeddingModel(this, modelId);
    }

    /// <summary>Chirp speech models use Cloud Text-to-Speech. Gemini speech models use generateContent.</summary>
    public override ISpeechModel SpeechModel(string modelId)
    {
        var config = GoogleVertexModelMatrix.GetGoogleVertexRequestConfig(modelId);
        if (config.Speech!.Api == GoogleVertexModelApi.CloudTts)
        {
            if (Vertex.UpstreamRoutes && Options.ApiKey is not null)
            {
                throw new InvalidOperationException(
                    "Google Vertex Chirp speech models do not support Express Mode API keys. Use standard Google Cloud credentials instead."
                );
            }

            return new GoogleVertexCloudSpeechModel(this, modelId);
        }

        return new GoogleSpeechModel(this, modelId!);
    }

    /// <summary>Gemini transcription ids use generateContent. Other ids use Cloud Speech-to-Text.</summary>
    public override ITranscriptionModel TranscriptionModel(string modelId)
    {
        if (Vertex.UpstreamRoutes && Options.ApiKey is not null)
        {
            throw new InvalidOperationException(
                "Google Vertex transcription models do not support Express Mode API keys. Use standard Google Cloud credentials instead."
            );
        }

        var config = GoogleVertexModelMatrix.GetGoogleVertexRequestConfig(modelId!).Transcription!;
        var gemini = config.Api == GoogleVertexModelApi.Gemini;

        // Speech-to-Text and the Live API use a separate regional host, so the location is validated even with a custom base URL.
        if (!gemini || config.Live)
        {
            GoogleVertexEndpoints.RequireLabel(Vertex.Region, "location");
        }

        if (gemini)
        {
            return new GoogleVertexGeminiTranscriptionModel(this, modelId!);
        }

        return new GoogleVertexSpeechTranscriptionModel(this, modelId!);
    }

    /// <summary>Creates a video model. The provider id is <c>google.vertex.video</c>.</summary>
    public override IVideoModel VideoModel(string modelId)
    {
        return new GoogleVertexVideoModel(this, modelId);
    }

    /// <summary>Uses <see cref="VertexOptions.GenerateAuthToken"/> unless an API key is set.</summary>
    private protected override Task<string> BearerTokenAsync(CancellationToken cancellationToken)
    {
        if (Vertex.GenerateAuthToken != null && Options.ApiKey is null)
        {
            return Vertex.GenerateAuthToken(cancellationToken);
        }

        return base.BearerTokenAsync(cancellationToken);
    }

    private static VertexOptions Prepare(VertexOptions? options)
    {
        options = options?.Copy() ?? new VertexOptions();
        options.UseBearerToken = true;
        if (string.IsNullOrEmpty(options.Project))
        {
            options.Project = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_PROJECT")
                ?? string.Empty;
        }

        if (!string.IsNullOrEmpty(options.BaseUrl))
        {
            options.BaseUrl = options.BaseUrl.TrimEnd('/');
            return options;
        }

        var express = options.UpstreamRoutes && options.ApiKey is not null;
        if (
            !express
            && options.Region != null
            && !HostnameParts.IsValidHostnamePart(options.Region)
        )
        {
            throw new ArgumentException(
                "A Vertex location must be a single DNS label.",
                nameof(VertexOptions.Region)
            );
        }

        if (string.IsNullOrEmpty(options.Region))
        {
            options.Region = Environment.GetEnvironmentVariable("GOOGLE_VERTEX_LOCATION")
                ?? "us-central1";
        }

        if (options.UpstreamRoutes)
        {
            options.BaseUrl = GoogleVertexEndpoints.GeminiBaseUrl(
                options.Project,
                options.Region,
                null,
                express,
                false
            );
            if (express)
            {
                options.UseBearerToken = false;
            }

            return options;
        }

        if (!HostnameParts.IsValidHostnamePart(options.Region))
        {
            throw new ArgumentException(
                "A Vertex location must be a single DNS label.",
                nameof(VertexOptions.Region)
            );
        }

        options.BaseUrl =
            "https://"
            + options.Region
            + "-aiplatform.googleapis.com/v1/projects/"
            + options.Project
            + "/locations/"
            + options.Region
            + "/publishers/google";
        return options;
    }
}
