// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Gateway;

/// <summary>Automatic caching behavior. Maps to the <c>caching</c> enum.</summary>
public enum GatewayCaching
{
    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>Metric the Gateway sorts providers by. Maps to the <c>sort</c> enum.</summary>
public enum GatewaySort
{
    /// <summary><c>cost</c>.</summary>
    Cost,

    /// <summary><c>tps</c>.</summary>
    Tps,

    /// <summary><c>ttft</c>.</summary>
    Ttft,
}

/// <summary>Unified service tier intent. Maps to the <c>serviceTier</c> enum.</summary>
public enum GatewayServiceTier
{
    /// <summary><c>flex</c>.</summary>
    Flex,

    /// <summary><c>priority</c>.</summary>
    Priority,

    /// <summary><c>fast</c>.</summary>
    Fast,
}

/// <summary>Serving path of a request. Maps to the <c>speed</c> enum.</summary>
public enum GatewaySpeed
{
    /// <summary><c>fast</c>.</summary>
    Fast,
}

/// <summary>
/// The <c>gateway</c> provider options of a call. Maps to <c>GatewayProviderOptions</c>. Service-owned options the Gateway
/// adds without an SDK release go in <see cref="AdditionalProperties"/>.
/// </summary>
public sealed class GatewayProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// When <c>speed: "fast"</c> (or a <c>-fast</c> model ID) is requested and no fast provider is available, fall back to
    /// the standard model. Set to <see langword="false"/> to skip the automatic attempt at the standard version.
    /// Defaults to <see langword="true"/>.
    /// </summary>
    public bool? AllowFallbackFromFast { get; set; }

    /// <summary>Request-scoped BYOK credentials to use instead of cached credentials.</summary>
    public IDictionary<string, IList<IDictionary<string, JsonNode?>>>? Byok { get; set; }

    /// <summary>Enables automatic caching behavior when supported by the Gateway.</summary>
    public GatewayCaching? Caching { get; set; }

    /// <summary>
    /// Experimental, image models only: decode large base64 images while reading the response to reduce peak memory.
    /// Defaults to <see langword="false"/>. Maps to <c>experimental_streamingImageDecoding</c>.
    /// </summary>
    public bool? ExperimentalStreamingImageDecoding { get; set; }

    /// <summary>Filter to providers that do not train on prompt data.</summary>
    public bool? DisallowPromptTraining { get; set; }

    /// <summary>
    /// Route only to providers headquartered in these countries (ISO 3166-1 alpha-2 codes, such as <c>US</c> and <c>DE</c>),
    /// or prefix every code with <c>!</c> to exclude countries instead. A list can't mix the two.
    /// </summary>
    public IList<string>? Headquarters { get; set; }

    /// <summary>
    /// Restrict routing to provider models that satisfy every given entry: capability tags (<c>implicit-caching</c>,
    /// <c>reasoning</c>, <c>tool-use</c>, <c>vision</c>, <c>structured-output</c>) or weight-format conditions such as
    /// <c>quantization:fp8</c> and <c>!quantization:fp8</c>.
    /// </summary>
    public IList<string>? Has { get; set; }

    /// <summary>
    /// Idempotency key for <c>experimental_startBatch</c>: retries with the same key replay the original batch instead of
    /// creating a duplicate.
    /// </summary>
    public string? IdempotencyKey { get; set; }

    /// <summary>
    /// Fallback models to try in order. On decision requests, the first entry can be a conditional fallback that reruns the
    /// decision when <see cref="GatewayModelFallback.When"/> matches the primary answers.
    /// </summary>
    public IList<GatewayModelFallback>? Models { get; set; }

    /// <summary>Provider slugs that are the only ones allowed to be used.</summary>
    public IList<string>? Only { get; set; }

    /// <summary>Provider slugs specifying the provider attempt order.</summary>
    public IList<string>? Order { get; set; }

    /// <summary>Per-provider timeouts for BYOK credentials in milliseconds.</summary>
    public IDictionary<string, double>? ProviderTimeoutsByok { get; set; }

    /// <summary>Entity identifier against which quota is tracked.</summary>
    public string? QuotaEntityId { get; set; }

    /// <summary>
    /// Unified service tier intent. <see cref="GatewayServiceTier.Fast"/> is an alias for
    /// <see cref="GatewayServiceTier.Priority"/>. AI Gateway
    /// translates it into the tier option of the provider that serves the request.
    /// </summary>
    public GatewayServiceTier? ServiceTier { get; set; }

