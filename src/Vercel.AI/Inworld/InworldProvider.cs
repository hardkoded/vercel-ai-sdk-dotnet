// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Microsoft.Extensions.DependencyInjection;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Inworld;

/// <summary>
/// Inworld provider. Maps to <c>createInworld</c> in <c>inworld-provider.ts</c>. The API key is the Base64 credential
/// copied from the Inworld Portal and is sent verbatim as <c>Authorization: Basic</c>.
/// </summary>
public sealed class InworldProvider : OpenAICompatibleProvider
{
    /// <summary>Provider id.</summary>
    public const string ProviderId = "inworld";

    /// <summary>Default API origin.</summary>
    public const string DefaultBaseUrl = "https://api.inworld.ai";

    /// <summary>Key of the Inworld entry in provider options.</summary>
    public const string ProviderOptionsKey = "inworld";

    /// <summary>Default transcription model id. Maps to <c>DEFAULT_TRANSCRIPTION_MODEL_ID</c>.</summary>
    public const string DefaultTranscriptionModelId = "inworld/inworld-stt-1";

    /// <summary>Creates a provider.</summary>
    public InworldProvider(HttpClient httpClient, OpenAICompatibleOptions? options = null)
        : base(Prepare(options), httpClient) { }

    /// <summary>Schema of an Inworld error body. Maps to <c>inworldErrorDataSchema</c>: a gRPC-style <c>{ code, message, details }</c>.</summary>
    public static JsonObject ErrorSchema { get; } =
        new JsonObject
        {
            ["type"] = "object",
            ["properties"] = new JsonObject
            {
                ["code"] = new JsonObject { ["type"] = new JsonArray("number", "null") },
                ["message"] = new JsonObject { ["type"] = new JsonArray("string", "null") },
                ["details"] = new JsonObject { ["type"] = new JsonArray("array", "null") },
            },
        };

    /// <inheritdoc />
    public override ILanguageModel LanguageModel(string modelId)
    {
        throw new NoSuchModelError(
            modelId,
            "languageModel",
            "Inworld does not provide language models through this package"
        );
    }

    /// <inheritdoc />
    public override IEmbeddingModel EmbeddingModel(string modelId)
    {
        throw new NoSuchModelError(
            modelId,
            "embeddingModel",
            "Inworld does not provide embedding models"
        );
    }

    /// <inheritdoc />
    public override IImageModel ImageModel(string modelId)
    {
        throw new NoSuchModelError(modelId, "imageModel", "Inworld does not provide image models");
    }

    /// <summary>Creates a model for speech generation.</summary>
    public ISpeechModel Speech(string modelId)
    {
        return SpeechModel(modelId);
    }

    /// <summary>
    /// Call form of the provider, <c>provider('inworld-tts-2')</c> upstream. C# has no callable objects, so it is a method.
    /// </summary>
    public InworldProviderCallResult Call(string modelId)
    {
        return new InworldProviderCallResult((InworldSpeechModel)SpeechModel(modelId));
    }

    /// <summary>Creates a model for transcription. Defaults to <c>inworld/inworld-stt-1</c>.</summary>
    public ITranscriptionModel Transcription(string? modelId = null)
    {
        return TranscriptionModel(modelId ?? DefaultTranscriptionModelId);
    }

    /// <summary>Creates a provider.</summary>
    public static new InworldProvider Create(
        OpenAICompatibleOptions? options = null,
        HttpMessageHandler? handler = null
    )
    {
        var client = handler is null
            ? new HttpClient()
            : new HttpClient(handler, disposeHandler: false);
        return new InworldProvider(client, options);
    }

    /// <inheritdoc />
    public override ISpeechModel SpeechModel(string modelId) =>
        new InworldSpeechModel(this, modelId);

    /// <inheritdoc />
    public override ITranscriptionModel TranscriptionModel(string modelId) =>
        new InworldTranscriptionModel(
            this,
            string.IsNullOrEmpty(modelId) ? DefaultTranscriptionModelId : modelId
        );

    /// <summary>Resolves the Base64 Portal credential and sends it verbatim under <c>Basic</c>, without encoding it again.</summary>
    protected override async Task<string?> ResolveApiKeyAsync(CancellationToken cancellationToken)
    {
        var key = await base.ResolveApiKeyAsync(cancellationToken).ConfigureAwait(false);
        return key is null ? null : "Basic " + key;
    }

    internal async Task<IReadOnlyDictionary<string, string?>> HeadersAsync(
        IReadOnlyDictionary<string, string> callHeaders,
        CancellationToken cancellationToken
    )
    {
        return ProviderExchange.Merge(
            await CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
            callHeaders
        );
    }

