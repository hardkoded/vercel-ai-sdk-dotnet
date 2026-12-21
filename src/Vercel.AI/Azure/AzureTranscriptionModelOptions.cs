// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAI;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Azure;

/// <summary>A Speech-API MAI-Transcribe model from the catalog. Maps to the object <c>getMAITranscribeModel</c> returns.</summary>
internal sealed class MAITranscribeModel
{
    internal MAITranscribeModel(string name, bool supportsTimestamps)
    {
        Name = name;
        SupportsTimestamps = supportsTimestamps;
    }

    /// <summary>Model name sent to the Speech API.</summary>
    public string Name { get; }

    /// <summary>False when the model cannot return word or segment timings.</summary>
    public bool SupportsTimestamps { get; }
}

/// <summary>
/// The validated <c>azure</c> provider options of an Azure transcription call. Maps to
/// <c>azureTranscriptionModelOptions</c> in <c>azure-transcription-model-options.ts</c>.
/// </summary>
internal sealed class AzureTranscriptionModelOptionsSchema
{
    private AzureTranscriptionModelOptionsSchema(string? api, string? language, JsonElement? azure)
    {
        Api = api;
        Language = language;
        Azure = azure;
    }

    /// <summary>
    /// API to use: <c>openai</c>, <c>speech</c> or <c>mai</c>. Defaults to Speech for MAI-Transcribe models, MAI for
    /// MAI-Transcribe-2-Streaming, and OpenAI otherwise.
    /// </summary>
    public string? Api { get; }

    /// <summary>The MAI language hint. It shares its key with the OpenAI <c>language</c> option and keeps the MAI validation.</summary>
    public string? Language { get; }

    /// <summary>The raw validated <c>azure</c> options, for picking the options of each API.</summary>
    public JsonElement? Azure { get; }

    /// <summary>
    /// Validates the <c>azure</c> provider options and rejects unknown keys. Maps to <c>parseProviderOptions</c> with the
    /// <c>azureTranscriptionModelOptions</c> schema.
    /// </summary>
    public static AzureTranscriptionModelOptionsSchema Parse(JsonElement? providerOptions)
    {
        var azure = OpenAIJson.Child(providerOptions, "azure");
        if (azure is not { } options)
        {
            return new AzureTranscriptionModelOptionsSchema(null, null, null);
        }

        var parsed = ProviderOptionShape.Parse(options, Shape(), true, out var error);
        if (error != null)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                options.GetRawText(),
                "invalid azure provider options: " + error
            );
        }

        return new AzureTranscriptionModelOptionsSchema(
            OpenAIJson.String(parsed!.Value, "api"),
            OpenAIJson.String(parsed.Value, "language"),
            parsed.Value
        );
    }

    /// <summary>The Speech-API model for <paramref name="modelId"/>, or null. Maps to <c>getMAITranscribeModel</c>.</summary>
    public static MAITranscribeModel? GetMAITranscribeModel(string modelId)
    {
        var config = AzureModelCatalog.GetAzureModelEntry(modelId);
        return config?.TranscribeName is { } name
            ? new MAITranscribeModel(name, config.TranscribeSupportsTimestamps)
            : null;
    }

    /// <summary>True when <paramref name="modelId"/> uses MAI streaming transcription. Maps to <c>isMAITranscribeStreaming</c>.</summary>
    public static bool IsMAITranscribeStreaming(string modelId)
    {
        return AzureModelCatalog.GetAzureModelEntry(modelId)?.MaiStreamingTranscription == true;
    }

    // OpenAI API options for Azure OpenAI deployments are listed first so the shared `language` key keeps the MAI validation.
    private static Dictionary<string, OptionValidator> Shape()
    {
        var shape = new Dictionary<string, OptionValidator>(StringComparer.Ordinal)
        {
            ["api"] = ProviderOptionShape.Enum("openai", "speech", "mai"),
        };
        ProviderOptionShape.Spread(
            shape,
            OpenAITranscriptionModelOptions.OpenAITranscriptionModelOptionsShape()
        );
        ProviderOptionShape.Spread(
            shape,
            AzureSpeechTranscriptionModelOptions.AzureSpeechTranscriptionModelOptionsShape()
        );
        return ProviderOptionShape.Spread(
            shape,
            AzureMaiTranscriptionModelOptions.AzureMaiTranscriptionModelOptionsShape()
        );
    }
}

/// <summary>The API an Azure transcription call uses. Maps to the <c>api</c> enum of <c>AzureTranscriptionModelOptions</c>.</summary>
public enum AzureTranscriptionApi
{
    /// <summary><c>openai</c>.</summary>
    OpenAI,

    /// <summary><c>speech</c>.</summary>
    Speech,

    /// <summary><c>mai</c>.</summary>
    Mai,
}

/// <summary>
/// The <c>azure</c> provider options of a transcription call, such as <c>microsoft/mai-transcribe-2.5</c> through AI
/// Gateway or the Azure provider. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>AzureTranscriptionModelOptions</c>.
/// </summary>
public sealed class AzureTranscriptionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// API to use. Defaults to Speech for MAI-Transcribe models, MAI for MAI-Transcribe-2-Streaming, and OpenAI otherwise.
    /// </summary>
    public AzureTranscriptionApi? Api { get; set; }

    /// <summary>Language hint for streaming transcription, for example <c>en</c>. Omit for automatic language detection.</summary>
    public string? Language { get; set; }

    /// <summary>Timing granularity. Defaults to <c>segment</c> (Azure's own default is <c>none</c>).</summary>
    public AzureTranscriptionTimestamps? Timestamps { get; set; }

    /// <summary><c>verbatim</c> keeps fillers and false starts, <c>clean</c> removes them. Azure defaults to <c>verbatim</c>.</summary>
    public AzureTranscriptionStyle? TranscribeStyle { get; set; }

    /// <summary>Forces a single language, for example <c>["en"]</c>. Exactly one code.</summary>
    public IReadOnlyList<string>? Locales { get; set; }

    /// <summary>Speaker diarization. Speaker IDs are available in provider metadata.</summary>
    public AzureTranscriptionDiarization? Diarization { get; set; }

    /// <summary>Keyword biasing for names and domain terminology.</summary>
    public AzureTranscriptionPhraseList? PhraseList { get; set; }

    /// <summary>
    /// Validates the options and returns them under <paramref name="providerOptionsName"/> (<c>azure</c> by default).
    /// Options that are not set are omitted.
    /// </summary>
    /// <exception cref="InvalidArgumentException">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "azure"
    )
    {
        if (Locales is { Count: not 1 })
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "locales",
                "locales must contain exactly one language code."
            );
        }

        if (Language is { Length: 0 })
        {
            throw new InvalidArgumentException(
                "providerOptions",
                "language",
                "language must not be empty."
            );
        }

        var json = new JsonObject();
        if (Api is { } api)
        {
            json["api"] = api switch
            {
                AzureTranscriptionApi.OpenAI => "openai",
                AzureTranscriptionApi.Speech => "speech",
                _ => "mai",
            };
        }

        if (Language != null)
        {
            json["language"] = Language;
        }

        new AzureTranscriptionModelSpeechOptions
        {
            Timestamps = Timestamps,
            TranscribeStyle = TranscribeStyle,
            Locales = Locales,
            Diarization = Diarization,
            PhraseList = PhraseList,
        }.WriteTo(json);
        return AudioProviderOptionsJson.Under(providerOptionsName, json);
    }
}