    /// <summary>
    /// Set to <see langword="false"/> to stop AI Gateway from pinning and promoting providers for this request. Session
    /// affinity is on by default for language models.
    /// </summary>
    public bool? SessionAffinity { get; set; }

    /// <summary>
    /// Stable, opaque identifier for the conversation, agent run, or workflow that this request belongs to. AI Gateway
    /// groups requests with the same ID into a session and tries the provider that served the session's last request first,
    /// so that provider's prompt cache stays warm.
    /// </summary>
    public string? SessionId { get; set; }

    /// <summary>Sort providers by a performance or cost metric before routing.</summary>
    public GatewaySort? Sort { get; set; }

    /// <summary>Request the faster serving path for models that offer one.</summary>
    public GatewaySpeed? Speed { get; set; }

    /// <summary>User-specified tags for reporting and filtering usage.</summary>
    public IList<string>? Tags { get; set; }

    /// <summary>End-user identifier for spend tracking and attribution.</summary>
    public string? User { get; set; }

    /// <summary>Filter to providers with zero data retention agreements.</summary>
    public bool? ZeroDataRetention { get; set; }

    /// <summary>
    /// Service-owned options the Gateway validates and applies at runtime. They are written after the typed options and
    /// can not replace them.
    /// </summary>
    public IDictionary<string, JsonNode?>? AdditionalProperties { get; set; }

    /// <summary>
    /// Validates the options and returns them as call provider options under <c>gateway</c>, ready for
    /// <c>LanguageModelCallOptions.ProviderOptions</c>.
    /// </summary>
    /// <exception cref="InvalidArgumentError">An option has the wrong value.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        Set(json, "allowFallbackFromFast", AllowFallbackFromFast);
        if (Byok != null)
        {
            var byok = new JsonObject();
            foreach (var pair in Byok)
            {
                var entries = new JsonArray();
                foreach (var entry in pair.Value)
                {
                    var credentials = new JsonObject();
                    foreach (var credential in entry)
                    {
                        credentials[credential.Key] = credential.Value?.DeepClone();
                    }

                    entries.Add(credentials);
                }

                byok[pair.Key] = entries;
            }

            json["byok"] = byok;
        }

        Set(json, "caching", Wire(Caching));
        Set(json, "experimental_streamingImageDecoding", ExperimentalStreamingImageDecoding);
        Set(json, "disallowPromptTraining", DisallowPromptTraining);
        Set(json, "headquarters", Headquarters);
        Set(json, "has", Has);
        Set(json, "idempotencyKey", IdempotencyKey);
        if (Models != null)
        {
            var models = new JsonArray();
            foreach (var model in Models)
            {
                models.Add(model.ToJson());
            }

            json["models"] = models;
        }

        Set(json, "only", Only);
        Set(json, "order", Order);
        if (ProviderTimeoutsByok != null)
        {
            var byok = new JsonObject();
            foreach (var pair in ProviderTimeoutsByok)
            {
                byok[pair.Key] = pair.Value;
            }

            json["providerTimeouts"] = new JsonObject { ["byok"] = byok };
        }

        Set(json, "quotaEntityId", QuotaEntityId);
        Set(json, "serviceTier", Wire(ServiceTier));
        Set(json, "sessionAffinity", SessionAffinity);
        Set(json, "sessionId", SessionId);
        Set(json, "sort", Wire(Sort));
        Set(json, "speed", Wire(Speed));
        Set(json, "tags", Tags);
        Set(json, "user", User);
        Set(json, "zeroDataRetention", ZeroDataRetention);
        if (AdditionalProperties != null)
        {
            foreach (var pair in AdditionalProperties)
            {
                if (!json.ContainsKey(pair.Key))
                {
                    json[pair.Key] = pair.Value?.DeepClone();
                }
            }
        }

        var element = JsonSerializer.SerializeToElement(json);
        var problem = GatewayDecisionProviderOptions.SafeValidateTypes(element).Error;
        if (problem != null)
        {
            throw new InvalidArgumentError(
                "providerOptions",
                element.GetRawText(),
                "invalid gateway provider options: " + problem
            );
        }

