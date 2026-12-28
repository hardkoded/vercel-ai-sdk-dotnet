// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.Subquadratic;

/// <summary>
/// Answers questions through the SubQ Decisions API (<c>POST {base}/systemone</c>). Boolean questions are sent as native
/// <c>noul</c> questions. Image file parts are sent as plain base64 in a top-level <c>images</c> array. Maps to <c>DecisionSubquadraticModel</c>.
/// </summary>
public sealed class DecisionSubquadraticModel : IDecisionCaller
{
    private static readonly string[] s_supportedImageMediaTypes =
    [
        "image/jpeg",
        "image/png",
        "image/webp",
    ];

    private readonly SubquadraticProvider _provider;

    /// <summary>Creates a decision model. <paramref name="modelId"/> may be a model id this library does not know yet.</summary>
    public DecisionSubquadraticModel(SubquadraticProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
    }

    /// <inheritdoc />
    public string Provider => "subquadratic.decision";

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public IReadOnlyList<string> SupportedQuestionTypes =>
        SubquadraticModelCatalog.DecisionSupportedQuestionTypes;

    /// <summary>
    /// Serializes the model id, the endpoint, and the resolved request headers (including authentication) for a workflow boundary.
    /// Maps to <c>[WORKFLOW_SERIALIZE]</c>. The HTTP client is not serialized.
    /// </summary>
    public SerializedModelOptions Serialize() =>
        SubquadraticConfig.Serialize(_provider, Provider, ModelId);

    /// <summary>
    /// Restores a model from <see cref="Serialize"/>. Maps to <c>[WORKFLOW_DESERIALIZE]</c>. Pass <paramref name="httpClient"/> to
    /// send the requests through a custom handler.
    /// </summary>
    public static DecisionSubquadraticModel Deserialize(
        SerializedModelOptions options,
        HttpClient? httpClient = null
    ) => SubquadraticConfig.Restore(options, httpClient).DecisionModel(options.ModelId);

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

        if (
            call.Questions.Count == 0
            || call.Questions.Count > SubquadraticModelCatalog.DecisionMaxQuestions
        )
        {
            throw new InvalidArgumentException(
                "questions",
                call.Questions,
                "SubQ decisions support 1 to "
                    + SubquadraticModelCatalog.DecisionMaxQuestions
                    + " questions per request."
            );
        }

        var nativeQuestions = new JsonObject();
        foreach (var pair in call.Questions)
        {
            nativeQuestions[pair.Key] = BuildQuestion(pair.Key, pair.Value);
        }

        var (nativeState, images) = ConvertToSubquadraticState(call.State);

        var body = new JsonObject { ["model"] = ModelId, ["state"] = nativeState };
        if (images.Count > 0)
        {
            body["images"] = new JsonArray(
                images
                    .Select(
                        JsonNode? (image) =>
                            new JsonObject
                            {
                                ["mediaType"] = image.MediaType,
                                ["base64"] = image.Base64,
                            }
                    )
                    .ToArray()
            );
        }

        body["questions"] = nativeQuestions;

        var response = await PostToApi
            .PostJsonToApiAsync(
                ApiKeys.Combine(_provider.Options.BaseUrl, "systemone").ToString(),
                body,
                ResponseHandlers.CreateJsonResponseHandler<bool>(_ => true),
                SubquadraticError.SubquadraticDecisionFailedResponseHandler,
                ProviderExchange.Merge(
                    await _provider.CreateHeadersAsync(cancellationToken).ConfigureAwait(false),
                    call.Headers
                ),
                cancellationToken,
                _provider.Http.ToFetchFunction()
            )
            .ConfigureAwait(false);

        var root = response.RawValue;
        var rawBody = root.GetRawText();

        var data = RequestBodies.Read(() => body, () => ParseResponse(root, rawBody));
        if (
            data.Answers.Count != call.Questions.Count
            || call.Questions.Keys.Any(id => !data.Answers.Any(answer => answer.Name == id))
        )
        {
            throw new InvalidResponseDataException(
                root,
                "SubQ must return exactly one answer for every question."
            );
        }

