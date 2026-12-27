// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>Whether the model returns thinking summaries. Maps to the <c>thinkingSummaries</c> enum.</summary>
public enum GoogleInteractionsThinkingSummaries
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>none</c>.</summary>
    None,
}

/// <summary>Whether a deep research agent visualizes its findings. Maps to the <c>visualization</c> enum.</summary>
public enum GoogleInteractionsVisualization
{
    /// <summary><c>off</c>.</summary>
    Off,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>Media resolution of an interaction. Maps to the <c>mediaResolution</c> enum.</summary>
public enum GoogleInteractionsMediaResolution
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>ultra_high</c>.</summary>
    UltraHigh,
}

/// <summary>Output modality of an interaction. Maps to the <c>responseModalities</c> enum.</summary>
public enum GoogleInteractionsResponseModality
{
    /// <summary><c>text</c>.</summary>
    Text,

    /// <summary><c>image</c>.</summary>
    Image,

    /// <summary><c>audio</c>.</summary>
    Audio,

    /// <summary><c>video</c>.</summary>
    Video,

    /// <summary><c>document</c>.</summary>
    Document,
}

/// <summary>Aspect ratio of a generated video. Maps to the video <c>responseFormat.aspectRatio</c> enum.</summary>
public enum GoogleInteractionsVideoAspectRatio
{
    /// <summary><c>16:9</c>.</summary>
    Ratio16x9,

    /// <summary><c>9:16</c>.</summary>
    Ratio9x16,
}

/// <summary>Resolution of a generated video. Maps to the video <c>responseFormat.resolution</c> enum.</summary>
public enum GoogleInteractionsVideoResolution
{
    /// <summary><c>360p</c>.</summary>
    P360,

    /// <summary><c>720p</c>.</summary>
    P720,

    /// <summary><c>1080p</c>.</summary>
    P1080,

    /// <summary><c>4k</c>.</summary>
    K4,
}

/// <summary>How a generated video is delivered. Maps to the video <c>responseFormat.delivery</c> enum.</summary>
public enum GoogleInteractionsVideoDelivery
{
    /// <summary><c>inline</c>.</summary>
    Inline,

    /// <summary><c>uri</c>.</summary>
    Uri,
}

/// <summary>Kind of an environment source. Maps to the <c>environment.sources[].type</c> enum.</summary>
public enum GoogleInteractionsEnvironmentSourceType
{
    /// <summary><c>gcs</c>.</summary>
    Gcs,

    /// <summary><c>repository</c>.</summary>
    Repository,

    /// <summary><c>inline</c>.</summary>
    Inline,
}

/// <summary>An output-format entry of an interaction. Maps to an entry of <c>responseFormat</c> of <c>GoogleLanguageModelInteractionsOptions</c>.</summary>
public abstract class GoogleInteractionsResponseFormat
{
    internal GoogleInteractionsResponseFormat() { }

    internal abstract JsonObject ToJson();
}

/// <summary>A text output format. Maps to the <c>{ type: 'text' }</c> entry of <c>responseFormat</c>.</summary>
public sealed class GoogleInteractionsTextResponseFormat : GoogleInteractionsResponseFormat
{
    /// <summary>The media type of the text.</summary>
    public string? MimeType { get; set; }

    /// <summary>The JSON schema of the text. Upstream types it as <c>unknown</c>, so it is raw JSON.</summary>
    public JsonElement? Schema { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "text" };
        ProviderOptionsJson.Set(json, "mimeType", MimeType);
        if (Schema is { } schema)
        {
            json["schema"] = schema.ToNode();
        }

        return json;
    }
}

/// <summary>An image output format. Maps to the <c>{ type: 'image' }</c> entry of <c>responseFormat</c>.</summary>
public sealed class GoogleInteractionsImageResponseFormat : GoogleInteractionsResponseFormat
{
    /// <summary>The media type of the image.</summary>
    public string? MimeType { get; set; }