        return new Dictionary<string, JsonElement> { ["gateway"] = element };
    }

    private static string? Wire<T>(T? value)
        where T : struct, Enum
    {
        if (value is not { } member)
        {
            return null;
        }

        return Enum.IsDefined(typeof(T), member)
            ? ProviderOptionsJson.Lower(member)
            : throw new InvalidArgumentError(
                "providerOptions",
                member.ToString(),
                "invalid gateway provider options: unknown " + typeof(T).Name + " value"
            );
    }

    private static void Set(JsonObject json, string key, bool? value)
    {
        if (value is { } flag)
        {
            json[key] = flag;
        }
    }

    private static void Set(JsonObject json, string key, string? value)
    {
        if (value != null)
        {
            json[key] = value;
        }
    }

    private static void Set(JsonObject json, string key, IList<string>? values)
    {
        if (values != null)
        {
            json[key] = new JsonArray(
                values.Select(value => (JsonNode?)JsonValue.Create(value)).ToArray()
            );
        }
    }
}

/// <summary>
/// A <c>models</c> fallback: a model ID, or a model with a <see cref="When"/> condition on the primary model's answers.
/// Maps to <c>GatewayModelFallback</c>.
/// </summary>
public sealed class GatewayModelFallback
{
    /// <summary>The fallback model ID.</summary>
    public string Model { get; set; } = "";

    /// <summary>When set, the decision reruns on <see cref="Model"/> when the condition matches the primary answers.</summary>
    public DecisionFallbackCondition? When { get; set; }

    /// <summary>A fallback that is only a model ID.</summary>
    public static implicit operator GatewayModelFallback(string model) => new() { Model = model };

    internal JsonNode ToJson()
    {
        return When == null
            ? JsonValue.Create(Model)!
            : new JsonObject { ["model"] = Model, ["when"] = When.ToJson() };
    }
}

/// <summary>
/// A condition on the primary model's answers. Set the properties of one shape: <see cref="ConfidenceBelow"/>,
/// <see cref="ProbabilityBetween"/>, <see cref="Any"/>, <see cref="All"/> or <see cref="AtLeast"/>. Groups nest at most
/// five levels deep, which the SDK checks at runtime. Maps to <c>DecisionFallbackCondition</c>.
/// </summary>
public sealed class DecisionFallbackCondition
{
    /// <summary>The question ID the condition checks. Without it, the check applies to every matching question.</summary>
    public string? Question { get; set; }

    /// <summary>Matches when the confidence is below this number (0 to 1).</summary>
    public double? ConfidenceBelow { get; set; }

    /// <summary>Matches when the probability is between these two numbers (0 to 1).</summary>
    public (double Minimum, double Maximum)? ProbabilityBetween { get; set; }

    /// <summary>Matches when any of the conditions matches.</summary>
    public IList<DecisionFallbackCondition>? Any { get; set; }

    /// <summary>Matches when all of the conditions match.</summary>
    public IList<DecisionFallbackCondition>? All { get; set; }

    /// <summary>Matches when at least <c>Count</c> of the conditions match.</summary>
    public (int Count, IList<DecisionFallbackCondition> Conditions)? AtLeast { get; set; }

    internal JsonNode ToJson()
    {
        var json = new JsonObject();
        if (Question != null)
        {
            json["question"] = Question;
        }

        if (ConfidenceBelow is { } confidence)
        {
            json["confidenceBelow"] = confidence;
        }

        if (ProbabilityBetween is { } range)
        {
            json["probabilityBetween"] = new JsonArray(range.Minimum, range.Maximum);
        }

        if (Any != null)
        {
            json["any"] = List(Any);
        }

        if (All != null)
        {
            json["all"] = List(All);
        }

        if (AtLeast is { } atLeast)
        {
            json["atLeast"] = new JsonObject
            {
                ["count"] = atLeast.Count,
                ["conditions"] = List(atLeast.Conditions),
            };
        }

        return json;
    }

    private static JsonArray List(IList<DecisionFallbackCondition> conditions)
    {
        return new JsonArray(conditions.Select(condition => condition.ToJson()).ToArray());
    }
}

/// <summary>Validates <c>providerOptions.gateway</c> for decision requests.</summary>
internal static class GatewayDecisionProviderOptions
{
    /// <summary>Maps to <c>DECISION_FALLBACK_MAX_CONDITION_DEPTH</c>.</summary>
    internal const int DecisionFallbackMaxConditionDepth = 5;

    /// <summary>Maps to <c>DECISION_FALLBACK_MAX_CONDITIONS_PER_LIST</c>.</summary>
    internal const int DecisionFallbackMaxConditionsPerList = 20;