        var answers = new Dictionary<string, DecisionAnswer>();
        var confidence = new JsonObject();
        var legend = new JsonObject();
        foreach (var answer in data.Answers)
        {
            answers[answer.Name] = answer.Type switch
            {
                "noul" => new DecisionAnswer("boolean", probability: answer.Probability),
                "choice" => new DecisionAnswer(
                    "choice",
                    choice: answer.Choice,
                    probabilities: answer.Probabilities
                ),
                _ => new DecisionAnswer(
                    "score",
                    score: answer.Score,
                    probabilities: answer.Probabilities
                ),
            };
            if (answer.Type != "noul" && answer.Confidence != null)
            {
                confidence[answer.Name] = answer.Confidence.Value;
            }

            if (answer.Type == "score" && answer.Legend != null)
            {
                legend[answer.Name] = answer.Legend.Value.ToNode();
            }
        }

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
            && call.ProviderOptionsElement.TryGetProperty(
                SubquadraticProvider.ProviderId,
                out var options
            )
            && options.ValueKind == JsonValueKind.Object
        )
        {
            foreach (var option in options.EnumerateObject())
            {
                warnings.Add(
                    new OperationWarning(
                        "unsupported",
                        feature: "providerOptions.subquadratic." + option.Name
                    )
                );
            }
        }

        var subquadratic = new JsonObject();
        if (data.RawUsage != null)
        {
            subquadratic["usage"] = data.RawUsage;
        }

        subquadratic["confidence"] = confidence;
        subquadratic["legend"] = legend;
        var metadata = JsonStrings.SerializeToElement(
            new JsonObject { [SubquadraticProvider.ProviderId] = subquadratic }
        );

        // SubQ returns full-precision probabilities, so no rounding is declared.
        return new DecisionModelResult(
            answers,
            warnings,
            data.Usage,
            null,
            metadata,
            new ProviderResponse(response.ResponseHeaders, root, modelId: data.Model ?? ModelId)
        );
    }

    // Maps to convertToSubquadraticState.
    private static (
        JsonNode? State,
        List<(string MediaType, string Base64)> Images
    ) ConvertToSubquadraticState(IReadOnlyList<DecisionModelStatePart> state)
    {
        var values = new List<JsonNode?>();
        var images = new List<(string MediaType, string Base64)>();
        foreach (var part in state)
        {
            switch (part)
            {
                case DecisionModelTextPart text:
                    values.Add(JsonValue.Create(text.Text));
                    break;
                case DecisionModelJsonPart json:
                    values.Add(json.Value.ToNode());
                    break;
                case DecisionModelFilePart file:
                    if (MediaTypes.GetTopLevelMediaType(file.MediaType) != "image")
                    {
                        throw new UnsupportedFunctionalityException(
                            "SubQ decision file media type: " + file.MediaType,
                            "'SubQ decision file media type: "
                                + file.MediaType
                                + "' functionality not supported."
                        );
                    }

                    var data = file.Data;
                    if (data.DataType != "data")
                    {
                        throw new UnsupportedFunctionalityException(
                            "SubQ decision file input: " + data.DataType,
                            "'SubQ decision file input: "
                                + data.DataType
                                + "' functionality not supported."
                        );
                    }

                    var mediaType =
                        MediaTypes.IsFullMediaType(file.MediaType) ? file.MediaType
                        : data.Bytes != null ? MediaTypes.DetectMediaType(data.Bytes, "image")
                        : MediaTypes.DetectMediaType(data.Base64 ?? string.Empty, "image");
                    if (mediaType == null || !s_supportedImageMediaTypes.Contains(mediaType))
                    {
                        throw new UnsupportedFunctionalityException(
                            "SubQ decision image media type: " + (mediaType ?? file.MediaType),
                            "'SubQ decision image media type: "
                                + (mediaType ?? file.MediaType)
                                + "' functionality not supported."
                        );
                    }

                    // SubQ reads images from a top-level array of plain base64 values.
                    images.Add(
                        (
                            mediaType,
                            data.Bytes != null
                                ? Convert.ToBase64String(data.Bytes)
                                : data.Base64 ?? string.Empty
                        )
                    );
                    break;
            }
        }

        // The API accepts plain text or structured JSON. A single string, object, or array is sent as is;
        // other combinations are joined as text.
        JsonNode? nativeState;
        if (values.Count == 0)
        {
            nativeState = null;
        }
        else if (
            values.Count == 1
            && (
                values[0] is JsonObject or JsonArray
                || (values[0] is JsonValue single && single.GetValueKind() == JsonValueKind.String)
            )
        )
        {
            nativeState = values[0];
        }
        else
        {
            nativeState = string.Join(
                "\n",
                values.Select(value =>
                    value is JsonValue text && text.GetValueKind() == JsonValueKind.String
                        ? text.GetValue<string>()
                        : value?.StringifyJson() ?? "null"
                )
            );
        }

        return (nativeState, images);
    }

    private static JsonObject BuildQuestion(string id, DecisionQuestion question)
    {
        if (question.Type == "box")
        {
            throw new UnsupportedFunctionalityException(
                "SubQ decision Box questions",
                "'SubQ decision Box questions' functionality not supported."
            );
        }

        if (question.Instructions == null)
        {
            throw new InvalidArgumentException(
                "questions." + id + ".instructions",
                question.Instructions,
                "SubQ decision questions require instructions."
            );
        }

        switch (question.Type)
        {
            case "boolean":
                var boolean = new JsonObject
                {
                    ["type"] = "noul",
                    ["instructions"] = question.Instructions.ToNode(),
                };
                if (question.Criteria != null)
                {
                    boolean["criteria"] = question.Criteria.ToNode();
                }

                return boolean;
            case "choice":
                var count = question.Criteria?.Count ?? 0;
                if (
                    count < SubquadraticModelCatalog.DecisionMinChoiceOptions
                    || count > SubquadraticModelCatalog.DecisionMaxChoiceOptions
                )
                {
                    throw new InvalidArgumentException(
                        "questions." + id + ".criteria",
                        question.Criteria,
                        "SubQ Choice questions support "
                            + SubquadraticModelCatalog.DecisionMinChoiceOptions
                            + " to "
                            + SubquadraticModelCatalog.DecisionMaxChoiceOptions
                            + " options."
                    );
                }

                return Native("choice", question);
            default:
                var levels = (question.Criteria as DecisionScoreCriteria)?.Levels ?? [];
                if (
                    levels.Count < SubquadraticModelCatalog.DecisionMinScoreLevels
                    || levels.Count > SubquadraticModelCatalog.DecisionMaxScoreLevels
                )
                {
                    throw new InvalidArgumentException(
                        "questions." + id + ".criteria",
                        question.Criteria,
                        "SubQ Score questions support "
                            + SubquadraticModelCatalog.DecisionMinScoreLevels
                            + " to "
                            + SubquadraticModelCatalog.DecisionMaxScoreLevels
                            + " levels."
                    );
                }

                return Native("score", question);
        }
    }

    private static JsonObject Native(string type, DecisionQuestion question)
    {
        return new JsonObject
        {
            ["type"] = type,
            ["instructions"] = question.Instructions?.ToNode(),
            ["criteria"] = question.Criteria?.ToNode(),
        };
    }

    // Maps to subquadraticDecisionResponseSchema. A response that does not fit it is an API call error.
    private static ParsedResponse ParseResponse(JsonElement root, string body)
    {
        ApiException Malformed(string reason)
        {
            return new ApiException("Type validation failed: " + reason, 200, body);
        }

        string? Text(JsonElement parent, string property)
        {
            if (
                !parent.TryGetProperty(property, out var value)
                || value.ValueKind == JsonValueKind.Null
            )
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.String
                ? value.GetStringValue()
                : throw Malformed(property + " must be a string.");
        }

        double Probability(JsonElement element, string what)
        {
            if (
                element.ValueKind != JsonValueKind.Number
                || !element.TryGetDouble(out var value)
                || value < 0
                || value > 1
            )
            {
                throw Malformed(what + " must be a number from 0 to 1.");
            }

            return value;
        }

        double? NullableProbability(JsonElement parent, string property)
        {
            return
                parent.TryGetProperty(property, out var value)
                && value.ValueKind != JsonValueKind.Null
                ? Probability(value, property)
                : null;
        }

        Dictionary<string, double> Distribution(JsonElement parent)
        {
            if (
                !parent.TryGetProperty("probabilities", out var map)
                || map.ValueKind != JsonValueKind.Object
            )
            {
                throw Malformed("probabilities must be an object.");
            }

            var result = new Dictionary<string, double>();
            foreach (var item in map.EnumerateObject())
            {
                result[item.Name] = Probability(item.Value, "probabilities");
            }

            return result;
        }

        double? NullableNumber(JsonElement parent, string property)
        {
            if (
                !parent.TryGetProperty(property, out var value)
                || value.ValueKind == JsonValueKind.Null
            )
            {
                return null;
            }

            return value.ValueKind == JsonValueKind.Number && value.TryGetDouble(out var number)
                ? number
                : throw Malformed(property + " must be a number.");
        }

        // Maps to the usage object of subquadraticDecisionResponseSchema: only the schema's keys are kept,
        // and an explicit null stays present (zod nullish()).
        JsonObject ParseRawUsage(JsonElement usage)
        {
            double FiniteCount(JsonElement value, string name)
            {
                return
                    value.ValueKind == JsonValueKind.Number
                    && value.TryGetDouble(out var number)
                    && !double.IsNaN(number)
                    && !double.IsInfinity(number)
                    ? number
                    : throw Malformed(name + " must be a finite number.");
            }

            var raw = new JsonObject();
            foreach (var key in new[] { "input_tokens", "output_tokens" })
            {
                if (usage.TryGetProperty(key, out var value))
                {
                    raw[key] =
                        value.ValueKind == JsonValueKind.Null ? null : FiniteCount(value, key);
                }
            }

            if (usage.TryGetProperty("input_tokens_details", out var details))
            {
                if (details.ValueKind == JsonValueKind.Null)
                {
                    raw["input_tokens_details"] = null;
                    return raw;
                }

                if (details.ValueKind != JsonValueKind.Object)
                {
                    throw Malformed("usage.input_tokens_details must be an object.");
                }

                var rawDetails = new JsonObject();
                if (details.TryGetProperty("multimodal_tokens", out var multimodal))
                {
                    if (multimodal.ValueKind == JsonValueKind.Null)
                    {
                        rawDetails["multimodal_tokens"] = null;
                    }
                    else if (multimodal.ValueKind != JsonValueKind.Object)
                    {
                        throw Malformed(
                            "usage.input_tokens_details.multimodal_tokens must be an object."
                        );
                    }
                    else
                    {
                        var rawMultimodal = new JsonObject();
                        foreach (var entry in multimodal.EnumerateObject())
                        {
                            rawMultimodal[entry.Name] = FiniteCount(
                                entry.Value,
                                "multimodal token count"
                            );
                        }

                        rawDetails["multimodal_tokens"] = rawMultimodal;
                    }
                }

                raw["input_tokens_details"] = rawDetails;
            }

            return raw;
        }

        if (
            root.ValueKind != JsonValueKind.Object
            || !root.TryGetProperty("answers", out var list)
            || list.ValueKind != JsonValueKind.Object
        )
        {
            throw Malformed("answers must be an object.");
        }

        var parsed = new ParsedResponse { Model = Text(root, "model") };
        foreach (var item in list.EnumerateObject())
        {
            var element = item.Value;
            if (
                element.ValueKind != JsonValueKind.Object
                || !element.TryGetProperty("type", out var type)
                || type.ValueKind != JsonValueKind.String
            )
            {
                throw Malformed("answer type must be noul, choice, or score.");
            }

            var answer = new ParsedAnswer { Name = item.Name, Type = type.GetStringValue()! };
            switch (answer.Type)
            {
                case "noul":
                    answer.Probability = element.TryGetProperty("noul", out var noul)
                        ? Probability(noul, "noul")
                        : throw Malformed("noul is required.");
                    break;
                case "choice":
                    if (
                        !element.TryGetProperty("choice", out var choice)
                        || choice.ValueKind != JsonValueKind.String
                    )
                    {
                        throw Malformed("choice must be a string.");
                    }

                    answer.Choice = choice.GetStringValue();
                    answer.Probabilities = Distribution(element);
                    answer.Confidence = NullableProbability(element, "confidence");
                    break;
                case "score":
                    if (
                        !element.TryGetProperty("score", out var score)
                        || score.ValueKind != JsonValueKind.Number
                        || !score.TryGetDouble(out var scoreValue)
                    )
                    {
                        throw Malformed("score must be a number.");
                    }

                    answer.Score = scoreValue;
                    answer.Probabilities = Distribution(element);
                    answer.Confidence = NullableProbability(element, "confidence");
                    if (
                        element.TryGetProperty("legend", out var legend)
                        && legend.ValueKind != JsonValueKind.Null
                    )
                    {
                        answer.Legend =
                            legend.ValueKind == JsonValueKind.Object
                                ? legend
                                : throw Malformed("legend must be an object.");
                    }

                    break;
                default:
                    throw Malformed("answer type must be noul, choice, or score.");
            }

            parsed.Answers.Add(answer);
        }

        if (root.TryGetProperty("usage", out var usage) && usage.ValueKind != JsonValueKind.Null)
        {
            if (usage.ValueKind != JsonValueKind.Object)
            {
                throw Malformed("usage must be an object.");
            }

            parsed.Usage = new OperationUsage(
                (int?)NullableNumber(usage, "input_tokens"),
                (int?)NullableNumber(usage, "output_tokens")
            );
            parsed.RawUsage = ParseRawUsage(usage);
        }

        return parsed;
    }

    private sealed class ParsedResponse
    {
        public string? Model { get; set; }

        public List<ParsedAnswer> Answers { get; } = [];

        public OperationUsage? Usage { get; set; }

        public JsonObject? RawUsage { get; set; }
    }

    private sealed class ParsedAnswer
    {
        public string Name { get; set; } = string.Empty;

        public string Type { get; set; } = string.Empty;

        public double? Probability { get; set; }

        public string? Choice { get; set; }

        public double? Score { get; set; }

        public Dictionary<string, double>? Probabilities { get; set; }

        public double? Confidence { get; set; }

        public JsonElement? Legend { get; set; }
    }
}
