// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

namespace Vercel.AI.Google;

/// <summary>API that serves a Vertex AI model. Maps to the <c>api</c> cells of the matrices.</summary>
internal enum GoogleVertexModelApi
{
    /// <summary>Upstream <c>'gemini'</c>.</summary>
    Gemini,

    /// <summary>Upstream <c>'imagen'</c>.</summary>
    Imagen,

    /// <summary>Upstream <c>'cloud-tts'</c>.</summary>
    CloudTts,

    /// <summary>Upstream <c>'cloud-speech'</c>.</summary>
    CloudSpeech,
}

/// <summary>Method an embedding model is called with.</summary>
internal enum GoogleVertexEmbeddingEndpoint
{
    /// <summary>Upstream <c>'predict'</c>.</summary>
    Predict,

    /// <summary>Upstream <c>'embedContent'</c>.</summary>
    EmbedContent,
}

/// <summary>Upstream <c>VertexRequestConfig.language</c>.</summary>
internal sealed record GoogleVertexLanguageRequestConfig(bool Endpoint, int? MaxOutputTokens);

/// <summary>Upstream <c>VertexRequestConfig.image</c>.</summary>
internal sealed record GoogleVertexImageRequestConfig(bool Gemini);

/// <summary>Upstream <c>VertexRequestConfig.embedding</c>.</summary>
internal sealed record GoogleVertexEmbeddingRequestConfig(
    GoogleVertexEmbeddingEndpoint Endpoint,
    int MaxEmbeddingsPerCall
);

/// <summary>Upstream <c>VertexRequestConfig.speech</c>.</summary>
internal sealed record GoogleVertexSpeechRequestConfig(GoogleVertexModelApi Api);

/// <summary>Upstream <c>VertexRequestConfig.transcription</c>.</summary>
internal sealed record GoogleVertexTranscriptionRequestConfig(GoogleVertexModelApi Api, bool Live);

/// <summary>Request settings of a Vertex AI model. Maps to <c>VertexRequestConfig</c>.</summary>
internal sealed record VertexRequestConfig
{
    public GoogleVertexLanguageRequestConfig? Language { get; init; }

    public GoogleVertexImageRequestConfig? Image { get; init; }

    public GoogleVertexEmbeddingRequestConfig? Embedding { get; init; }

    public GoogleVertexSpeechRequestConfig? Speech { get; init; }

    public GoogleVertexTranscriptionRequestConfig? Transcription { get; init; }
}

/// <summary>A Gemini model on Vertex AI extends a model of the Google provider. Maps to <c>GoogleVertexLanguageModelRow</c>.</summary>
internal sealed record GoogleVertexLanguageModelRow(string GoogleModelId);

/// <summary>Maps to <c>GoogleVertexImageModelRow</c>. When not <c>Documented</c>, file and mask input are unknown.</summary>
internal sealed record GoogleVertexImageModelRow(
    bool Documented,
    GoogleVertexModelApi Api,
    IReadOnlyList<string> AspectRatios
);

/// <summary>Maps to <c>GoogleVertexEmbeddingModelRow</c>.</summary>
internal sealed record GoogleVertexEmbeddingModelRow(
    GoogleVertexEmbeddingEndpoint Endpoint,
    int MaxEmbeddingsPerCall,
    bool Multimodal,
    int DefaultDimensions
);

/// <summary>Maps to <c>GoogleVertexVideoModelRow</c>.</summary>
internal sealed record GoogleVertexVideoModelRow(bool GenerateAudio);

/// <summary>Maps to <c>GoogleVertexSpeechModelRow</c>.</summary>
internal sealed record GoogleVertexSpeechModelRow(
    GoogleVertexModelApi Api,
    bool Instructions,
    bool MultiSpeaker,
    ModelCapability SpeechMetadata,
    ModelCapability Turns
);