    /// <summary>Maps to <c>DECISION_FALLBACK_MAX_QUESTION_LENGTH</c>.</summary>
    internal const int DecisionFallbackMaxQuestionLength = 256;

    private const int MaxDepth = DecisionFallbackMaxConditionDepth;
    private const int MaxConditionsPerList = DecisionFallbackMaxConditionsPerList;
    private const int MaxQuestionLength = DecisionFallbackMaxQuestionLength;

    /// <summary>
    /// Validates the <c>gateway</c> provider options object against <c>gatewayDecisionProviderOptionsSchema</c>, as
    /// <c>safeValidateTypes</c> does. Service-owned keys are kept as they are.
    /// </summary>
    public static GatewayDecisionProviderOptionsResult SafeValidateTypes(JsonElement value)
    {
        var problem =
            value.ValueKind != JsonValueKind.Object ? "gateway options must be an object" : null;
        if (problem == null && value.TryGetProperty("models", out var models))
        {
            problem = Models(models);
        }

        return new GatewayDecisionProviderOptionsResult(problem == null, value, problem);
    }

    /// <summary>
    /// Validates a <see cref="JsonNode"/>, which unlike a <see cref="JsonElement"/> can carry <c>NaN</c> and
    /// infinities. A non-finite number fails every position that requires a finite number, as zod's
    /// <c>z.number()</c> does, so each one is replaced by an object, which no schema position accepts (a string would pass a string position such as <c>question</c>).
    /// </summary>
    public static GatewayDecisionProviderOptionsResult SafeValidateTypes(JsonNode? value)
    {
        if (
            value is JsonValue root
            && root.TryGetValue<double>(out var number)
            && !IsFinite(number)
        )
        {
            return new GatewayDecisionProviderOptionsResult(
                false,
                default,
                "gateway options must be an object"
            );
        }

        return SafeValidateTypes(JsonSerializer.SerializeToElement(NonFiniteToString(value)));
    }

    public static void Validate(JsonElement providerOptions)
    {
        if (
            providerOptions.ValueKind != JsonValueKind.Object
            || !providerOptions.TryGetProperty("gateway", out var gateway)
        )
        {
            return;
        }

        var problem = SafeValidateTypes(gateway).Error;

        if (problem != null)
        {
            throw new InvalidArgumentException(
                "providerOptions",
                gateway.ToString(),
                "invalid gateway provider options: " + problem
            );
        }
    }

    private static bool IsFinite(double value)
    {
        return !double.IsNaN(value) && !double.IsInfinity(value);
    }

