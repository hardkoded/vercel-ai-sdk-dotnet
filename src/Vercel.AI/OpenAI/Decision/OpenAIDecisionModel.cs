// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenAI;

/// <summary>Answers questions through the OpenAI Decisions API (<c>POST /decisions</c>).</summary>
#pragma warning disable CS0618
public sealed class OpenAIDecisionModel : IEvaluationDecisionCaller
#pragma warning restore CS0618
{
    private const int MaxSafetyIdentifierLength = 128;
    private const int InputJsonMaxDepth = 32;
    private const int InputJsonMaxValues = 10_000;
    private const int InputJsonMaxBytes = 256 * 1024;

    private static readonly JsonSerializerOptions Text = new JsonSerializerOptions
    {
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly OpenAIProvider _provider;

    /// <summary>Creates a decision model.</summary>
    public OpenAIDecisionModel(OpenAIProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
    }

    /// <inheritdoc />
    public string Provider => _provider.Name + ".decision";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public IReadOnlyList<string> SupportedQuestionTypes { get; } =
        new[] { "choice", "score", "boolean" };

    /// <summary>
    /// Serializes the model id, the endpoint, and the resolved request headers (including authentication) for a workflow boundary.
    /// Maps to <c>[WORKFLOW_SERIALIZE]</c>. The HTTP client is not serialized.
    /// </summary>
    public SerializedModelOptions Serialize()
    {
        var task = _provider.CreateOpenAIHeadersAsync();
        if (!task.IsCompleted)
        {
            throw new SerializationError("Cannot serialize asynchronous model options.");
        }

        var headers = new Dictionary<string, string>();
        foreach (var pair in task.GetAwaiter().GetResult())
        {
            if (pair.Value != null)
            {
                headers[pair.Key] = pair.Value;
            }
        }

        var config = new Dictionary<string, object?>
        {
            ["provider"] = Provider,
            ["baseURL"] = _provider.Options.BaseUrl,
            ["headers"] = headers,
        };
        return ModelOptionsSerialization.SerializeModelOptions(ModelId, config);
    }

    /// <summary>
    /// Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>. Pass <paramref name="httpClient"/> to
    /// send the requests through a custom handler.
    /// </summary>
    public static OpenAIDecisionModel Deserialize(
        SerializedModelOptions options,
        HttpClient? httpClient = null
    )
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        var providerOptions = new OpenAIOptions();
        if (options.Config.TryGetValue("baseURL", out var baseUrl) && AsString(baseUrl) is { } url)
        {
            providerOptions.BaseUrl = url;
        }

        if (options.Config.TryGetValue("headers", out var headers))
        {
            switch (headers)
            {
                case JsonElement { ValueKind: JsonValueKind.Object } element:
                    foreach (var property in element.EnumerateObject())
                    {
                        if (property.Value.ValueKind == JsonValueKind.String)
                        {
                            Restore(
                                providerOptions,
                                property.Name,
                                property.Value.GetStringValue()!
                            );
                        }
                    }

                    break;
                case IDictionary<string, object?> values:
                    foreach (var pair in values)
                    {
                        if (AsString(pair.Value) is { } value)
                        {
                            Restore(providerOptions, pair.Key, value);
                        }
                    }

                    break;
                case IDictionary<string, string> strings:
                    foreach (var pair in strings)
                    {
                        Restore(providerOptions, pair.Key, pair.Value);
                    }

                    break;
            }
        }

        // Resolved authentication that is not a bearer token (for example Basic) lives in Headers and overrides the
        // generated header, but the provider still looks up an API key first. Upstream restores resolved headers
        // directly, so give the lookup a placeholder that never reaches the request.
        if (
            providerOptions.ApiKey is null
            && providerOptions.Headers.Keys.Any(name =>
                name.Equals("Authorization", StringComparison.OrdinalIgnoreCase)
            )
        )
        {
            providerOptions.ApiKey = "restored-from-serialized-headers";
        }

        var provider = new OpenAIProvider(httpClient ?? new HttpClient(), providerOptions);
        return new OpenAIDecisionModel(provider, options.ModelId);
    }

    /// <summary>Deprecated. Use <see cref="DoDecideAsync(DecisionModelCall, CancellationToken)"/>.</summary>
    [Obsolete("Use DoDecideAsync instead.")]
    public async Task<EvaluationModelResult> DoEvaluateAsync(
        EvaluationModelCall call,
        CancellationToken cancellationToken
    )
    {
        return EvaluationModelResult.From(
            await DoDecideAsync(call, cancellationToken).ConfigureAwait(false)
        );
    }

    /// <summary>Sends every question in one Decisions request.</summary>
    public async Task<DecisionModelResult> DoDecideAsync(
        DecisionModelCall call,
        CancellationToken cancellationToken = default
    )
    {
        if (call == null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        string? safetyIdentifier = null;
        string? promptCacheKey = null;
        var warnings = new List<OperationWarning>();
        if (call.MaxOutputTokens != null)
        {
            warnings.Add(new OperationWarning("unsupported", feature: "maxOutputTokens"));
        }

        if (call.Reasoning != null)
        {
            warnings.Add(new OperationWarning("unsupported", feature: "reasoning"));
        }
        if (
            call.ProviderOptionsElement.ValueKind == JsonValueKind.Object
            && call.ProviderOptionsElement.TryGetProperty("openai", out var openai)
            && openai.ValueKind == JsonValueKind.Object
        )
        {
            foreach (var option in openai.EnumerateObject())
            {
                if (option.Name == "safetyIdentifier")
                {
                    if (
                        option.Value.ValueKind != JsonValueKind.String
                        || option.Value.GetStringValue()!.Length > MaxSafetyIdentifierLength
                    )
                    {
                        throw new InvalidArgumentException(
                            "providerOptions",
                            option.Value.ToString(),
                            "invalid openai provider options: safetyIdentifier must be a string of at most "
                                + MaxSafetyIdentifierLength.ToString(CultureInfo.InvariantCulture)
                                + " characters"
                        );
                    }

                    safetyIdentifier = option.Value.GetStringValue();
                }
                else if (option.Name == "promptCacheKey")
                {
                    if (option.Value.ValueKind != JsonValueKind.String)
                    {
                        throw new InvalidArgumentException(
                            "providerOptions",
                            option.Value.ToString(),
                            "invalid openai provider options: promptCacheKey must be a string"
                        );
                    }

                    promptCacheKey = option.Value.GetStringValue();
                }
                else
                {
                    warnings.Add(
                        new OperationWarning(
                            "unsupported",
                            feature: "providerOptions.openai." + option.Name
                        )
                    );
                }
            }
        }

        var body = new JsonObject { ["model"] = ModelId };
        if (safetyIdentifier != null)
        {
            body["safety_identifier"] = safetyIdentifier;
        }
        if (promptCacheKey != null)
        {
            body["prompt_cache_key"] = promptCacheKey;
        }

        body["input"] = BuildInput(call.State);
        var questions = new JsonArray();
        foreach (var pair in call.Questions)
        {
            questions.Add(BuildQuestion(pair.Key, pair.Value));
        }

        body["questions"] = questions;
        var headers = new Dictionary<string, string?>();
        foreach (var pair in call.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        var response = await _provider
            .Http.SendJsonStringAsync(
                HttpMethod.Post,
                ApiKeys.Combine(_provider.Options.BaseUrl, "decisions"),
                body.ToJsonString(Text),
                await _provider
                    .CreateOpenAIHeadersAsync(headers, cancellationToken)
                    .ConfigureAwait(false),
                cancellationToken
            )
            .ConfigureAwait(false);
        using var document = ParseDocument(response.Body);
        var root = document.RootElement.Clone();
        var parsed = ParseAnswers(root, response.Body);

        var answers = new Dictionary<string, DecisionAnswer>();
        foreach (var answer in parsed)
        {
            if (answer.Type == "refusal")
            {
                if (answer.Name == null)
                {
                    throw new InvalidResponseDataException(
                        root,
                        "OpenAI Decisions refused an unnamed question."
                    );
                }

                answers[answer.Name] = new DecisionAnswer("refusal");
                continue;
            }

            if (answer.Type == "predicate")
            {
                answers[answer.Name!] = new DecisionAnswer(
                    "boolean",
                    probability: answer.Probability
                );
                continue;
            }

            var probabilities = new Dictionary<string, double>();
            foreach (var item in answer.Probabilities!)
            {
                if (probabilities.ContainsKey(item.Key))
                {
                    throw new InvalidResponseDataException(
                        root,
                        "Decisions returned duplicate probability values."
                    );
                }

                probabilities[item.Key] = item.Value;
            }

            answers[answer.Name!] =
                answer.Type == "choice"
                    ? new DecisionAnswer(
                        "choice",
                        choice: answer.Choice,
                        probabilities: probabilities
                    )
                    : new DecisionAnswer(
                        "score",
                        score: answer.Score,
                        probabilities: probabilities
                    );
        }

        var names = parsed.Select(answer => answer.Name).ToArray();
        if (
            names.Length != call.Questions.Count
            || names.Distinct().Count() != names.Length
            || names.Any(name => name == null || !call.Questions.ContainsKey(name))
        )
        {
            throw new InvalidResponseDataException(
                root,
                "Decisions must return exactly one answer for every question."
            );
        }

        OperationUsage? usage = null;
        JsonElement? rawUsage = null;
        if (
            root.TryGetProperty("usage", out var usageElement)
            && usageElement.ValueKind == JsonValueKind.Object
        )
        {
            rawUsage = usageElement;
            usage = new OperationUsage(
                Count(usageElement, "input_tokens"),
                Count(usageElement, "output_tokens")
            );
        }

        var confidence = new JsonObject();
        foreach (var answer in parsed)
        {
            if ((answer.Type == "choice" || answer.Type == "score") && answer.Confidence != null)
            {
                confidence[answer.Name!] = answer.Confidence.Value;
            }
        }

        var metadata = new JsonObject();
        if (rawUsage != null)
        {
            metadata["usage"] = rawUsage.Value.ToNode();
        }

        metadata["confidence"] = confidence;
        var providerMetadata = JsonSerializer.SerializeToElement(
            new JsonObject { ["openai"] = metadata }
        );
        string? modelId = null;
        if (
            root.TryGetProperty("model", out var modelElement)
            && modelElement.ValueKind == JsonValueKind.String
        )
        {
            modelId = modelElement.GetStringValue();
        }

        return new DecisionModelResult(
            answers,
            warnings,
            usage,
            // The Decisions API reports probabilities and scores to two decimal places.
            new DecisionRounding(2, 2),
            providerMetadata,
            new ProviderResponse(response.Headers, root, modelId: modelId ?? ModelId)
        );
    }

    private static int? Count(JsonElement usage, string name)
    {
        if (
            usage.TryGetProperty(name, out var value)
            && value.ValueKind == JsonValueKind.Number
            && value.TryGetInt32(out var count)
        )
        {
            return count;
        }

        return null;
    }

    private static JsonDocument ParseDocument(string body)
    {
        try
        {
            return JsonStrings.ParseDocument(string.IsNullOrWhiteSpace(body) ? "{}" : body);
        }
        catch (JsonException exception)
        {
            throw new ApiException("Invalid JSON response", 200, body, exception);
        }
    }

    private static readonly string[] ImageMediaTypes =
    {
        "image/png",
        "image/jpeg",
        "image/webp",
        "image/gif",
    };

    private static JsonArray BuildInput(IReadOnlyList<DecisionModelStatePart> state)
    {
        var content = new JsonArray();
        foreach (var part in state)
        {
            if (part is DecisionModelTextPart text)
            {
                content.Add(new JsonObject { ["type"] = "input_text", ["text"] = text.Text });
                continue;
            }

            if (part is DecisionModelJsonPart json)
            {
                var serialized = JsonSerializer.Serialize(json.Value, Text);
                content.Add(
                    IsInputJsonData(json.Value, serialized)
                        ? new JsonObject
                        {
                            ["type"] = "input_json",
                            ["data"] = JsonStrings.ParseNode(serialized),
                        }
                        : new JsonObject { ["type"] = "input_text", ["text"] = serialized }
                );
                continue;
            }

            var file = (DecisionModelFilePart)part;
            var mediaType = file.MediaType;
            var dataType = file.Data.DataType;
            if (dataType != "data")
            {
                throw new UnsupportedFunctionalityException(
                    "OpenAI decision file input",
                    "'OpenAI decision file input: "
                        + mediaType
                        + " ("
                        + dataType
                        + ")' functionality not supported."
                );
            }

            var bytes = file.Data.Bytes;
            var base64Text = file.Data.Base64 ?? string.Empty;
            // Direct DoDecideAsync calls can bypass the media type detection in DecisionState.
            var resolved =
                MediaTypes.IsFullMediaType(mediaType) ? mediaType
                : bytes != null ? MediaTypes.DetectMediaType(bytes, "image")
                : MediaTypes.DetectMediaType(base64Text, "image");
            if (resolved == null || !ImageMediaTypes.Contains(resolved))
            {
                throw new UnsupportedFunctionalityException(
                    "OpenAI decision image media type",
                    "'OpenAI decision image media type: "
                        + mediaType
                        + "' functionality not supported."
                );
            }

            var base64 = bytes != null ? Convert.ToBase64String(bytes) : base64Text;
            var image = new JsonObject
            {
                ["type"] = "input_image",
                ["image_url"] = "data:" + resolved + ";base64," + base64,
            };
            if (
                file.ProviderOptions != null
                && file.ProviderOptions.TryGetValue("openai", out var openAIOptions)
                && openAIOptions.ValueKind == JsonValueKind.Object
                && openAIOptions.TryGetProperty("imageDetail", out var detail)
                && detail.ValueKind != JsonValueKind.Null
                && detail.ValueKind != JsonValueKind.Undefined
            )
            {
                image["detail"] = detail.ToNode();
            }

            content.Add(image);
        }

        return new JsonArray(new JsonObject { ["role"] = "user", ["content"] = content });
    }

    private static bool IsInputJsonData(JsonElement value, string serialized)
    {
        var hasInputJsonShape =
            value.ValueKind == JsonValueKind.Array
                ? value.GetArrayLength() > 0 && value.EnumerateArray().All(IsJsonObject)
                : IsJsonObject(value);
        return hasInputJsonShape && FitsInputJsonLimits(value, serialized);
    }

    private static bool FitsInputJsonLimits(JsonElement value, string serialized)
    {
        var count = 0;
        bool Visit(JsonElement node, int depth)
        {
            count++;
            if (count > InputJsonMaxValues)
            {
                return false;
            }

            if (node.ValueKind != JsonValueKind.Object && node.ValueKind != JsonValueKind.Array)
            {
                return true;
            }

            if (depth > InputJsonMaxDepth)
            {
                return false;
            }

            return node.ValueKind == JsonValueKind.Array
                ? node.EnumerateArray().All(child => Visit(child, depth + 1))
                : node.EnumerateObject().All(property => Visit(property.Value, depth + 1));
        }

        return Visit(value, 1) && Encoding.UTF8.GetByteCount(serialized) <= InputJsonMaxBytes;
    }

    private static bool IsJsonObject(JsonElement value)
    {
        return value.ValueKind == JsonValueKind.Object;
    }

    private static string ToText(DecisionInput input)
    {
        return input.Value.ValueKind == JsonValueKind.String
            ? input.Value.GetStringValue()!
            : JsonSerializer.Serialize(input.Value, Text);
    }

    // Instructions are left out when absent, so the wire order stays type, name, instructions, then the options.
    private static JsonObject WithInstructions(
        JsonObject question,
        string? instructions,
        string optionsName,
        JsonArray options
    )
    {
        if (instructions != null)
        {
            question["instructions"] = instructions;
        }

        question[optionsName] = options;
        return question;
    }

    private static JsonObject BuildQuestion(string name, DecisionQuestion question)
    {
        var instructions = question.Instructions == null ? null : ToText(question.Instructions);
        switch (question.Type)
        {
            case "boolean":
                var parts = new List<string>();
                if (instructions != null)
                {
                    parts.Add(instructions);
                }

                var criteria = question.Criteria as DecisionBooleanCriteria;
                if (criteria?.True != null)
                {
                    parts.Add("Criteria for true:\n" + ToText(criteria.True));
                }

                if (criteria?.False != null)
                {
                    parts.Add("Criteria for false:\n" + ToText(criteria.False));
                }

                return new JsonObject
                {
                    ["type"] = "predicate",
                    ["name"] = name,
                    ["instructions"] = string.Join("\n\n", parts),
                };
            case "choice":
                var choices = new JsonArray();
                foreach (var option in ((DecisionChoiceCriteria)question.Criteria!).Options)
                {
                    var choice = new JsonObject { ["value"] = option.Key };
                    if (option.Value != null)
                    {
                        choice["description"] = ToText(option.Value);
                    }

                    choices.Add(choice);
                }

                return WithInstructions(
                    new JsonObject { ["type"] = "choice", ["name"] = name },
                    instructions,
                    "choices",
                    choices
                );
            default:
                var levels = new JsonArray();
                var index = 0;
                foreach (var description in ((DecisionScoreCriteria)question.Criteria!).Levels)
                {
                    // Score criteria have no separate labels; indices identify each level.
                    var level = new JsonObject
                    {
                        ["label"] = index.ToString(CultureInfo.InvariantCulture),
                    };
                    if (description != null)
                    {
                        level["description"] = ToText(description);
                    }

                    levels.Add(level);
                    index++;
                }

                return WithInstructions(
                    new JsonObject { ["type"] = "score", ["name"] = name },
                    instructions,
                    "levels",
                    levels
                );
        }
    }

    private static List<ParsedAnswer> ParseAnswers(JsonElement root, string body)
    {
        ApiException Malformed(string reason)
        {
            return new ApiException("Type validation failed: " + reason, 200, body);
        }

        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("answers", out var list)
            || list.ValueKind != JsonValueKind.Array
        )
        {
            throw Malformed("answers must be an array.");
        }

        double Probability(JsonElement element, string property)
        {
            if (
                !element.TryGetProperty(property, out var value)
                || value.ValueKind != JsonValueKind.Number
                || value.GetDouble() < 0
                || value.GetDouble() > 1
            )
            {
                throw Malformed(property + " must be a number between 0 and 1.");
            }

            return value.GetDouble();
        }

        var result = new List<ParsedAnswer>();
        foreach (var element in list.EnumerateArray())
        {
            if (
                element.ValueKind != JsonValueKind.Object
                || !element.TryGetProperty("type", out var typeElement)
                || typeElement.ValueKind != JsonValueKind.String
            )
            {
                throw Malformed("answer type is required.");
            }

            var type = typeElement.GetStringValue()!;
            string? name = null;
            if (
                element.TryGetProperty("name", out var nameElement)
                && nameElement.ValueKind == JsonValueKind.String
            )
            {
                name = nameElement.GetStringValue();
            }
            else if (
                type != "refusal"
                || !element.TryGetProperty("name", out nameElement)
                || nameElement.ValueKind != JsonValueKind.Null
            )
            {
                throw Malformed("answer name must be a string.");
            }

            var answer = new ParsedAnswer { Type = type, Name = name };
            switch (type)
            {
                case "refusal":
                    break;
                case "predicate":
                    answer.Probability = Probability(element, "probability");
                    break;
                case "choice":
                case "score":
                    if (type == "choice")
                    {
                        if (
                            !element.TryGetProperty("choice", out var choice)
                            || choice.ValueKind != JsonValueKind.String
                        )
                        {
                            throw Malformed("choice must be a string.");
                        }

                        answer.Choice = choice.GetStringValue();
                    }
                    else
                    {
                        if (
                            !element.TryGetProperty("score", out var score)
                            || score.ValueKind != JsonValueKind.Number
                        )
                        {
                            throw Malformed("score must be a number.");
                        }

                        answer.Score = score.GetDouble();
                    }

                    if (
                        element.TryGetProperty("confidence", out var confidence)
                        && confidence.ValueKind == JsonValueKind.Number
                    )
                    {
                        answer.Confidence = Probability(element, "confidence");
                    }

                    if (
                        !element.TryGetProperty("probabilities", out var probabilities)
                        || probabilities.ValueKind != JsonValueKind.Array
                    )
                    {
                        throw Malformed("probabilities must be an array.");
                    }

                    answer.Probabilities = new List<KeyValuePair<string, double>>();
                    foreach (var item in probabilities.EnumerateArray())
                    {
                        if (
                            item.ValueKind != JsonValueKind.Object
                            || !item.TryGetProperty("value", out var value)
                        )
                        {
                            throw Malformed("probability value is required.");
                        }

                        string key;
                        if (type == "choice" && value.ValueKind == JsonValueKind.String)
                        {
                            key = value.GetStringValue()!;
                        }
                        else if (
                            type == "score"
                            && value.ValueKind == JsonValueKind.Number
                            && value.TryGetInt32(out var level)
                            && level >= 0
                        )
                        {
                            key = level.ToString(CultureInfo.InvariantCulture);
                        }
                        else
                        {
                            throw Malformed("probability value has the wrong type.");
                        }

                        answer.Probabilities.Add(
                            new KeyValuePair<string, double>(key, Probability(item, "probability"))
                        );
                    }

                    break;
                default:
                    throw Malformed("unknown answer type.");
            }

            result.Add(answer);
        }

        return result;
    }

    private sealed class ParsedAnswer
    {
        public string Type { get; set; } = string.Empty;

        public string? Name { get; set; }

        public string? Choice { get; set; }

        public double? Score { get; set; }

        public double? Probability { get; set; }

        public double? Confidence { get; set; }

        public List<KeyValuePair<string, double>>? Probabilities { get; set; }
    }

    private static void Restore(OpenAIOptions options, string name, string value)
    {
        const string BearerPrefix = "Bearer ";
        if (
            name.Equals("authorization", StringComparison.OrdinalIgnoreCase)
            && value.StartsWith(BearerPrefix, StringComparison.OrdinalIgnoreCase)
        )
        {
            options.ApiKey = value.Substring(BearerPrefix.Length);
        }
        else if (name.Equals("user-agent", StringComparison.OrdinalIgnoreCase))
        {
            // The provider appends its suffix to every request, so drop the one serialized with the headers.
            var suffix = OpenAIProvider.UserAgentSuffix;
            var stripped = value.EndsWith(suffix, StringComparison.Ordinal)
                ? value.Substring(0, value.Length - suffix.Length).Trim()
                : value;
            if (stripped.Length > 0)
            {
                options.Headers[name] = stripped;
            }
        }
        else
        {
            options.Headers[name] = value;
        }
    }

    private static string? AsString(object? value)
    {
        return value switch
        {
            string text => text,
            JsonElement { ValueKind: JsonValueKind.String } element => element.GetStringValue(),
            _ => null,
        };
    }
}