    internal static JsonElement? InworldOptions(JsonElement providerOptions)
    {
        if (
            providerOptions.ValueKind == JsonValueKind.Object
            && providerOptions.TryGetProperty(ProviderOptionsKey, out var inworld)
            && inworld.ValueKind == JsonValueKind.Object
        )
        {
            return inworld;
        }

        return null;
    }

    /// <summary>
    /// Validates the <c>inworld</c> provider options against <paramref name="shape"/> before the request. Maps to
    /// <c>parseProviderOptions</c> with the model options schema.
    /// </summary>
    internal static JsonElement? ParseInworldOptions(
        JsonElement providerOptions,
        IReadOnlyDictionary<string, OptionValidator> shape
    )
    {
        // Maps to parseProviderOptions: a missing or null container is optional, any other value is validated.
        JsonElement? options =
            providerOptions.ValueKind == JsonValueKind.Object
            && providerOptions.TryGetProperty(ProviderOptionsKey, out var inworld)
            && inworld.ValueKind != JsonValueKind.Null
                ? inworld
                : null;
        if (options is not { } value)
        {
            return null;
        }

        // The parsed value drops unknown keys, like the result of Zod's parse.
        var parsed = ProviderOptionShape.Parse(value, shape, false, out var error);
        if (error != null)
        {
            throw new InvalidArgumentError(
                "providerOptions",
                value.GetRawText(),
                "invalid inworld provider options: " + error
            );
        }

        return parsed;
    }

    internal static JsonElement? Option(JsonElement? options, string name)
    {
        return
            options is { ValueKind: JsonValueKind.Object } value
            && value.TryGetProperty(name, out var property)
            && property.ValueKind != JsonValueKind.Null
            ? property
            : null;
    }

    /// <summary>Reads a string field. A field of another JSON type reads as absent, like a nullish field upstream.</summary>
    internal static string? StringOption(JsonElement? options, string name) =>
        Option(options, name) is { ValueKind: JsonValueKind.String } value
            ? value.GetStringValue()
            : null;

    /// <summary>Reads a number field. A field of another JSON type reads as absent.</summary>
    internal static double? NumberOption(JsonElement? options, string name) =>
        Option(options, name) is { ValueKind: JsonValueKind.Number } value
            ? value.GetDouble()
            : null;

    /// <summary>Reads a boolean provider option. Another JSON type is an invalid argument.</summary>
    internal static bool? BooleanProviderOption(JsonElement? options, string name)
    {
        if (Option(options, name) is not { } value)
        {
            return null;
        }

        return value.ValueKind switch
        {
            JsonValueKind.True => true,
            JsonValueKind.False => false,
            _ => throw new InvalidArgumentError(
                "providerOptions.inworld." + name,
                value.GetRawText(),
                "Expected a boolean."
            ),
        };
    }

    private static OpenAICompatibleOptions Prepare(OpenAICompatibleOptions? options)
    {
        options = options?.Copy() ?? new OpenAICompatibleOptions();
        options.ProviderName = ProviderId;
        options.BaseUrl =
            string.IsNullOrEmpty(options.BaseUrl) || options.BaseUrl == "https://api.openai.com/v1"
                ? DefaultBaseUrl
                : options.BaseUrl;
        options.ApiKeyEnvironmentVariable = "INWORLD_API_KEY";
        options.ApiKeyDescription = "Inworld";
        options.RequireApiKey = true;
        options.SupportsEmbeddings = false;
        options.SupportsImages = false;
        options.ApiKeyStyle = ApiKeyStyle.RawAuthorization;
        options.UserAgent = ProviderExchange.UserAgent(ProviderId);
        return options;
    }
}

/// <summary>Registers Inworld.</summary>
public static class InworldServiceCollectionExtensions
{
    /// <summary>Adds the provider.</summary>
    public static IServiceCollection AddInworld(
        this IServiceCollection services,
        Action<OpenAICompatibleOptions>? configure = null
    )
    {
        services.AddHttpClient(InworldProvider.ProviderId);
        services.AddSingleton(sp =>
        {
            var options = new OpenAICompatibleOptions();
            configure?.Invoke(options);
            return new InworldProvider(
                sp.GetRequiredService<IHttpClientFactory>()
                    .CreateClient(InworldProvider.ProviderId),
                options
            );
        });
        return services;
    }
}

/// <summary>Result of <see cref="InworldProvider.Call(string)"/>, upstream <c>{ speech: InworldSpeechModel }</c>.</summary>
public sealed class InworldProviderCallResult
{
    internal InworldProviderCallResult(InworldSpeechModel speech)
    {
        Speech = speech;
    }

    /// <summary>The speech model.</summary>
    public InworldSpeechModel Speech { get; }
}