/// <summary>Maps to <c>GoogleVertexTranscriptionModelRow</c>. <c>Live</c> is upstream <c>mode: 'live'</c>.</summary>
internal sealed record GoogleVertexTranscriptionModelRow(
    GoogleVertexModelApi Api,
    bool Live,
    bool Duration,
    ModelCapability Segments,
    string? WordTimestamps,
    string? LanguageDetection
);

/// <summary>Maps to <c>GoogleVertexAnthropicModelRow</c>. Not <c>Documented</c> keeps an id out of the catalog.</summary>
internal sealed record GoogleVertexAnthropicModelRow(
    bool Documented,
    ModelCapability Image,
    ModelCapability ObjectGeneration,
    ModelCapability Tools,
    ModelCapability ToolStreaming,
    ModelCapability ComputerUse
);

/// <summary>Maps to <c>GoogleVertexXaiModelRow</c>.</summary>
internal sealed record GoogleVertexXaiModelRow(bool Reasoning);

/// <summary>Maps to <c>GoogleVertexMaasModelRow</c>. A null <c>MaxOutputTokens</c> applies no limit.</summary>
internal sealed record GoogleVertexMaasModelRow(string Publisher, int? MaxOutputTokens);

/// <summary>
/// The model matrices of the Vertex AI provider: model ids by capability. Every listed model fills in every cell, and
/// nothing in a row is derived from the model id. Maps to <c>google-vertex-model-matrix.ts</c>.
/// </summary>
internal static class GoogleVertexModelMatrix
{
    private static readonly ModelCapability Yes = ModelCapability.Supported;
    private static readonly ModelCapability No = ModelCapability.Unsupported;
    private static readonly ModelCapability Unknown = ModelCapability.Unknown;

    private static readonly ModelCapability s_requiresGemini38Tts = ModelCapability.When(
        "Requires Gemini 3.8 TTS."
    );

    private static readonly ModelCapability s_requiresWordTimestamps = ModelCapability.When(
        "Requires word timestamps."
    );

    /// <summary>Listed Gemini models are called by model id, not through an endpoint. Maps to <c>listedLanguageRequestConfig</c>.</summary>
    public static readonly GoogleVertexLanguageRequestConfig ListedLanguageRequestConfig = new(
        false,
        null
    );

    /// <summary>Request settings for embedding model ids that are not listed. Maps to <c>unlistedEmbeddingModel</c>.</summary>
    private static readonly GoogleVertexEmbeddingRequestConfig s_unlistedEmbeddingModel = new(
        GoogleVertexEmbeddingEndpoint.Predict,
        250
    );

