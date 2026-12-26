// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Collections;
using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;
using Vercel.AI.Util;

namespace Vercel.AI.TypeSafeAi;

/// <summary>Settings for a <see cref="TypeSafeAiDecisionModel"/>.</summary>
public class TypeSafeAiDecisionModelConfig
{
    /// <summary>Provider id, such as <c>typesafe.decision</c>.</summary>
    public string Provider { get; set; } = TypeSafeAiProvider.DecisionProviderId;

    /// <summary>API base URL, without a trailing slash.</summary>
    public string BaseUrl { get; set; } = TypeSafeAiProvider.DefaultBaseUrl;

    /// <summary>
    /// Provider headers, resolved on every call. When null, the model sends a bearer token read from
    /// <c>TYPESAFE_AI_API_KEY</c> at call time.
    /// </summary>
    public Func<
        CancellationToken,
        Task<IReadOnlyDictionary<string, string?>>
    >? Headers { get; set; }

    /// <summary>HTTP client. Not serialized.</summary>
    public HttpClient? HttpClient { get; set; }
}

/// <summary>Answers questions through the TypeSafe <c>/systemone</c> route.</summary>
#pragma warning disable CS0618
public class TypeSafeAiDecisionModel : IEvaluationDecisionCaller
#pragma warning restore CS0618
{
    private static readonly HttpClient SharedClient = new HttpClient();

    private readonly TypeSafeAiDecisionModelConfig _config;

    /// <summary>Creates a decision model. <paramref name="modelId"/> may be a model id this library does not know yet.</summary>
    public TypeSafeAiDecisionModel(string modelId, TypeSafeAiDecisionModelConfig? config = null)
    {
        ModelId = modelId ?? throw new ArgumentNullException(nameof(modelId));
        _config = config ?? new TypeSafeAiDecisionModelConfig();
    }

    /// <inheritdoc />
    public string Provider => _config.Provider;

    /// <inheritdoc />
    public string ModelId { get; }

    /// <inheritdoc />
    public string SpecificationVersion => "v4";

    /// <inheritdoc />
    public IReadOnlyList<string> SupportedQuestionTypes { get; } =
        new[] { "choice", "score", "boolean", "box" };

    /// <summary>Serializes the model id and the JSON-serializable part of the config for a workflow boundary.</summary>
    public SerializedModelOptions Serialize()
    {
        var config = new Dictionary<string, object?>
        {
            ["provider"] = _config.Provider,
            ["baseURL"] = _config.BaseUrl,
        };
        if (_config.Headers is { } headers)
        {
            config["headers"] = new Func<Dictionary<string, string>>(() =>
            {
                // Upstream resolves with resolveWith, which keeps a synchronous value synchronous. A value that
                // resolves asynchronously cannot cross the workflow boundary.
                var pending = headers(CancellationToken.None);
                if (!pending.IsCompleted)
                {
                    throw new SerializationError("Cannot serialize asynchronous model options.");
                }

                var copy = new Dictionary<string, string>();
                foreach (var pair in pending.GetAwaiter().GetResult())
                {
                    if (pair.Value != null)
                    {
                        copy[pair.Key] = pair.Value;
                    }
                }

                return copy;
            });
        }

        return ModelOptionsSerialization.SerializeModelOptions(ModelId, config);
    }

    /// <summary>
    /// Restores a model from <see cref="Serialize"/>. When no headers were serialized, authentication is read from
    /// <c>TYPESAFE_AI_API_KEY</c> at call time. The HTTP client is not serialized, so pass one to use a custom handler.
    /// </summary>
    public static TypeSafeAiDecisionModel Deserialize(
        SerializedModelOptions options,
        HttpClient? httpClient = null
    )
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return new TypeSafeAiDecisionModel(options.ModelId, DeserializeConfig(options, httpClient));
    }

    /// <summary>Reads the config written by <see cref="Serialize"/>.</summary>
    internal static TypeSafeAiDecisionModelConfig DeserializeConfig(
        SerializedModelOptions options,
        HttpClient? httpClient
    )
    {
        var config = new TypeSafeAiDecisionModelConfig { HttpClient = httpClient };
        if (
            options.Config.TryGetValue("provider", out var provider)
            && provider is string providerId
        )
        {
            config.Provider = providerId;
        }

        if (options.Config.TryGetValue("baseURL", out var baseUrl) && baseUrl is string url)
        {
            config.BaseUrl = url;
        }

        if (
            options.Config.TryGetValue("headers", out var headers)
            && headers is IDictionary<string, object?> values
        )
        {
            var copy = values
                .Where(pair => pair.Value is string)
                .ToDictionary(pair => pair.Key, pair => (string)pair.Value!);
            config.Headers = _ =>
                Task.FromResult<IReadOnlyDictionary<string, string?>>(
                    copy.ToDictionary(pair => pair.Key, pair => (string?)pair.Value)
                );
        }

        return config;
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

    /// <inheritdoc />
    public async Task<DecisionModelResult> DoDecideAsync(
        DecisionModelCall call,
        CancellationToken cancellationToken
    )
    {
        if (call == null)
        {
            throw new ArgumentNullException(nameof(call));
        }

        foreach (var pair in call.Questions)
        {
            var count = pair.Value.Criteria?.Count ?? 0;
            if (pair.Value.Type == "choice" && (count == 0 || count > 255))
            {
                throw new InvalidArgumentError(
                    "questions." + pair.Key + ".criteria",
                    pair.Value.Criteria,
                    "TypeSafe Choice questions require 1 to 255 options."
                );
            }

            if (
                pair.Value.Type == "score"
                && (
                    count == 0
                    || count > 10
                    || (
                        pair.Value.Criteria is DecisionScoreCriteria score
                        && score.Levels.Any(level => level == null)
                    )
                )
            )
            {
                throw new InvalidArgumentError(
                    "questions." + pair.Key + ".criteria",
                    pair.Value.Criteria,
                    "TypeSafe Score questions require 1 to 10 non-null levels."
                );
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

        var longContext = false;
        if (
            call.ProviderOptionsElement.ValueKind == JsonValueKind.Object
            && call.ProviderOptionsElement.TryGetProperty("typesafe", out var options)
            && options.ValueKind == JsonValueKind.Object
        )
        {
            foreach (var option in options.EnumerateObject())
            {
                if (option.Name == "longContext")
                {
                    if (
                        option.Value.ValueKind != JsonValueKind.True
                        && option.Value.ValueKind != JsonValueKind.False
                    )
                    {
                        throw new InvalidArgumentError(
                            "providerOptions.typesafe.longContext",
                            option.Value.ToString(),
                            "TypeSafe longContext must be a boolean."
                        );
                    }

                    longContext = option.Value.ValueKind == JsonValueKind.True;
                    continue;
                }

                warnings.Add(
                    new OperationWarning(
                        "unsupported",
                        feature: "providerOptions.typesafe." + option.Name
                    )
                );
            }
        }

        var questions = new JsonObject();
        foreach (var pair in call.Questions)
        {
            var question = new JsonObject
            {
                ["type"] = pair.Value.Type == "boolean" ? "noul" : pair.Value.Type,
            };
            if (pair.Value.HasInstructions)
            {
                question["instructions"] = pair.Value.Instructions?.ToNode();
            }

            if ((pair.Value.Criteria != null || pair.Value.HasCriteria) && pair.Value.Type != "box")
            {
                question["criteria"] = pair.Value.Criteria?.ToNode();
            }

            questions[pair.Key] = question;
        }

        var state = BuildState(call.State, out var images, out var assets);
        var body = new JsonObject { ["model"] = ModelId, ["state"] = state };
        if (images.Count > 0)
        {
            body["assets"] = assets;
        }

        body["questions"] = questions;

        var headers = new Dictionary<string, string?>(StringComparer.OrdinalIgnoreCase);
        if (_config.Headers is { } providerHeaders)
        {
            foreach (var pair in await providerHeaders(cancellationToken).ConfigureAwait(false))
            {
                headers[pair.Key] = pair.Value;
            }
        }
        else
        {
            headers["Authorization"] =
                "Bearer " + ApiKeys.Require(null, TypeSafeAiProvider.ApiKeyEnvironmentVariable);
            headers["User-Agent"] = ProviderExchange.UserAgent("typesafe-ai");
        }

        if (images.Count > 0 || call.Questions.Values.Any(question => question.Type == "box"))
        {
            headers["TypeSafe-Danger-Zone-Images"] = "true";
        }

        if (longContext)
        {
            headers["TypeSafe-Danger-Zone-Long-Context"] = "true";
        }

        foreach (var pair in call.Headers)
        {
            headers[pair.Key] = pair.Value;
        }

        var uri = ApiKeys.Combine(_config.BaseUrl, "/systemone");
        var requestBody = body.StringifyJson();
        using var request = new HttpRequestMessage(HttpMethod.Post, uri)
        {
            Content = RequestContent(requestBody, images),
        };
        foreach (var pair in headers)
        {
            if (
                !string.IsNullOrEmpty(pair.Value)
                && !pair.Key.Equals("Content-Type", StringComparison.OrdinalIgnoreCase)
            )
            {
                request.Headers.TryAddWithoutValidation(pair.Key, pair.Value);
            }
        }

        HttpResponseMessage response;
        try
        {
            response = await (_config.HttpClient ?? SharedClient)
                .SendAsync(request, cancellationToken)
                .ConfigureAwait(false);
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (HttpRequestException exception)
        {
            throw new ApiException(
                "Cannot connect to API: " + exception.Message,
                uri.ToString(),
                body,
                cause: exception,
                isRetryable: true
            );
        }

        using (response)
        {
            var text = await ProviderUtils
                .CancellableReads.ReadAsStringAsync(response.Content, cancellationToken)
                .ConfigureAwait(false);
            var responseHeaders = CopyHeaders(response);
            var status = (int)response.StatusCode;
            if (!response.IsSuccessStatusCode)
            {
                throw FailedResponse(
                    uri.ToString(),
                    body,
                    status,
                    response.ReasonPhrase,
                    responseHeaders,
                    text
                );
            }

            return ParseResponse(uri.ToString(), body, status, responseHeaders, text, warnings);
        }
    }

    private DecisionModelResult ParseResponse(
        string url,
        JsonObject requestBody,
        int status,
        IReadOnlyDictionary<string, string> headers,
        string text,
        IReadOnlyList<OperationWarning> warnings
    )
    {
        try
        {
            using var document = ProviderUtils.JsonStrings.ParseDocument(text);
            var root = document.RootElement.Clone();
            if (root.ValueKind != JsonValueKind.Object)
            {
                throw new FormatException("Expected an object.");
            }

            var answers = new Dictionary<string, DecisionAnswer>();
            var confidence = new JsonObject();
            var legend = new JsonObject();
            foreach (var pair in Property(root, "answers", JsonValueKind.Object).EnumerateObject())
            {
                var answer = pair.Value;
                if (answer.ValueKind != JsonValueKind.Object)
                {
                    throw new FormatException("Invalid answer.");
                }

                switch (Property(answer, "type", JsonValueKind.String).GetStringValue())
                {
                    case "choice":
                        answers[pair.Name] = new DecisionAnswer(
                            "choice",
                            choice: Property(answer, "choice", JsonValueKind.String)
                                .GetStringValue(),
                            probabilities: Probabilities(answer)
                        );
                        AddConfidence(confidence, pair.Name, answer);
                        break;
                    case "score":
                        answers[pair.Name] = new DecisionAnswer(
                            "score",
                            score: Property(answer, "score", JsonValueKind.Number).GetDouble(),
                            probabilities: Probabilities(answer)
                        );
                        AddConfidence(confidence, pair.Name, answer);
                        if (
                            answer.TryGetProperty("legend", out var legendValue)
                            && legendValue.ValueKind != JsonValueKind.Null
                        )
                        {
                            if (legendValue.ValueKind != JsonValueKind.Object)
                            {
                                throw new FormatException("Invalid legend.");
                            }

                            legend[pair.Name] = legendValue.ToNode();
                        }

                        break;
                    case "box":
                        var box = Property(answer, "box", JsonValueKind.Object);
                        answers[pair.Name] = new DecisionAnswer(
                            "box",
                            box: new DecisionBox(
                                Property(box, "top", JsonValueKind.Number).GetDouble(),
                                Property(box, "bottom", JsonValueKind.Number).GetDouble(),
                                Property(box, "left", JsonValueKind.Number).GetDouble(),
                                Property(box, "right", JsonValueKind.Number).GetDouble()
                            )
                        );
                        AddConfidence(confidence, pair.Name, answer);
                        break;
                    case "noul":
                        answers[pair.Name] = new DecisionAnswer(
                            "boolean",
                            probability: Property(answer, "noul", JsonValueKind.Number).GetDouble()
                        );
                        break;
                    default:
                        throw new FormatException("Unknown answer type.");
                }
            }

            string? model = null;
            if (
                root.TryGetProperty("model", out var modelElement)
                && modelElement.ValueKind != JsonValueKind.Null
            )
            {
                model = Property(root, "model", JsonValueKind.String).GetStringValue();
            }

            int? inputTokens = null;
            int? outputTokens = null;
            if (
                root.TryGetProperty("usage", out var usage)
                && usage.ValueKind != JsonValueKind.Null
            )
            {
                if (usage.ValueKind != JsonValueKind.Object)
                {
                    throw new FormatException("Invalid usage.");
                }

                inputTokens = OptionalInteger(usage, "input_tokens");
                outputTokens = OptionalInteger(usage, "output_tokens");
            }

            var metadata = JsonDocument
                .Parse(
                    new JsonObject
                    {
                        ["typesafe"] = new JsonObject
                        {
                            ["confidence"] = confidence,
                            ["legend"] = legend,
                        },
                    }.StringifyJson()
                )
                .RootElement.Clone();
            return new DecisionModelResult(
                answers,
                warnings: warnings,
                usage: new OperationUsage(inputTokens, outputTokens),
                rounding: new DecisionRounding(2, 2),
                providerMetadata: metadata,
                response: new ProviderResponse(headers, root, modelId: model ?? ModelId)
            );
        }
        catch (Exception exception)
            when (exception is JsonException
                || exception is FormatException
                || exception is InvalidOperationException
            )
        {
            throw new ApiException(
                "Invalid JSON response",
                url,
                requestBody,
                status,
                headers,
                text,
                exception
            );
        }
    }

    private static ApiException FailedResponse(
        string url,
        JsonObject requestBody,
        int status,
        string? statusText,
        IReadOnlyDictionary<string, string> headers,
        string text
    )
    {
        var message = statusText ?? string.Empty;
        object? data = null;
        try
        {
            using var document = ProviderUtils.JsonStrings.ParseDocument(text);
            var root = document.RootElement;
            if (root.ValueKind == JsonValueKind.Object && IsErrorEnvelope(root))
            {
                message = ErrorMessage(root);
                data = root.Clone();
            }
        }
        catch (JsonException) { }

        return new ApiException(
            message,
            url,
            requestBody,
            status,
            headers,
            text,
            isRetryable: status == 408 || status == 409 || status == 429 || status >= 500,
            data: data
        );
    }

    /// <summary>Mirrors the upstream error schema: every field is optional, but a present field must have its declared type.</summary>
    private static bool IsErrorEnvelope(JsonElement root)
    {
        return Nullish(root, "message", JsonValueKind.String)
            && Nullish(root, "error_type", JsonValueKind.String)
            && (
                !root.TryGetProperty("error", out var error)
                || error.ValueKind == JsonValueKind.Null
                || error.ValueKind == JsonValueKind.String
                || (
                    error.ValueKind == JsonValueKind.Object
                    && Nullish(error, "message", JsonValueKind.String)
                )
            );
    }

    private static bool Nullish(JsonElement element, string name, JsonValueKind kind)
    {
        return !element.TryGetProperty(name, out var value)
            || value.ValueKind == JsonValueKind.Null
            || value.ValueKind == kind;
    }

    private static string ErrorMessage(JsonElement root)
    {
        if (Text(root, "message") is { } message)
        {
            return message;
        }

        if (root.TryGetProperty("error", out var error))
        {
            if (error.ValueKind == JsonValueKind.String)
            {
                return error.GetStringValue()!;
            }

            if (error.ValueKind == JsonValueKind.Object && Text(error, "message") is { } nested)
            {
                return nested;
            }
        }

        if (root.TryGetProperty("detail", out var detail))
        {
            return detail.ValueKind == JsonValueKind.String
                ? detail.GetStringValue()!
                : detail.GetRawText();
        }

        return Text(root, "error_type") ?? "TypeSafe request failed";
    }

    private static string? Text(JsonElement element, string name)
    {
        return
            element.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String
            ? value.GetStringValue()
            : null;
    }

    private static JsonElement Property(JsonElement element, string name, JsonValueKind kind)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind != kind)
        {
            throw new FormatException("Invalid " + name + ".");
        }

        return value;
    }

    private static int? OptionalInteger(JsonElement element, string name)
    {
        if (!element.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Number)
        {
            throw new FormatException("Invalid " + name + ".");
        }

        return (int)value.GetDouble();
    }

    private static IReadOnlyDictionary<string, double> Probabilities(JsonElement answer)
    {
        var values = new Dictionary<string, double>();
        foreach (
            var item in Property(answer, "probabilities", JsonValueKind.Object).EnumerateObject()
        )
        {
            if (item.Value.ValueKind != JsonValueKind.Number)
            {
                throw new FormatException("Invalid probability.");
            }

            values[item.Name] = item.Value.GetDouble();
        }

        return values;
    }

    private static void AddConfidence(JsonObject confidence, string id, JsonElement answer)
    {
        if (
            answer.TryGetProperty("confidence", out var value)
            && value.ValueKind != JsonValueKind.Null
        )
        {
            confidence[id] = Property(answer, "confidence", JsonValueKind.Number).GetDouble();
        }
    }

    private static IReadOnlyDictionary<string, string> CopyHeaders(HttpResponseMessage response)
    {
        var headers = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var header in response.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        foreach (var header in response.Content.Headers)
        {
            headers[header.Key] = string.Join(",", header.Value);
        }

        return headers;
    }

    private sealed class StateImage
    {
        public StateImage(
            int index,
            string reference,
            bool insertReference,
            string mediaType,
            string fileName,
            byte[] bytes
        )
        {
            Index = index;
            InsertReference = insertReference;
            Reference = reference;
            MediaType = mediaType;
            FileName = fileName;
            Bytes = bytes;
        }

        public int Index { get; }

        public string Reference { get; }

        public bool InsertReference { get; }

        public string MediaType { get; }

        public string FileName { get; }

        public byte[] Bytes { get; }
    }

    private static HttpContent RequestContent(string requestBody, IReadOnlyList<StateImage> images)
    {
        if (images.Count == 0)
        {
            return ProviderExchange.Json(requestBody);
        }

        var form = new MultipartFormDataContent();
        form.Add(ProviderExchange.Json(requestBody), "request", "request.json");
        foreach (var image in images)
        {
            var part = new ByteArrayContent(image.Bytes);
            part.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue(
                image.MediaType
            );
            form.Add(part, "image-" + image.Index, image.FileName);
        }

        return form;
    }

    /// <summary>
    /// TypeSafe takes the state as a string, a JSON object, or a list. A single text or JSON part is sent as its value.
    /// With images, the parts are joined with a newline and each image is replaced by its asset reference.
    /// </summary>
    private static JsonNode? BuildState(
        IReadOnlyList<DecisionModelStatePart> items,
        out List<StateImage> images,
        out JsonObject assets
    )
    {
        images = new List<StateImage>();
        assets = new JsonObject();
        var stateStrings = new List<string>();
        foreach (var part in items)
        {
            switch (part)
            {
                case DecisionModelTextPart text:
                    stateStrings.Add(text.Text);
                    break;
                case DecisionModelJsonPart json:
                    JsonStrings(json.Value.ToNode(), stateStrings);
                    break;
            }
        }

        // Each entry is a text value or a JSON value; a skipped image adds none.
        var stateParts = new List<(bool IsText, JsonNode? Value)>();
        for (var index = 0; index < items.Count; index++)
        {
            switch (items[index])
            {
                case DecisionModelFilePart file:
                    var image = ImagePart(file, index, assets, stateStrings);
                    images.Add(image);
                    if (image.InsertReference)
                    {
                        stateParts.Add((true, JsonValue.Create(image.Reference)));
                    }

                    break;
                case DecisionModelTextPart text:
                    stateParts.Add((true, JsonValue.Create(text.Text)));
                    break;
                case DecisionModelJsonPart json:
                    stateParts.Add((false, json.Value.ToNode()));
                    break;
            }
        }

        // A single string, object, or array JSON part keeps its native value. Everything else, primitives included, is text.
        if (
            stateParts.Count == 1
            && !stateParts[0].IsText
            && (
                stateParts[0].Value is JsonObject or JsonArray
                || (stateParts[0].Value is JsonValue single && single.TryGetValue<string>(out _))
            )
        )
        {
            return stateParts[0].Value;
        }

        return string.Join(
            "\n",
            stateParts.Select(part =>
                part.IsText ? part.Value!.GetValue<string>() : part.Value?.StringifyJson() ?? "null"
            )
        );
    }

    private static void JsonStrings(JsonNode? node, List<string> strings)
    {
        switch (node)
        {
            case JsonValue value when value.TryGetValue<string>(out var text):
                strings.Add(text);
                break;
            case JsonArray array:
                foreach (var item in array)
                {
                    JsonStrings(item, strings);
                }

                break;
            case JsonObject obj:
                foreach (var pair in obj)
                {
                    JsonStrings(pair.Value, strings);
                }

                break;
        }
    }

    private static StateImage ImagePart(
        DecisionModelFilePart part,
        int index,
        JsonObject assets,
        List<string> stateStrings
    )
    {
        var mediaType = part.MediaType;
        var dataType = part.Data.DataType;
        if (dataType != "data")
        {
            throw new UnsupportedFunctionalityException(
                "TypeSafe AI decision file input: " + mediaType + " (" + dataType + ")",
                "'TypeSafe AI decision file input: "
                    + mediaType
                    + " ("
                    + dataType
                    + ")' functionality not supported."
            );
        }

        string extension;
        switch (mediaType)
        {
            case "image/png":
                extension = "png";
                break;
            case "image/jpeg":
                extension = "jpeg";
                break;
            default:
                throw new UnsupportedFunctionalityException(
                    "TypeSafe AI decision image media type: " + mediaType,
                    "'TypeSafe AI decision image media type: "
                        + mediaType
                        + "' functionality not supported."
                );
        }

        string? reference = null;
        bool? insertOption = null;
        if (
            part.ProviderOptions != null
            && part.ProviderOptions.TryGetValue("typesafe", out var typesafeOptions)
            && typesafeOptions.ValueKind == JsonValueKind.Object
            && typesafeOptions.ToNode() is JsonObject typesafe
        )
        {
            if (typesafe.TryGetPropertyValue("reference", out var node))
            {
                if (
                    node is not JsonValue value
                    || !value.TryGetValue<string>(out reference)
                    || string.IsNullOrWhiteSpace(reference)
                )
                {
                    throw new InvalidArgumentError(
                        "providerOptions.typesafe.reference",
                        node?.StringifyJson(),
                        "TypeSafe image reference must be a non-empty string."
                    );
                }
            }

            if (
                typesafe.TryGetPropertyValue("insertReference", out var insertNode)
                && insertNode is not null
            )
            {
                if (
                    insertNode is not JsonValue insertValue
                    || !insertValue.TryGetValue<bool>(out var insert)
                )
                {
                    throw new InvalidArgumentError(
                        "providerOptions.typesafe.insertReference",
                        insertNode.StringifyJson(),
                        "TypeSafe image insertReference must be a boolean."
                    );
                }

                insertOption = insert;
            }
        }

        if (insertOption == false && reference == null)
        {
            throw new InvalidArgumentError(
                "providerOptions.typesafe.reference",
                null,
                "TypeSafe images with insertReference: false need an explicit reference."
            );
        }

        // Default to random IDs to avoid accidental text matches.
        reference ??= JsonValues.GenerateId("image_");
        var insertReference = insertOption ?? !stateStrings.Any(text => text.Contains(reference));
        if (assets.ContainsKey(reference))
        {
            throw new InvalidArgumentError(
                "providerOptions.typesafe.reference",
                reference,
                "Duplicate TypeSafe image reference: " + reference
            );
        }

        var bytes = part.Data.Bytes
            ?? (
                part.Data.Base64 != null
                    ? Convert.FromBase64String(part.Data.Base64)
                    : throw new InvalidArgumentError(
                        "data",
                        null,
                        "TypeSafe image data must be a base64 string or bytes."
                    )
            );
        var fileName = part.FileName is { Length: > 0 } name
            ? name
            : "image-" + index + "." + extension;
        assets[reference] = new JsonObject { ["type"] = "image", ["part"] = "image-" + index };
        return new StateImage(index, reference, insertReference, mediaType, fileName, bytes);
    }
}

/// <summary>Deprecated alias of <see cref="TypeSafeAiDecisionModelConfig"/>.</summary>
[Obsolete("Use TypeSafeAiDecisionModelConfig instead.")]
public sealed class TypeSafeAiEvaluationModelConfig : TypeSafeAiDecisionModelConfig { }

/// <summary>Deprecated alias of <see cref="TypeSafeAiDecisionModel"/>.</summary>
[Obsolete("Use TypeSafeAiDecisionModel instead.")]
public sealed class TypeSafeAiEvaluationModel : TypeSafeAiDecisionModel
{
    /// <summary>Creates a decision model. <paramref name="modelId"/> may be a model id this library does not know yet.</summary>
    public TypeSafeAiEvaluationModel(string modelId, TypeSafeAiDecisionModelConfig? config = null)
        : base(modelId, config) { }

    /// <summary>Deprecated alias of <see cref="TypeSafeAiDecisionModel.Deserialize"/>.</summary>
    public static new TypeSafeAiEvaluationModel Deserialize(
        SerializedModelOptions options,
        HttpClient? httpClient = null
    )
    {
        if (options == null)
        {
            throw new ArgumentNullException(nameof(options));
        }

        return new TypeSafeAiEvaluationModel(
            options.ModelId,
            DeserializeConfig(options, httpClient)
        );
    }
}
