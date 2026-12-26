// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenResponses;

/// <summary>Reasoning summary output of the model.</summary>
public enum OpenResponsesReasoningSummary
{
    /// <summary><c>concise</c>.</summary>
    Concise,

    /// <summary><c>detailed</c>.</summary>
    Detailed,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>How system messages from the prompt are sent. Maps to <c>systemMessageMode</c>.</summary>
public enum OpenResponsesSystemMessageMode
{
    /// <summary><c>system</c>: <c>role: "system"</c> message items in <c>input</c>.</summary>
    System,

    /// <summary><c>developer</c>: <c>role: "developer"</c> message items in <c>input</c>.</summary>
    Developer,

    /// <summary><c>remove</c>: omitted with a warning.</summary>
    Remove,
}

/// <summary>Extra output to include in the response. Maps to the values of <c>include</c>.</summary>
public enum OpenResponsesInclude
{
    /// <summary><c>reasoning.encrypted_content</c>.</summary>
    ReasoningEncryptedContent,

    /// <summary><c>message.output_text.logprobs</c>.</summary>
    MessageOutputTextLogprobs,
}

/// <summary>How input is truncated when it exceeds the context window.</summary>
public enum OpenResponsesTruncation
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>disabled</c>.</summary>
    Disabled,
}

/// <summary>Service tier of a request.</summary>
public enum OpenResponsesServiceTier
{
    /// <summary><c>auto</c>.</summary>
    Auto,

    /// <summary><c>default</c>.</summary>
    Default,

    /// <summary><c>flex</c>.</summary>
    Flex,

    /// <summary><c>priority</c>.</summary>
    Priority,
}

/// <summary>Verbosity of the generated text.</summary>
public enum OpenResponsesTextVerbosity
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>medium</c>.</summary>
    Medium,

    /// <summary><c>high</c>.</summary>
    High,
}

/// <summary>Options that control streamed response behavior. Maps to <c>streamOptions</c>.</summary>
public sealed class OpenResponsesStreamOptions
{
    /// <summary>Whether to obfuscate sensitive information in streamed output.</summary>
    public bool? IncludeObfuscation { get; set; }
}

/// <summary>
/// Open Responses options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>OpenResponsesLanguageModelOptions</c> of
/// <c>open-responses-language-model-options.ts</c>. The options are sent under the name of the provider.
/// </summary>
public sealed class OpenResponsesLanguageModelOptions : SharedProviderOptions
{
    private readonly string _providerName;

    /// <summary>Creates options for the provider named <paramref name="providerName"/>.</summary>
    public OpenResponsesLanguageModelOptions(
        string providerName = OpenResponsesProvider.ProviderName
    )
    {
        _providerName = providerName ?? throw new ArgumentNullException(nameof(providerName));
    }

    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(_providerName, ToJson());

    /// <summary>
    /// Provider-native reasoning effort. It takes precedence over the call's <c>Reasoning</c> setting.
    /// </summary>
    public string? ReasoningEffort { get; set; }

    /// <summary>Controls reasoning summary output.</summary>
    public OpenResponsesReasoningSummary? ReasoningSummary { get; set; }

    /// <summary>
    /// How system messages are sent. When null, system messages are joined into the top-level <c>instructions</c> field.
    /// </summary>
    public OpenResponsesSystemMessageMode? SystemMessageMode { get; set; }

    /// <summary>Whether to store the response so it can be retrieved later.</summary>
    public bool? Store { get; set; }

    /// <summary>Extra values to include in the response.</summary>
    public IReadOnlyList<OpenResponsesInclude>? Include { get; set; }

    /// <summary>The ID of the response to use as the prior turn for this request.</summary>
    public string? PreviousResponseId { get; set; }

    /// <summary>Developer-defined key-value pairs to associate with the response.</summary>
    public IReadOnlyDictionary<string, string>? Metadata { get; set; }

    /// <summary>Whether the model may call multiple tools in parallel.</summary>
    public bool? ParallelToolCalls { get; set; }

    /// <summary>Maximum number of tool calls the model may make. At least 1.</summary>
    public int? MaxToolCalls { get; set; }

    /// <summary>A stable identifier used for safety monitoring and abuse detection.</summary>
    public string? SafetyIdentifier { get; set; }