    /// <summary>The aspect ratio.</summary>
    public GoogleImageAspectRatio? AspectRatio { get; set; }

    /// <summary>The image size.</summary>
    public GoogleImageSize? ImageSize { get; set; }

    /// <summary>Alpha handling for generated images.</summary>
    public GoogleImageBackground? Background { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "image" };
        ProviderOptionsJson.Set(json, "mimeType", MimeType);
        if (AspectRatio is { } aspectRatio)
        {
            json["aspectRatio"] = GoogleImageConfig.AspectRatioWire(aspectRatio);
        }

        if (ImageSize is { } imageSize)
        {
            json["imageSize"] = GoogleImageConfig.ImageSizeWire(imageSize);
        }

        if (Background is { } background)
        {
            json["background"] = ProviderOptionsJson.Lower(background);
        }

        return json;
    }
}

/// <summary>An audio output format. Maps to the <c>{ type: 'audio' }</c> entry of <c>responseFormat</c>.</summary>
public sealed class GoogleInteractionsAudioResponseFormat : GoogleInteractionsResponseFormat
{
    /// <summary>The media type of the audio.</summary>
    public string? MimeType { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "audio" };
        ProviderOptionsJson.Set(json, "mimeType", MimeType);
        return json;
    }
}

/// <summary>A video output format. Maps to the <c>{ type: 'video' }</c> entry of <c>responseFormat</c>.</summary>
public sealed class GoogleInteractionsVideoResponseFormat : GoogleInteractionsResponseFormat
{
    /// <summary>The aspect ratio.</summary>
    public GoogleInteractionsVideoAspectRatio? AspectRatio { get; set; }

    /// <summary>The resolution.</summary>
    public GoogleInteractionsVideoResolution? Resolution { get; set; }

    /// <summary>The duration of the video.</summary>
    public string? Duration { get; set; }

    /// <summary>How the video is delivered.</summary>
    public GoogleInteractionsVideoDelivery? Delivery { get; set; }

    /// <summary>The Cloud Storage URI the video is written to.</summary>
    public string? GcsUri { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "video" };
        if (AspectRatio is { } aspectRatio)
        {
            json["aspectRatio"] =
                aspectRatio == GoogleInteractionsVideoAspectRatio.Ratio16x9 ? "16:9" : "9:16";
        }

        if (Resolution is { } resolution)
        {
            json["resolution"] = resolution switch
            {
                GoogleInteractionsVideoResolution.P360 => "360p",
                GoogleInteractionsVideoResolution.P720 => "720p",
                GoogleInteractionsVideoResolution.P1080 => "1080p",
                _ => "4k",
            };
        }

        ProviderOptionsJson.Set(json, "duration", Duration);
        if (Delivery is { } delivery)
        {
            json["delivery"] = ProviderOptionsJson.Lower(delivery);
        }

        ProviderOptionsJson.Set(json, "gcsUri", GcsUri);
        return json;
    }
}

/// <summary>Image settings of an interaction. Deprecated upstream in favor of <see cref="GoogleInteractionsImageResponseFormat"/>. Maps to the <c>imageConfig</c> object.</summary>
public sealed class GoogleInteractionsImageConfig
{
    /// <summary>The aspect ratio.</summary>
    public GoogleImageAspectRatio? AspectRatio { get; set; }

    /// <summary>The image size.</summary>
    public GoogleImageSize? ImageSize { get; set; }
}

/// <summary>The agent configuration of an interaction. Maps to the <c>agentConfig</c> union of <c>GoogleLanguageModelInteractionsOptions</c>.</summary>
public abstract class GoogleInteractionsAgentConfig
{
    internal GoogleInteractionsAgentConfig() { }

    internal abstract JsonObject ToJson();
}

