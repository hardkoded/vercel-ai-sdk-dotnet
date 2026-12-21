// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>Output modality of a Gemini response. Maps to the <c>responseModalities</c> enum.</summary>
public enum GoogleResponseModality
{
    /// <summary><c>TEXT</c>.</summary>
    Text,

    /// <summary><c>IMAGE</c>.</summary>
    Image,

    /// <summary><c>AUDIO</c>.</summary>
    Audio,
}

/// <summary>Thinking depth of a Gemini 3 model. Maps to the <c>thinkingLevel</c> enum.</summary>
public enum GoogleThinkingLevel
{
    /// <summary><c>minimal</c>.</summary>
    Minimal,

    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>xhigh</c>.</summary>
    Xhigh,
}

/// <summary>Mode of request-level context caching. Maps to the <c>cacheControl.mode</c> enum.</summary>
public enum GoogleCacheControlMode
{
    /// <summary><c>OFF</c>: opts out of implicit cache writes for the request.</summary>
    Off,
}

/// <summary>Category of a safety setting. Maps to the <c>safetySettings[].category</c> enum.</summary>
public enum GoogleHarmCategory
{
    /// <summary><c>HARM_CATEGORY_UNSPECIFIED</c>.</summary>
    Unspecified,

    /// <summary><c>HARM_CATEGORY_HATE_SPEECH</c>.</summary>
    HateSpeech,

    /// <summary><c>HARM_CATEGORY_DANGEROUS_CONTENT</c>.</summary>
    DangerousContent,

    /// <summary><c>HARM_CATEGORY_HARASSMENT</c>.</summary>
    Harassment,

    /// <summary><c>HARM_CATEGORY_SEXUALLY_EXPLICIT</c>.</summary>
    SexuallyExplicit,

    /// <summary><c>HARM_CATEGORY_CIVIC_INTEGRITY</c>.</summary>
    CivicIntegrity,

    /// <summary><c>HARM_CATEGORY_IMAGE_HATE</c>.</summary>
    ImageHate,

    /// <summary><c>HARM_CATEGORY_IMAGE_DANGEROUS_CONTENT</c>.</summary>
    ImageDangerousContent,

    /// <summary><c>HARM_CATEGORY_IMAGE_HARASSMENT</c>.</summary>
    ImageHarassment,

    /// <summary><c>HARM_CATEGORY_IMAGE_SEXUALLY_EXPLICIT</c>.</summary>
    ImageSexuallyExplicit,

    /// <summary><c>HARM_CATEGORY_JAILBREAK</c>.</summary>
    Jailbreak,
}

/// <summary>Block threshold of a safety setting. Maps to the <c>threshold</c> enum.</summary>
public enum GoogleHarmBlockThreshold
{
    /// <summary><c>HARM_BLOCK_THRESHOLD_UNSPECIFIED</c>.</summary>
    Unspecified,

    /// <summary><c>BLOCK_LOW_AND_ABOVE</c>.</summary>
    BlockLowAndAbove,

    /// <summary><c>BLOCK_MEDIUM_AND_ABOVE</c>.</summary>
    BlockMediumAndAbove,

    /// <summary><c>BLOCK_ONLY_HIGH</c>.</summary>
    BlockOnlyHigh,

    /// <summary><c>BLOCK_NONE</c>.</summary>
    BlockNone,

    /// <summary><c>OFF</c>.</summary>
    Off,
}

/// <summary>Media resolution of a request. Maps to the <c>mediaResolution</c> enum.</summary>
public enum GoogleMediaResolutionLevel
{
    /// <summary><c>MEDIA_RESOLUTION_UNSPECIFIED</c>.</summary>
    Unspecified,

    /// <summary><c>MEDIA_RESOLUTION_LOW</c>.</summary>
    Low,

    /// <summary><c>MEDIA_RESOLUTION_MEDIUM</c>.</summary>
    Medium,

    /// <summary><c>MEDIA_RESOLUTION_HIGH</c>.</summary>
    High,
}

/// <summary>Aspect ratio of a generated image. Maps to the <c>imageConfig.aspectRatio</c> enum.</summary>
public enum GoogleImageAspectRatio
{
    /// <summary><c>1:1</c>.</summary>
    Ratio1x1,