    /// <summary>Gemini language models. Maps to <c>languageModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexLanguageModelRow
    > LanguageModelDefinitions = new Dictionary<string, GoogleVertexLanguageModelRow>(
        StringComparer.Ordinal
    )
    {
        ["gemini-nano-banana-2.1"] = new("gemini-nano-banana-2.1"),
        ["gemini-4-argon"] = new("gemini-4-argon"),
        ["gemini-4-carbon"] = new("gemini-4-carbon"),
        ["gemini-4-hydrogen"] = new("gemini-4-hydrogen"),
        ["gemini-helium"] = new("gemini-helium"),
        ["gemini-4-neon"] = new("gemini-4-neon"),
        ["gemini-3.8-flash"] = new("gemini-3.8-flash"),
        ["gemini-3.7-flash"] = new("gemini-3.7-flash"),
        ["gemini-3.6-flash"] = new("gemini-3.6-flash"),
        ["gemini-3.5-flash"] = new("gemini-3.5-flash"),
        ["gemini-3.5-flash-lite"] = new("gemini-3.5-flash-lite"),
        ["gemini-2.5-pro"] = new("gemini-2.5-pro"),
        ["gemini-2.5-flash"] = new("gemini-2.5-flash"),
        ["gemini-2.5-flash-lite"] = new("gemini-2.5-flash-lite"),
        ["gemini-2.0-flash-lite"] = new("gemini-2.0-flash-lite"),
        ["gemini-2.0-flash"] = new("gemini-2.0-flash"),
        ["gemini-2.0-flash-001"] = new("gemini-2.0-flash-001"),
        ["gemini-1.5-flash"] = new("gemini-1.5-flash"),
        ["gemini-1.5-flash-001"] = new("gemini-1.5-flash-001"),
        ["gemini-1.5-flash-002"] = new("gemini-1.5-flash-002"),
        ["gemini-1.5-pro"] = new("gemini-1.5-pro"),
        ["gemini-1.5-pro-001"] = new("gemini-1.5-pro-001"),
        ["gemini-1.5-pro-002"] = new("gemini-1.5-pro-002"),
        ["gemini-1.0-pro-001"] = new("gemini-1.0-pro-001"),
        ["gemini-1.0-pro-vision-001"] = new("gemini-1.0-pro-vision-001"),
        ["gemini-1.0-pro"] = new("gemini-1.0-pro"),
        ["gemini-1.0-pro-002"] = new("gemini-1.0-pro-002"),
        ["gemini-2.0-flash-lite-preview-02-05"] = new("gemini-2.0-flash-lite-preview-02-05"),
        ["gemini-2.5-flash-preview-09-2025"] = new("gemini-2.5-flash-preview-09-2025"),
        ["gemini-3-pro-preview"] = new("gemini-3-pro-preview"),
        ["gemini-3-pro-image-preview"] = new("gemini-3-pro-image-preview"),
        ["gemini-3-flash-preview"] = new("gemini-3-flash-preview"),
        ["gemini-3.1-pro-preview"] = new("gemini-3.1-pro-preview"),
        ["gemini-3.1-flash-image-preview"] = new("gemini-3.1-flash-image-preview"),
        ["gemini-3.1-flash-lite-preview"] = new("gemini-3.1-flash-lite-preview"),
        ["gemini-2.0-pro-exp-02-05"] = new("gemini-2.0-pro-exp-02-05"),
        ["gemini-2.0-flash-exp"] = new("gemini-2.0-flash-exp"),
    };

    /// <summary>Image models. Maps to <c>imageModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexImageModelRow
    > ImageModelDefinitions = new Dictionary<string, GoogleVertexImageModelRow>(
        StringComparer.Ordinal
    )
    {
        ["gemini-2.5-flash-image"] = new(
            true,
            GoogleVertexModelApi.Gemini,
            ["1:1", "2:3", "3:2", "3:4", "4:3", "4:5", "5:4", "9:16", "16:9", "21:9"]
        ),
        ["gemini-3-pro-image-preview"] = new(
            true,
            GoogleVertexModelApi.Gemini,
            ["1:1", "2:3", "3:2", "3:4", "4:3", "4:5", "5:4", "9:16", "16:9", "21:9"]
        ),
        ["gemini-3.1-flash-image-preview"] = new(
            true,
            GoogleVertexModelApi.Gemini,
            ["1:1", "2:3", "3:2", "3:4", "4:3", "4:5", "5:4", "9:16", "16:9", "21:9"]
        ),
        ["gemini-nano-banana-2.1"] = new(
            true,
            GoogleVertexModelApi.Gemini,
            [
                "1:1",
                "2:3",
                "3:2",
                "3:4",
                "4:3",
                "4:5",
                "5:4",
                "9:16",
                "16:9",
                "21:9",
                "1:8",
                "8:1",
                "1:4",
                "4:1",
            ]
        ),
    };