    /// <summary>A key to use when reading from or writing to the prompt cache.</summary>
    public string? PromptCacheKey { get; set; }

    /// <summary>How the service truncates input when it exceeds the context window.</summary>
    public OpenResponsesTruncation? Truncation { get; set; }

    /// <summary>The service tier to use for this request.</summary>
    public OpenResponsesServiceTier? ServiceTier { get; set; }

    /// <summary>Number of most likely tokens to return at each position, from 0 to 20.</summary>
    public int? TopLogprobs { get; set; }

    /// <summary>Verbosity of the generated text.</summary>
    public OpenResponsesTextVerbosity? TextVerbosity { get; set; }

    /// <summary>
    /// Whether to use strict JSON schema validation for structured outputs and function tools without an explicit
    /// <c>Strict</c> flag. Structured outputs default to strict.
    /// </summary>
    public bool? StrictJsonSchema { get; set; }

    /// <summary>Options that control streamed response behavior.</summary>
    public OpenResponsesStreamOptions? StreamOptions { get; set; }

    /// <summary>
    /// Reads the options of <paramref name="providerName"/>. Returns null when there are none. Unknown keys are ignored
    /// and a value outside the upstream schema throws <see cref="InvalidArgumentException"/>.
    /// </summary>
    internal static OpenResponsesLanguageModelOptions? Parse(
        IReadOnlyDictionary<string, JsonElement>? providerOptions,
        string providerName
    )
    {
        if (
            providerOptions == null
            || !providerOptions.TryGetValue(providerName, out var value)
            || value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return null;
        }

        var reader = new Reader(providerName, value);
        if (value.ValueKind != JsonValueKind.Object)
        {
            throw reader.Invalid();
        }

        var options = new OpenResponsesLanguageModelOptions(providerName)
        {
            ReasoningEffort = reader.String("reasoningEffort", nullable: true),
            ReasoningSummary = reader.Enum<OpenResponsesReasoningSummary>(
                "reasoningSummary",
                nullable: true
            ),
            SystemMessageMode = reader.Enum<OpenResponsesSystemMessageMode>("systemMessageMode"),
            Store = reader.Boolean("store"),
            Include = reader.Include(),
            PreviousResponseId = reader.String("previousResponseId"),
            Metadata = reader.StringMap("metadata"),
            ParallelToolCalls = reader.Boolean("parallelToolCalls"),
            MaxToolCalls = reader.Integer("maxToolCalls", 1, int.MaxValue),
            SafetyIdentifier = reader.String("safetyIdentifier"),
            PromptCacheKey = reader.String("promptCacheKey"),
            Truncation = reader.Enum<OpenResponsesTruncation>("truncation"),
            ServiceTier = reader.Enum<OpenResponsesServiceTier>("serviceTier"),
            TopLogprobs = reader.Integer("topLogprobs", 0, 20),
            TextVerbosity = reader.Enum<OpenResponsesTextVerbosity>("textVerbosity"),
            StrictJsonSchema = reader.Boolean("strictJsonSchema"),
        };
        if (reader.Object("streamOptions") is { } streamOptions)
        {
            options.StreamOptions = new OpenResponsesStreamOptions
            {
                IncludeObfuscation = new Reader(providerName, streamOptions).Boolean(
                    "includeObfuscation"
                ),
            };
        }

        return options;
    }

    private static string IncludeValue(OpenResponsesInclude include) =>
        include == OpenResponsesInclude.ReasoningEncryptedContent
            ? "reasoning.encrypted_content"
            : "message.output_text.logprobs";