/// <summary>The dynamic agent configuration. Maps to the <c>{ type: 'dynamic' }</c> member of <c>agentConfig</c>.</summary>
public sealed class GoogleInteractionsDynamicAgentConfig : GoogleInteractionsAgentConfig
{
    internal override JsonObject ToJson() => new() { ["type"] = "dynamic" };
}

/// <summary>The deep research agent configuration. Maps to the <c>{ type: 'deep-research' }</c> member of <c>agentConfig</c>.</summary>
public sealed class GoogleInteractionsDeepResearchAgentConfig : GoogleInteractionsAgentConfig
{
    /// <summary>Whether the agent returns thinking summaries.</summary>
    public GoogleInteractionsThinkingSummaries? ThinkingSummaries { get; set; }

    /// <summary>Whether the agent visualizes its findings.</summary>
    public GoogleInteractionsVisualization? Visualization { get; set; }

    /// <summary>Whether the agent plans collaboratively with the user.</summary>
    public bool? CollaborativePlanning { get; set; }

    internal override JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = "deep-research" };
        if (ThinkingSummaries is { } thinkingSummaries)
        {
            json["thinkingSummaries"] = ProviderOptionsJson.Lower(thinkingSummaries);
        }

        if (Visualization is { } visualization)
        {
            json["visualization"] = ProviderOptionsJson.Lower(visualization);
        }

        if (CollaborativePlanning is { } collaborativePlanning)
        {
            json["collaborativePlanning"] = collaborativePlanning;
        }

        return json;
    }
}

/// <summary>A source preloaded into an agent sandbox. Maps to an entry of <c>environment.sources</c>.</summary>
public sealed class GoogleInteractionsEnvironmentSource
{
    /// <summary>The kind of source.</summary>
    public GoogleInteractionsEnvironmentSourceType Type { get; set; }

    /// <summary>The Cloud Storage path or repository. Required for <c>Gcs</c> and <c>Repository</c>.</summary>
    public string? Source { get; set; }

    /// <summary>The inline content. Required for <c>Inline</c>.</summary>
    public string? Content { get; set; }

    /// <summary>Where the source is placed in the sandbox. Required for <c>Inline</c>.</summary>
    public string? Target { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject { ["type"] = ProviderOptionsJson.Lower(Type) };
        if (Type == GoogleInteractionsEnvironmentSourceType.Inline)
        {
            json["content"] = Content ?? throw Invalid("content is required for an inline source");
            json["target"] = Target ?? throw Invalid("target is required for an inline source");
            return json;
        }

        json["source"] = Source
            ?? throw Invalid("source is required for a gcs or repository source");
        ProviderOptionsJson.Set(json, "target", Target);
        return json;
    }

    private static InvalidArgumentException Invalid(string message) =>
        new("providerOptions", "environment.sources", message);
}

/// <summary>A domain an agent sandbox may reach. Maps to an entry of <c>environment.network.allowlist</c>.</summary>
public sealed class GoogleInteractionsAllowlistEntry
{
    /// <summary>The domain.</summary>
    public string Domain { get; set; } = string.Empty;

    /// <summary>Transforms applied to the traffic to the domain.</summary>
    public IReadOnlyList<IReadOnlyDictionary<string, string>>? Transform { get; set; }
}

/// <summary>The outbound network policy of an agent sandbox. Maps to <c>environment.network</c>.</summary>
public sealed class GoogleInteractionsEnvironmentNetwork
{
    /// <summary>Blocks all outbound traffic. Set either this or <see cref="Allowlist"/>.</summary>
    public bool Disabled { get; set; }

    /// <summary>The domains the sandbox may reach.</summary>
    public IReadOnlyList<GoogleInteractionsAllowlistEntry>? Allowlist { get; set; }