    /// <summary>Embedding models. Maps to <c>embeddingModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexEmbeddingModelRow
    > EmbeddingModelDefinitions = new Dictionary<string, GoogleVertexEmbeddingModelRow>(
        StringComparer.Ordinal
    )
    {
        ["textembedding-gecko"] = new(GoogleVertexEmbeddingEndpoint.Predict, 250, false, 768),
        ["textembedding-gecko@001"] = new(GoogleVertexEmbeddingEndpoint.Predict, 250, false, 768),
        ["textembedding-gecko@003"] = new(GoogleVertexEmbeddingEndpoint.Predict, 250, false, 768),
        ["textembedding-gecko-multilingual"] = new(
            GoogleVertexEmbeddingEndpoint.Predict,
            250,
            false,
            768
        ),
        ["textembedding-gecko-multilingual@001"] = new(
            GoogleVertexEmbeddingEndpoint.Predict,
            250,
            false,
            768
        ),
        ["text-multilingual-embedding-002"] = new(
            GoogleVertexEmbeddingEndpoint.Predict,
            250,
            false,
            768
        ),
        ["text-embedding-004"] = new(GoogleVertexEmbeddingEndpoint.Predict, 250, false, 768),
        ["text-embedding-005"] = new(GoogleVertexEmbeddingEndpoint.Predict, 250, false, 768),
        ["gemini-embedding-001"] = new(GoogleVertexEmbeddingEndpoint.Predict, 250, false, 3072),
        ["gemini-embedding-2"] = new(GoogleVertexEmbeddingEndpoint.EmbedContent, 1, true, 3072),
        ["gemini-embedding-2-preview"] = new(
            GoogleVertexEmbeddingEndpoint.EmbedContent,
            1,
            true,
            3072
        ),
    };

    /// <summary>Video models. Maps to <c>videoModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexVideoModelRow
    > VideoModelDefinitions = new Dictionary<string, GoogleVertexVideoModelRow>(
        StringComparer.Ordinal
    )
    {
        ["veo-2.0-generate-preview"] = new(false),
        ["veo-2.0-generate-exp"] = new(false),
        ["veo-2.0-generate-001"] = new(false),
        ["veo-3.0-generate-001"] = new(true),
        ["veo-3.0-fast-generate-001"] = new(true),
        ["veo-3.0-generate-preview"] = new(true),
        ["veo-3.0-fast-generate-preview"] = new(true),
        ["veo-3.1-generate-001"] = new(true),
        ["veo-3.1-fast-generate-001"] = new(true),
        ["veo-3.1-generate-preview"] = new(true),
        ["veo-3.1-fast-generate-preview"] = new(true),
    };

    /// <summary>Speech models. Maps to <c>speechModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexSpeechModelRow
    > SpeechModelDefinitions = new Dictionary<string, GoogleVertexSpeechModelRow>(
        StringComparer.Ordinal
    )
    {
        ["gemini-2.5-flash-tts"] = new(
            GoogleVertexModelApi.Gemini,
            true,
            true,
            s_requiresGemini38Tts,
            s_requiresGemini38Tts
        ),
        ["gemini-2.5-pro-tts"] = new(
            GoogleVertexModelApi.Gemini,
            true,
            true,
            s_requiresGemini38Tts,
            s_requiresGemini38Tts
        ),
        ["gemini-2.5-flash-lite-preview-tts"] = new(
            GoogleVertexModelApi.Gemini,
            true,
            true,
            s_requiresGemini38Tts,
            s_requiresGemini38Tts
        ),
        ["gemini-3.1-flash-tts-preview"] = new(
            GoogleVertexModelApi.Gemini,
            true,
            true,
            s_requiresGemini38Tts,
            s_requiresGemini38Tts
        ),
        ["chirp-3-hd"] = new(GoogleVertexModelApi.CloudTts, false, false, No, No),
    };