    /// <summary><c>2:3</c>.</summary>
    Ratio2x3,

    /// <summary><c>3:2</c>.</summary>
    Ratio3x2,

    /// <summary><c>3:4</c>.</summary>
    Ratio3x4,

    /// <summary><c>4:3</c>.</summary>
    Ratio4x3,

    /// <summary><c>4:5</c>.</summary>
    Ratio4x5,

    /// <summary><c>5:4</c>.</summary>
    Ratio5x4,

    /// <summary><c>9:16</c>.</summary>
    Ratio9x16,

    /// <summary><c>16:9</c>.</summary>
    Ratio16x9,

    /// <summary><c>21:9</c>.</summary>
    Ratio21x9,

    /// <summary><c>1:8</c>.</summary>
    Ratio1x8,

    /// <summary><c>8:1</c>.</summary>
    Ratio8x1,

    /// <summary><c>1:4</c>.</summary>
    Ratio1x4,

    /// <summary><c>4:1</c>.</summary>
    Ratio4x1,
}

/// <summary>Size of a generated image. Maps to the <c>imageConfig.imageSize</c> enum.</summary>
public enum GoogleImageSize
{
    /// <summary><c>1K</c>.</summary>
    Size1K,

    /// <summary><c>2K</c>.</summary>
    Size2K,

    /// <summary><c>4K</c>.</summary>
    Size4K,

    /// <summary><c>8K</c>.</summary>
    Size8K,

    /// <summary><c>512</c>.</summary>
    Size512,
}

/// <summary>Alpha handling of generated images. Maps to the <c>imageConfig.background</c> enum.</summary>
public enum GoogleImageBackground
{
    /// <summary><c>AUTO</c>: the model decides from the prompt and the input images.</summary>
    Auto,

    /// <summary><c>TRANSPARENT</c>: forces an RGBA PNG.</summary>
    Transparent,

    /// <summary><c>OPAQUE</c>: forces an opaque background.</summary>
    Opaque,
}

/// <summary>Image task of a request. Maps to the <c>imageConfig.task</c> enum.</summary>
public enum GoogleImageTask
{
    /// <summary><c>UPSCALE</c>: enlarges the input images to <c>imageSize</c> without changing their content.</summary>
    Upscale,

    /// <summary><c>SVG_LAYERING</c>: returns a layered SVG plus a flattened preview.</summary>
    SvgLayering,
}

/// <summary>Whether people may be generated. Vertex AI only. Maps to the <c>imageConfig.personGeneration</c> enum.</summary>
public enum GooglePersonGeneration
{
    /// <summary><c>PERSON_GENERATION_UNSPECIFIED</c>.</summary>
    Unspecified,

    /// <summary><c>ALLOW_ALL</c>.</summary>
    AllowAll,

    /// <summary><c>ALLOW_ADULT</c>.</summary>
    AllowAdult,

    /// <summary><c>ALLOW_NONE</c>.</summary>
    AllowNone,
}

/// <summary>Whether prominent people may be generated. Vertex AI only. Maps to the <c>imageConfig.prominentPeople</c> enum.</summary>
public enum GoogleProminentPeople
{
    /// <summary><c>PROMINENT_PEOPLE_UNSPECIFIED</c>.</summary>
    Unspecified,

    /// <summary><c>ALLOW_PROMINENT_PEOPLE</c>.</summary>
    AllowProminentPeople,

    /// <summary><c>BLOCK_PROMINENT_PEOPLE</c>.</summary>
    BlockProminentPeople,
}

/// <summary>Image output format. Vertex AI only. Maps to the <c>imageOutputOptions.mimeType</c> enum.</summary>
public enum GoogleImageOutputMimeType
{
    /// <summary><c>image/jpeg</c>.</summary>
    Jpeg,

    /// <summary><c>image/png</c>.</summary>
    Png,
}

/// <summary>Service tier of a Gemini request. Maps to the <c>serviceTier</c> enum.</summary>
public enum GoogleServiceTier
{
    /// <summary><c>standard</c>.</summary>
    Standard,

    /// <summary><c>flex</c>.</summary>
    Flex,

    /// <summary><c>priority</c>.</summary>
    Priority,
}