    internal JsonNode ToJson()
    {
        if (Disabled == (Allowlist is not null))
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "environment.network",
                "Set either Disabled or Allowlist."
            );
        }

        if (Disabled)
        {
            return "disabled";
        }

        return new JsonObject { ["allowlist"] = ProviderOptionsJson.Array(Allowlist!, entry =>
            {
                var node = new JsonObject { ["domain"] = entry.Domain };
                if (entry.Transform is { } transform)
                {
                    node["transform"] = ProviderOptionsJson.Array(transform, item =>
                        ProviderOptionsJson.StringMap(item)
                    );
                }

                return node;
            }) };
    }
}

/// <summary>
/// The sandbox environment of an agent call. Either reuse an existing sandbox with <see cref="EnvironmentId"/> (use
/// <c>"remote"</c> to provision a fresh one), or provision a fresh sandbox with <see cref="Sources"/> and
/// <see cref="Network"/>. Maps to the <c>environment</c> union of <c>GoogleLanguageModelInteractionsOptions</c>.
/// </summary>
public sealed class GoogleInteractionsEnvironment
{
    /// <summary>An existing <c>environment_id</c> to reuse, or <c>remote</c> to provision a fresh sandbox.</summary>
    public string? EnvironmentId { get; set; }

    /// <summary>Sources to preload into a fresh sandbox.</summary>
    public IReadOnlyList<GoogleInteractionsEnvironmentSource>? Sources { get; set; }

    /// <summary>The outbound network policy of a fresh sandbox.</summary>
    public GoogleInteractionsEnvironmentNetwork? Network { get; set; }

    internal JsonNode ToJson()
    {
        if (EnvironmentId is not null)
        {
            return Sources is null && Network is null
                ? EnvironmentId
                : throw new InvalidArgumentException(
                    "providerOptions",
                    "environment",
                    "EnvironmentId cannot be combined with Sources or Network."
                );
        }

        var json = new JsonObject { ["type"] = "remote" };
        if (Sources is { } sources)
        {
            json["sources"] = ProviderOptionsJson.Array(sources, source => source.ToJson());
        }

        if (Network is { } network)
        {
            json["network"] = network.ToJson();
        }

        return json;
    }
}