    private static JsonNode? NonFiniteToString(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject obj:
                var copy = new JsonObject();
                foreach (var pair in obj)
                {
                    copy[pair.Key] = NonFiniteToString(pair.Value);
                }

                return copy;
            case JsonArray array:
                var items = new JsonArray();
                foreach (var item in array)
                {
                    items.Add(NonFiniteToString(item));
                }

                return items;
            case JsonValue val:
                return val.TryGetValue<double>(out var d) && !IsFinite(d)
                    ? new JsonObject
                    {
                        ["nonFiniteNumber"] = d.ToString(CultureInfo.InvariantCulture),
                    }
                    : val.DeepClone();
            default:
                return node;
        }
    }

    private static string? Models(JsonElement models)
    {
        if (models.ValueKind != JsonValueKind.Array)
        {
            return "models must be an array";
        }

        var index = 0;
        var conditional = 0;
        foreach (var entry in models.EnumerateArray())
        {
            if (entry.ValueKind == JsonValueKind.String)
            {
                index++;
                continue;
            }

            if (entry.ValueKind != JsonValueKind.Object)
            {
                return "models entries must be strings or conditional fallbacks";
            }

            conditional++;
            if (conditional > 1)
            {
                return "models supports at most one conditional decision fallback";
            }

            if (index != 0)
            {
                return "a conditional decision fallback must be the first models entry";
            }

            var problem = Fallback(entry);
            if (problem != null)
            {
                return problem;
            }

            index++;
        }

        return null;
    }

    private static string? Fallback(JsonElement entry)
    {
        foreach (var property in entry.EnumerateObject())
        {
            if (property.Name != "model" && property.Name != "when")
            {
                return "unrecognized key \"" + property.Name + "\" in a conditional fallback";
            }
        }

        if (
            !entry.TryGetProperty("model", out var model)
            || model.ValueKind != JsonValueKind.String
            || model.GetStringValue()!.Length == 0
        )
        {
            return "a conditional fallback requires a model";
        }

        return entry.TryGetProperty("when", out var when)
            ? Condition(when, 1)
            : "a conditional fallback requires a when condition";
    }

    private static string? Condition(JsonElement condition, int depth)
    {
        if (condition.ValueKind != JsonValueKind.Object)
        {
            return "a condition must be an object";
        }

        var keys = condition.EnumerateObject().Select(property => property.Name).ToArray();
        if (keys.Contains("confidenceBelow") || keys.Contains("probabilityBetween"))
        {
            return Direct(condition, keys);
        }

        if (keys.Length != 1 || (keys[0] != "any" && keys[0] != "all" && keys[0] != "atLeast"))
        {
            return "a condition must be confidenceBelow, probabilityBetween, any, all, or atLeast";
        }

        if (depth == MaxDepth)
        {
            return "conditions can be nested at most "
                + MaxDepth.ToString(CultureInfo.InvariantCulture)
                + " levels deep";
        }

        var group = condition.GetProperty(keys[0]);
        if (keys[0] != "atLeast")
        {
            return List(group, depth);
        }

        if (group.ValueKind != JsonValueKind.Object)
        {
            return "atLeast must be an object";
        }

        foreach (var property in group.EnumerateObject())
        {
            if (property.Name != "count" && property.Name != "conditions")
            {
                return "unrecognized key \"" + property.Name + "\" in atLeast";
            }
        }

        if (
            !group.TryGetProperty("count", out var count)
            || count.ValueKind != JsonValueKind.Number
            || !count.TryGetInt32(out var number)
            || number < 1
        )
        {
            return "atLeast count must be an integer of at least 1";
        }

        if (!group.TryGetProperty("conditions", out var conditions))
        {
            return "atLeast requires conditions";
        }

        var problem = List(conditions, depth);
        if (problem == null && number > conditions.GetArrayLength())
        {
            return "atLeast count cannot exceed the number of conditions";
        }

        return problem;
    }

    private static string? List(JsonElement list, int depth)
    {
        if (
            list.ValueKind != JsonValueKind.Array
            || list.GetArrayLength() < 1
            || list.GetArrayLength() > MaxConditionsPerList
        )
        {
            return "a condition list must contain between 1 and "
                + MaxConditionsPerList.ToString(CultureInfo.InvariantCulture)
                + " conditions";
        }

        foreach (var child in list.EnumerateArray())
        {
            var problem = Condition(child, depth + 1);
            if (problem != null)
            {
                return problem;
            }
        }

        return null;
    }

    private static string? Direct(JsonElement condition, string[] keys)
    {
        var allowed = keys.Contains("confidenceBelow") ? "confidenceBelow" : "probabilityBetween";
        foreach (var key in keys)
        {
            if (key != "question" && key != allowed)
            {
                return "unrecognized key \"" + key + "\" in a condition";
            }
        }

        if (
            condition.TryGetProperty("question", out var question)
            && (
                question.ValueKind != JsonValueKind.String
                || question.GetStringValue()!.Length < 1
                || question.GetStringValue()!.Length > MaxQuestionLength
            )
        )
        {
            return "question must be a string of 1 to "
                + MaxQuestionLength.ToString(CultureInfo.InvariantCulture)
                + " characters";
        }

        var value = condition.GetProperty(allowed);
        if (allowed == "confidenceBelow")
        {
            return Probability(value) ? null : "confidenceBelow must be a number between 0 and 1";
        }

        if (
            value.ValueKind != JsonValueKind.Array
            || value.GetArrayLength() != 2
            || !value.EnumerateArray().All(Probability)
        )
        {
            return "probabilityBetween must be two numbers between 0 and 1";
        }

        return value[0].GetDouble() <= value[1].GetDouble()
            ? null
            : "probabilityBetween minimum must be less than or equal to maximum";
    }

    private static bool Probability(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.Number
            && value.GetDouble() >= 0
            && value.GetDouble() <= 1;
    }
}

/// <summary>Result of <see cref="GatewayDecisionProviderOptions.SafeValidateTypes(JsonElement)"/>. Maps to the <c>safeValidateTypes</c> result.</summary>
internal sealed record GatewayDecisionProviderOptionsResult(
    bool Success,
    JsonElement Value,
    string? Error
);