    /// <summary>Transcription models. Maps to <c>transcriptionModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexTranscriptionModelRow
    > TranscriptionModelDefinitions = new Dictionary<string, GoogleVertexTranscriptionModelRow>(
        StringComparer.Ordinal
    )
    {
        ["chirp_2"] = new(
            GoogleVertexModelApi.CloudSpeech,
            false,
            true,
            s_requiresWordTimestamps,
            "Available with a potential quality and speed tradeoff",
            "Auto detection with `['auto']`"
        ),
        ["chirp_3"] = new(
            GoogleVertexModelApi.CloudSpeech,
            false,
            true,
            s_requiresWordTimestamps,
            "Available with a potential transcription quality tradeoff",
            "Auto detection with `['auto']`"
        ),
        ["telephony"] = new(
            GoogleVertexModelApi.CloudSpeech,
            false,
            true,
            s_requiresWordTimestamps,
            "Available",
            "Explicit supported language codes, with alternative language detection support"
        ),
        ["gemini-3.5-transcribe"] = new(
            GoogleVertexModelApi.Gemini,
            false,
            false,
            s_requiresWordTimestamps,
            null,
            null
        ),
        ["gemini-3.5-transcribe-live"] = new(
            GoogleVertexModelApi.Gemini,
            true,
            false,
            No,
            null,
            null
        ),
    };