/// <summary>Shared (PayGo) tier of a Vertex AI request. Maps to the <c>sharedRequestType</c> enum.</summary>
public enum GoogleSharedRequestType
{
    /// <summary><c>priority</c>.</summary>
    Priority,

    /// <summary><c>flex</c>.</summary>
    Flex,

    /// <summary><c>standard</c>.</summary>
    Standard,
}

/// <summary>Request type of a Vertex AI request. Maps to the <c>requestType</c> enum.</summary>
public enum GoogleRequestType
{
    /// <summary><c>shared</c>: bypasses Provisioned Throughput when set with <c>SharedRequestType</c>.</summary>
    Shared,
}

/// <summary>Request-level context caching control of Gemini GenerateContent. Maps to the <c>cacheControl</c> object of <c>GoogleLanguageModelOptions</c>.</summary>
public sealed class GoogleCacheControl
{
    /// <summary>The only mode is <see cref="GoogleCacheControlMode.Off"/>, which opts out of implicit cache writes for the request.</summary>
    public GoogleCacheControlMode Mode { get; set; } = GoogleCacheControlMode.Off;
}

/// <summary>Thinking configuration. Maps to the <c>thinkingConfig</c> object of <c>GoogleLanguageModelOptions</c>.</summary>
public sealed class GoogleThinkingConfig
{
    /// <summary>The thinking token budget.</summary>
    public double? ThinkingBudget { get; set; }

    /// <summary>Whether the response includes the thoughts.</summary>
    public bool? IncludeThoughts { get; set; }

    /// <summary>The thinking depth of Gemini 3 models.</summary>
    public GoogleThinkingLevel? ThinkingLevel { get; set; }
}

/// <summary>A safety setting. Maps to an entry of <c>safetySettings</c> of <c>GoogleLanguageModelOptions</c>.</summary>
public sealed class GoogleSafetySetting
{
    /// <summary>The harm category.</summary>
    public GoogleHarmCategory Category { get; set; }

    /// <summary>The threshold from which content is blocked.</summary>
    public GoogleHarmBlockThreshold Threshold { get; set; }
}

/// <summary>Image output format. Vertex AI only. Maps to the <c>imageConfig.imageOutputOptions</c> object.</summary>
public sealed class GoogleImageOutputOptions
{
    /// <summary>The image format.</summary>
    public GoogleImageOutputMimeType? MimeType { get; set; }

    /// <summary>The compression quality.</summary>
    public double? CompressionQuality { get; set; }
}

/// <summary>Image generation settings. Maps to the <c>imageConfig</c> object of <c>GoogleLanguageModelOptions</c>.</summary>
public sealed class GoogleImageConfig
{
    /// <summary>The aspect ratio of generated images.</summary>
    public GoogleImageAspectRatio? AspectRatio { get; set; }

    /// <summary>The size of generated images.</summary>
    public GoogleImageSize? ImageSize { get; set; }

    /// <summary>Alpha handling of generated images.</summary>
    public GoogleImageBackground? Background { get; set; }

    /// <summary>The image task.</summary>
    public GoogleImageTask? Task { get; set; }

    /// <summary>Whether people may be generated. Vertex AI only.</summary>
    public GooglePersonGeneration? PersonGeneration { get; set; }

    /// <summary>Whether prominent people may be generated. <see cref="PersonGeneration"/> takes precedence. Vertex AI only.</summary>
    public GoogleProminentPeople? ProminentPeople { get; set; }

    /// <summary>The image output format. Vertex AI only.</summary>
    public GoogleImageOutputOptions? ImageOutputOptions { get; set; }

    internal JsonObject ToJson()
    {
        var json = new JsonObject();
        if (AspectRatio is { } aspectRatio)
        {
            json["aspectRatio"] = AspectRatioWire(aspectRatio);
        }

        if (ImageSize is { } imageSize)
        {
            json["imageSize"] = ImageSizeWire(imageSize);
        }

        if (Background is { } background)
        {
            json["background"] = ProviderOptionsJson.Upper(background);
        }

        if (Task is { } task)
        {
            json["task"] = ProviderOptionsJson.Upper(task);
        }

        if (PersonGeneration is { } personGeneration)
        {
            json["personGeneration"] = Unspecified(
                ProviderOptionsJson.Upper(personGeneration),
                "PERSON_GENERATION"
            );
        }

        if (ProminentPeople is { } prominentPeople)
        {
            json["prominentPeople"] = Unspecified(
                ProviderOptionsJson.Upper(prominentPeople),
                "PROMINENT_PEOPLE"
            );
        }

        if (ImageOutputOptions is { } output)
        {
            var node = new JsonObject();
            if (output.MimeType is { } mimeType)
            {
                node["mimeType"] =
                    mimeType == GoogleImageOutputMimeType.Jpeg ? "image/jpeg" : "image/png";
            }

            if (output.CompressionQuality is { } quality)
            {
                node["compressionQuality"] = ProviderOptionsJson.Number(quality);
            }

            json["imageOutputOptions"] = node;
        }

        return json;
    }