/// <summary>
/// Provider options of <c>google.Interactions(...)</c> calls. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>GoogleLanguageModelInteractionsOptions</c> of <c>google-interactions-language-model-options.ts</c>.
/// </summary>
public sealed class GoogleLanguageModelInteractionsOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>User-defined request metadata, including <c>safety_identifier</c>.</summary>
    public IReadOnlyDictionary<string, string>? Labels { get; set; }

    /// <summary>The interaction this one continues. Earlier turns of that interaction are not sent again.</summary>
    public string? PreviousInteractionId { get; set; }

    /// <summary>Whether the interaction is stored.</summary>
    public bool? Store { get; set; }

    /// <summary>The agent to call.</summary>
    public string? Agent { get; set; }

    /// <summary>The agent configuration.</summary>
    public GoogleInteractionsAgentConfig? AgentConfig { get; set; }

    /// <summary>The thinking depth.</summary>
    public GoogleThinkingLevel? ThinkingLevel { get; set; }

    /// <summary>Whether the model returns thinking summaries.</summary>
    public GoogleInteractionsThinkingSummaries? ThinkingSummaries { get; set; }

    /// <summary>Output-format entries for image, audio, video or non-JSON text outputs. They are sent in order.</summary>
    public IReadOnlyList<GoogleInteractionsResponseFormat>? ResponseFormat { get; set; }

    /// <summary>Image settings. Deprecated upstream: use <see cref="ResponseFormat"/> with a <see cref="GoogleInteractionsImageResponseFormat"/>.</summary>
    public GoogleInteractionsImageConfig? ImageConfig { get; set; }

    /// <summary>The media resolution.</summary>
    public GoogleInteractionsMediaResolution? MediaResolution { get; set; }

    /// <summary>The image task, sent as <c>generation_config.image_config.task</c>.</summary>
    public GoogleImageTask? ImageTask { get; set; }

    /// <summary>The output modalities.</summary>
    public IReadOnlyList<GoogleInteractionsResponseModality>? ResponseModalities { get; set; }

    /// <summary>The service tier.</summary>
    public GoogleServiceTier? ServiceTier { get; set; }

    /// <summary>An alternative to a system message. A system message wins and a warning is emitted when both are set.</summary>
    public string? SystemInstruction { get; set; }

    /// <summary>The signature of a <c>thought</c> or <c>function_call</c> block, round-tripped unchanged.</summary>
    public string? Signature { get; set; }

    /// <summary>The interaction id the SDK sets on assistant messages.</summary>
    public string? InteractionId { get; set; }

    /// <summary>The maximum time in milliseconds to poll a background interaction. The default is 30 minutes.</summary>
    public int? PollingTimeoutMs { get; set; }

    /// <summary>Runs the interaction in the background and polls until it completes.</summary>
    public bool? Background { get; set; }

    /// <summary>The sandbox environment of an agent call.</summary>
    public GoogleInteractionsEnvironment? Environment { get; set; }

    /// <summary>Validates the options and builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">An option has a value the Interactions API does not accept.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        if (PollingTimeoutMs is <= 0)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "pollingTimeoutMs",
                "pollingTimeoutMs must be positive."
            );
        }

        var json = new JsonObject();
        if (Labels is { } labels)
        {
            json["labels"] = ProviderOptionsJson.StringMap(labels);
        }

        ProviderOptionsJson.Set(json, "previousInteractionId", PreviousInteractionId);
        if (Store is { } store)
        {
            json["store"] = store;
        }

        ProviderOptionsJson.Set(json, "agent", Agent);
        if (AgentConfig is { } agentConfig)
        {
            json["agentConfig"] = agentConfig.ToJson();
        }

        if (ThinkingLevel is { } thinkingLevel)
        {
            json["thinkingLevel"] = ProviderOptionsJson.Lower(thinkingLevel);
        }

        if (ThinkingSummaries is { } thinkingSummaries)
        {
            json["thinkingSummaries"] = ProviderOptionsJson.Lower(thinkingSummaries);
        }

        if (ResponseFormat is { } responseFormat)
        {
            json["responseFormat"] = ProviderOptionsJson.Array(responseFormat, format =>
                format.ToJson()
            );
        }

        if (ImageConfig is { } imageConfig)
        {
            var node = new JsonObject();
            if (imageConfig.AspectRatio is { } aspectRatio)
            {
                node["aspectRatio"] = GoogleImageConfig.AspectRatioWire(aspectRatio);
            }

            if (imageConfig.ImageSize is { } imageSize)
            {
                node["imageSize"] = GoogleImageConfig.ImageSizeWire(imageSize);
            }

            json["imageConfig"] = node;
        }

        if (MediaResolution is { } mediaResolution)
        {
            json["mediaResolution"] = ProviderOptionsJson.Lower(mediaResolution);
        }

        if (ImageTask is { } imageTask)
        {
            json["imageTask"] = ProviderOptionsJson.Lower(imageTask);
        }

        if (ResponseModalities is { } responseModalities)
        {
            json["responseModalities"] = ProviderOptionsJson.Array(responseModalities, modality =>
                (JsonNode?)ProviderOptionsJson.Lower(modality)
            );
        }

        if (ServiceTier is { } serviceTier)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTier);
        }

        ProviderOptionsJson.Set(json, "systemInstruction", SystemInstruction);
        ProviderOptionsJson.Set(json, "signature", Signature);
        ProviderOptionsJson.Set(json, "interactionId", InteractionId);
        if (PollingTimeoutMs is { } pollingTimeoutMs)
        {
            json["pollingTimeoutMs"] = pollingTimeoutMs;
        }

        if (Background is { } background)
        {
            json["background"] = background;
        }

        if (Environment is { } environment)
        {
            json["environment"] = environment.ToJson();
        }

        return ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, json);
    }
}