    internal static JsonArray IncludeValues(IEnumerable<OpenResponsesInclude> include) =>
        ProviderOptionsJson.Strings(include.Select(IncludeValue));

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        ProviderOptionsJson.Set(json, "reasoningEffort", ReasoningEffort);
        ProviderOptionsJson.Set(json, "reasoningSummary", Wire(ReasoningSummary));
        ProviderOptionsJson.Set(json, "systemMessageMode", Wire(SystemMessageMode));
        ProviderOptionsJson.Set(json, "store", Store);
        ProviderOptionsJson.Set(json, "include", Include is null ? null : IncludeValues(Include));
        ProviderOptionsJson.Set(json, "previousResponseId", PreviousResponseId);
        ProviderOptionsJson.Set(
            json,
            "metadata",
            Metadata is null ? null : ProviderOptionsJson.StringMap(Metadata)
        );
        ProviderOptionsJson.Set(json, "parallelToolCalls", ParallelToolCalls);
        ProviderOptionsJson.Set(json, "maxToolCalls", MaxToolCalls);
        ProviderOptionsJson.Set(json, "safetyIdentifier", SafetyIdentifier);
        ProviderOptionsJson.Set(json, "promptCacheKey", PromptCacheKey);
        ProviderOptionsJson.Set(json, "truncation", Wire(Truncation));
        ProviderOptionsJson.Set(json, "serviceTier", Wire(ServiceTier));
        ProviderOptionsJson.Set(json, "topLogprobs", TopLogprobs);
        ProviderOptionsJson.Set(json, "textVerbosity", Wire(TextVerbosity));
        ProviderOptionsJson.Set(json, "strictJsonSchema", StrictJsonSchema);
        if (StreamOptions is { } streamOptions)
        {
            var stream = new JsonObject();
            ProviderOptionsJson.Set(stream, "includeObfuscation", streamOptions.IncludeObfuscation);
            json["streamOptions"] = stream;
        }

        return json;
    }

    private static string? Wire<T>(T? value)
        where T : struct, Enum => value is { } set ? ProviderOptionsJson.Lower(set) : null;

    private readonly struct Reader(string providerName, JsonElement json)
    {
        public InvalidArgumentException Invalid() =>
            new(
                "providerOptions",
                json.GetRawText(),
                "invalid " + providerName + " provider options"
            );

        private JsonElement? Value(string name, bool nullable)
        {
            if (!json.TryGetProperty(name, out var value))
            {
                return null;
            }

            if (value.ValueKind != JsonValueKind.Null)
            {
                return value;
            }

            return nullable ? null : throw Invalid();
        }

        public string? String(string name, bool nullable = false)
        {
            if (Value(name, nullable) is not { } value)
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.String
                ? value.GetStringValue()
                : throw Invalid();
        }

        public T? Enum<T>(string name, bool nullable = false)
            where T : struct, System.Enum
        {
            if (String(name, nullable) is not { } text)
            {
                return null;
            }

            foreach (T candidate in System.Enum.GetValues(typeof(T)))
            {
                if (ProviderOptionsJson.Lower(candidate) == text)
                {
                    return candidate;
                }
            }

            throw Invalid();
        }

        public bool? Boolean(string name) =>
            Value(name, false) switch
            {
                null => null,
                { ValueKind: JsonValueKind.True } => true,
                { ValueKind: JsonValueKind.False } => false,
                _ => throw Invalid(),
            };

        public int? Integer(string name, int minimum, int maximum)
        {
            if (Value(name, false) is not { } value)
            {
                return null;
            }

            return
                value.ValueKind == JsonValueKind.Number
                && value.GetDouble() is var number
                && number == Math.Floor(number)
                && number >= minimum
                && number <= maximum
                ? (int)number
                : throw Invalid();
        }

        public JsonElement? Object(string name)
        {
            if (Value(name, false) is not { } value)
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.Object ? value : throw Invalid();
        }

        public Dictionary<string, string>? StringMap(string name)
        {
            if (Object(name) is not { } value)
            {
                return null;
            }

            var result = new Dictionary<string, string>(StringComparer.Ordinal);
            foreach (var property in value.EnumerateObject())
            {
                result[property.Name] =
                    property.Value.ValueKind == JsonValueKind.String
                        ? property.Value.GetStringValue()!
                        : throw Invalid();
            }

            return result;
        }

        public List<OpenResponsesInclude>? Include()
        {
            if (Value("include", false) is not { } value)
            {
                return null;
            }

            if (value.ValueKind != JsonValueKind.Array)
            {
                throw Invalid();
            }

            var result = new List<OpenResponsesInclude>();
            foreach (var item in value.EnumerateArray())
            {
                var text = item.ValueKind == JsonValueKind.String ? item.GetStringValue() : null;
                result.Add(
                    text switch
                    {
                        "reasoning.encrypted_content" =>
                            OpenResponsesInclude.ReasoningEncryptedContent,
                        "message.output_text.logprobs" =>
                            OpenResponsesInclude.MessageOutputTextLogprobs,
                        _ => throw Invalid(),
                    }
                );
            }

            return result;
        }
    }
}