    // The Unspecified members carry the enum's name as a prefix on the wire.
    internal static string Unspecified(string wire, string prefix) =>
        wire == "UNSPECIFIED" ? prefix + "_UNSPECIFIED" : wire;

    internal static string AspectRatioWire(GoogleImageAspectRatio value) =>
        ProviderOptionsJson.Camel(value).Substring("ratio".Length).Replace('x', ':');

    internal static string ImageSizeWire(GoogleImageSize value) =>
        ProviderOptionsJson.Camel(value).Substring("size".Length);
}

/// <summary>A latitude and longitude. Maps to the <c>retrievalConfig.latLng</c> object.</summary>
public sealed class GoogleLatLng
{
    /// <summary>The latitude.</summary>
    public double Latitude { get; set; }

    /// <summary>The longitude.</summary>
    public double Longitude { get; set; }
}

/// <summary>Grounding retrieval configuration. Maps to the <c>retrievalConfig</c> object of <c>GoogleLanguageModelOptions</c>.</summary>
public sealed class GoogleRetrievalConfig
{
    /// <summary>The location context for Google Maps and Google Search grounding.</summary>
    public GoogleLatLng? LatLng { get; set; }
}

/// <summary>
/// Provider options of Gemini GenerateContent. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>GoogleLanguageModelOptions</c> of <c>google-language-model-options.ts</c>.
/// </summary>
public sealed class GoogleLanguageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>The output modalities of the response.</summary>
    public IReadOnlyList<GoogleResponseModality>? ResponseModalities { get; set; }

    /// <summary>The thinking configuration.</summary>
    public GoogleThinkingConfig? ThinkingConfig { get; set; }

    /// <summary>The name of the cached content used as context, as <c>cachedContents/{cachedContent}</c>.</summary>
    public string? CachedContent { get; set; }

    /// <summary>Controls request-level context caching. <see cref="GoogleCacheControlMode.Off"/> opts out of implicit cache writes for the request.</summary>
    public GoogleCacheControl? CacheControl { get; set; }

    /// <summary>Enables structured output. The default is true.</summary>
    public bool? StructuredOutputs { get; set; }

    /// <summary>The safety settings for blocking unsafe content.</summary>
    public IReadOnlyList<GoogleSafetySetting>? SafetySettings { get; set; }

    /// <summary>The block threshold.</summary>
    public GoogleHarmBlockThreshold? Threshold { get; set; }

    /// <summary>Enables timestamp understanding for audio-only files.</summary>
    public bool? AudioTimestamp { get; set; }

    /// <summary>Labels used in billing reports. Vertex AI only.</summary>
    public IReadOnlyDictionary<string, string>? Labels { get; set; }

    /// <summary>The media resolution.</summary>
    public GoogleMediaResolutionLevel? MediaResolution { get; set; }

    /// <summary>Image generation settings: aspect ratio, size, background and more.</summary>
    public GoogleImageConfig? ImageConfig { get; set; }

    /// <summary>Location context for grounding retrieval.</summary>
    public GoogleRetrievalConfig? RetrievalConfig { get; set; }

    /// <summary>Streams function call arguments incrementally. Vertex AI only, Gemini 3 and later.</summary>
    public bool? StreamFunctionCallArguments { get; set; }

    /// <summary>The service tier. Gemini API only.</summary>
    public GoogleServiceTier? ServiceTier { get; set; }

    /// <summary>The <c>continuationToken</c> of a previous response that stopped with <c>MAX_TOKENS</c>.</summary>
    public string? ContinuationToken { get; set; }

    /// <summary>Selects a shared (PayGo) tier through the <c>X-Vertex-AI-LLM-Shared-Request-Type</c> header. Vertex AI only.</summary>
    public GoogleSharedRequestType? SharedRequestType { get; set; }

    /// <summary>Sets the <c>X-Vertex-AI-LLM-Request-Type</c> header. Vertex AI only.</summary>
    public GoogleRequestType? RequestType { get; set; }

    /// <summary>Builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (ResponseModalities is { } modalities)
        {
            json["responseModalities"] = ProviderOptionsJson.Array(modalities, modality =>
                (JsonNode?)ProviderOptionsJson.Upper(modality)
            );
        }

        if (ThinkingConfig is { } thinking)
        {
            var node = new JsonObject();
            if (thinking.ThinkingBudget is { } budget)
            {
                node["thinkingBudget"] = ProviderOptionsJson.Number(budget);
            }

            if (thinking.IncludeThoughts is { } includeThoughts)
            {
                node["includeThoughts"] = includeThoughts;
            }

            if (thinking.ThinkingLevel is { } level)
            {
                node["thinkingLevel"] = ProviderOptionsJson.Lower(level);
            }

            json["thinkingConfig"] = node;
        }

        ProviderOptionsJson.Set(json, "cachedContent", CachedContent);
        if (CacheControl is { } cacheControl)
        {
            json["cacheControl"] = new JsonObject
            {
                ["mode"] = ProviderOptionsJson.Upper(cacheControl.Mode),
            };
        }

        if (StructuredOutputs is { } structuredOutputs)
        {
            json["structuredOutputs"] = structuredOutputs;
        }

        if (SafetySettings is { } safetySettings)
        {
            json["safetySettings"] = ProviderOptionsJson.Array(
                safetySettings,
                setting => new JsonObject
                {
                    ["category"] = HarmCategoryWire(setting.Category),
                    ["threshold"] = GoogleImageConfig.Unspecified(
                        ProviderOptionsJson.Upper(setting.Threshold),
                        "HARM_BLOCK_THRESHOLD"
                    ),
                }
            );
        }

        if (Threshold is { } threshold)
        {
            json["threshold"] = GoogleImageConfig.Unspecified(
                ProviderOptionsJson.Upper(threshold),
                "HARM_BLOCK_THRESHOLD"
            );
        }

        if (AudioTimestamp is { } audioTimestamp)
        {
            json["audioTimestamp"] = audioTimestamp;
        }

        if (Labels is { } labels)
        {
            json["labels"] = ProviderOptionsJson.StringMap(labels);
        }

        if (MediaResolution is { } mediaResolution)
        {
            json["mediaResolution"] =
                "MEDIA_RESOLUTION_" + ProviderOptionsJson.Upper(mediaResolution);
        }

        if (ImageConfig is { } imageConfig)
        {
            json["imageConfig"] = imageConfig.ToJson();
        }

        if (RetrievalConfig is { } retrievalConfig)
        {
            var node = new JsonObject();
            if (retrievalConfig.LatLng is { } latLng)
            {
                node["latLng"] = new JsonObject
                {
                    ["latitude"] = ProviderOptionsJson.Number(latLng.Latitude),
                    ["longitude"] = ProviderOptionsJson.Number(latLng.Longitude),
                };
            }

            json["retrievalConfig"] = node;
        }

        if (StreamFunctionCallArguments is { } streamFunctionCallArguments)
        {
            json["streamFunctionCallArguments"] = streamFunctionCallArguments;
        }

        if (ServiceTier is { } serviceTier)
        {
            json["serviceTier"] = ProviderOptionsJson.Lower(serviceTier);
        }

        ProviderOptionsJson.Set(json, "continuationToken", ContinuationToken);
        if (SharedRequestType is { } sharedRequestType)
        {
            json["sharedRequestType"] = ProviderOptionsJson.Lower(sharedRequestType);
        }

        if (RequestType is { } requestType)
        {
            json["requestType"] = ProviderOptionsJson.Lower(requestType);
        }

        return ProviderOptionsJson.Wrap(GoogleProvider.ProviderName, json);
    }

    private static string HarmCategoryWire(GoogleHarmCategory category) =>
        "HARM_CATEGORY_" + ProviderOptionsJson.Upper(category);
}