    /// <summary>Anthropic models on Vertex AI. Maps to <c>anthropicModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexAnthropicModelRow
    > AnthropicModelDefinitions = new Dictionary<string, GoogleVertexAnthropicModelRow>(
        StringComparer.Ordinal
    )
    {
        ["claude-fable-5-1"] = new(true, Yes, Yes, Yes, Yes, Yes),
        ["claude-fable-5-2"] = new(true, Yes, Yes, Yes, Yes, Yes),
        ["claude-3-7-sonnet@20250219"] = new(true, Yes, Yes, Yes, Yes, Yes),
        ["claude-3-5-sonnet-v2@20241022"] = new(true, Yes, Yes, Yes, Yes, Yes),
        ["claude-3-5-sonnet@20240620"] = new(true, Yes, Yes, Yes, Yes, No),
        ["claude-3-5-haiku@20241022"] = new(true, No, Yes, Yes, Yes, No),
        ["claude-3-sonnet@20240229"] = new(true, Yes, Yes, Yes, Yes, No),
        ["claude-3-haiku@20240307"] = new(true, Yes, Yes, Yes, Yes, No),
        ["claude-3-opus@20240229"] = new(true, Yes, Yes, Yes, Yes, No),
        ["claude-fable-5"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-haiku-5-5"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-4-1@20250805"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-4-5@20251101"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-4-6"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-4-7"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-4-8"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-4@20250514"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-5"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-5-5"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-opus-5-6"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-sonnet-4-5@20250929"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-sonnet-4-6"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-sonnet-4@20250514"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-sonnet-5"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-sonnet-5-5"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
        ["claude-sonnet-5-6"] = new(false, Unknown, Unknown, Unknown, Unknown, Unknown),
    };

    /// <summary>xAI models on Vertex AI. Maps to <c>xaiModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexXaiModelRow
    > XaiModelDefinitions = new Dictionary<string, GoogleVertexXaiModelRow>(StringComparer.Ordinal)
    {
        ["xai/grok-4.20-reasoning"] = new(true),
        ["xai/grok-4.20-non-reasoning"] = new(false),
        ["xai/grok-4.1-fast-reasoning"] = new(true),
        ["xai/grok-4.1-fast-non-reasoning"] = new(false),
    };

    /// <summary>Model as a Service (MaaS) models on Vertex AI. Maps to <c>maasModelDefinitions</c>.</summary>
    public static readonly IReadOnlyDictionary<
        string,
        GoogleVertexMaasModelRow
    > MaasModelDefinitions = new Dictionary<string, GoogleVertexMaasModelRow>(
        StringComparer.Ordinal
    )
    {
        ["deepseek-ai/deepseek-r1-0528-maas"] = new("DeepSeek", null),
        ["deepseek-ai/deepseek-v3.1-maas"] = new("DeepSeek", null),
        ["deepseek-ai/deepseek-v3.2-maas"] = new("DeepSeek", null),
        ["openai/gpt-oss-120b-maas"] = new("OpenAI", null),
        ["openai/gpt-oss-20b-maas"] = new("OpenAI", null),
        ["meta/llama-4-maverick-17b-128e-instruct-maas"] = new("Meta", 8192),
        ["meta/llama-4-scout-17b-16e-instruct-maas"] = new("Meta", 8192),
        ["minimax/minimax-m2-maas"] = new("MiniMax", null),
        ["qwen/qwen3-coder-480b-a35b-instruct-maas"] = new("Qwen", null),
        ["qwen/qwen3-next-80b-a3b-instruct-maas"] = new("Qwen", null),
        ["qwen/qwen3-next-80b-a3b-thinking-maas"] = new("Qwen", null),
        ["moonshotai/kimi-k2-thinking-maas"] = new("Moonshot", null),
    };

    /// <summary>
    /// Request settings for a model id, per operation. A listed id uses its row. Every other id uses the fallback for
    /// unlisted ids. Maps to <c>getGoogleVertexRequestConfig</c>.
    /// </summary>
    public static VertexRequestConfig GetGoogleVertexRequestConfig(string modelId)
    {
        // A null id keeps the behavior of an unlisted id. The model constructors and requests report it.
        modelId ??= string.Empty;
        var maas = FindRow(MaasModelDefinitions, modelId);
        var image = FindRow(ImageModelDefinitions, modelId) ?? GetUnlistedImageModelRow(modelId);
        var embedding = FindRow(EmbeddingModelDefinitions, modelId);
        var speech = FindRow(SpeechModelDefinitions, modelId);
        var transcription = FindRow(TranscriptionModelDefinitions, modelId);

        return new VertexRequestConfig
        {
            Language =
                maas != null ? new(false, maas.MaxOutputTokens)
                : FindRow(LanguageModelDefinitions, modelId) != null ? ListedLanguageRequestConfig
                : GetUnlistedLanguageRequestConfig(modelId),
            Image = new(image.Api == GoogleVertexModelApi.Gemini),
            Embedding =
                embedding != null
                    ? new(embedding.Endpoint, embedding.MaxEmbeddingsPerCall)
                    : s_unlistedEmbeddingModel,
            Speech = new(speech?.Api ?? GetUnlistedSpeechApi(modelId)),
            Transcription =
                transcription != null
                    ? new(transcription.Api, transcription.Live)
                    : GetUnlistedTranscriptionRequestConfig(modelId),
        };
    }

    /// <summary>The row of a listed model id, otherwise null. Maps to <c>findRow</c>.</summary>
    public static TRow? FindRow<TRow>(IReadOnlyDictionary<string, TRow> definitions, string modelId)
        where TRow : class
    {
        return definitions.TryGetValue(modelId, out var row) ? row : null;
    }

    // Fallback for model ids that are not listed in a matrix, such as new models, tuned models, and endpoints. This is
    // the only place that derives anything from the model id, so that new models keep working before they are listed.

    /// <summary>Maps to <c>getUnlistedImageModelRow</c>.</summary>
    public static GoogleVertexImageModelRow GetUnlistedImageModelRow(string modelId)
    {
        return new(
            false,
            modelId.StartsWith("gemini-", StringComparison.Ordinal)
                ? GoogleVertexModelApi.Gemini
                : GoogleVertexModelApi.Imagen,
            []
        );
    }

    private static GoogleVertexLanguageRequestConfig GetUnlistedLanguageRequestConfig(
        string modelId
    )
    {
        return new(modelId.StartsWith("endpoints/", StringComparison.Ordinal), null);
    }

    private static GoogleVertexModelApi GetUnlistedSpeechApi(string modelId)
    {
        return modelId.StartsWith("chirp", StringComparison.Ordinal)
            ? GoogleVertexModelApi.CloudTts
            : GoogleVertexModelApi.Gemini;
    }

    private static GoogleVertexTranscriptionRequestConfig GetUnlistedTranscriptionRequestConfig(
        string modelId
    )
    {
        return new(
            modelId.StartsWith("gemini", StringComparison.Ordinal)
                ? GoogleVertexModelApi.Gemini
                : GoogleVertexModelApi.CloudSpeech,
            modelId.IndexOf("-live", StringComparison.Ordinal) >= 0
        );
    }
}
