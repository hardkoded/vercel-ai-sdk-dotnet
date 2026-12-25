// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using Vercel.AI.OpenAICompatible;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Subquadratic;

/// <summary>
/// SubQ chat completions over the OpenAI-compatible protocol. The model keeps its serializable settings and rebuilds the
/// OpenAI-compatible model from them, so the URL and request adapters survive workflow serialization. Maps to <c>SubquadraticChatLanguageModel</c>.
/// </summary>
public sealed class SubquadraticChatLanguageModel : ILanguageModel
{
    // SubQ returns reasoning only as an encrypted trace in `reasoning`. The trace is exposed as empty reasoning text with
    // `encryptedContent` in provider metadata, and sent back as `reasoning_content`, which SubQ decrypts into the prompt.
    // Reasoning that does not match is passed through as text.
    private static readonly Regex s_encryptedReasoning = new(
        @"^rt1\.\d+\.[A-Za-z0-9+/=]+\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    // Matches every prefix of an encrypted trace.
    private static readonly Regex s_encryptedReasoningPrefix = new(
        @"^(?:r(?:t(?:1(?:\.(?:\d+(?:\.[A-Za-z0-9+/=]*)?)?)?)?)?)?\z",
        RegexOptions.CultureInvariant,
        TimeSpan.FromSeconds(1)
    );

    private readonly SubquadraticProvider _provider;
    private readonly OpenAICompatibleLanguageModel _chat;

    /// <summary>Creates a chat model. <paramref name="modelId"/> may be a model id this library does not know yet.</summary>
    public SubquadraticChatLanguageModel(SubquadraticProvider provider, string modelId)
    {
        _provider = provider ?? throw new ArgumentNullException(nameof(provider));
        _chat = new OpenAICompatibleLanguageModel(provider, modelId);
    }

    /// <inheritdoc />
    public string SpecificationVersion => _chat.SpecificationVersion;

    /// <inheritdoc />
    public string Provider => _chat.Provider;

    /// <inheritdoc />
    public string ModelId => _chat.ModelId;

    /// <inheritdoc />
    public IReadOnlyDictionary<string, string> SupportedUrls => _chat.SupportedUrls;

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
    public static SubquadraticChatLanguageModel Deserialize(
        SerializedModelOptions options,
        HttpClient? httpClient = null
    )
    {
        var provider = SubquadraticConfig.Restore(options, httpClient);
        return new SubquadraticChatLanguageModel(provider, options.ModelId);
    }

    /// <inheritdoc />
    public async Task<LanguageModelGenerateResult> DoGenerateAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var result = await _chat
            .DoGenerateAsync(WithEncryptedReasoningAsText(options), cancellationToken)
            .ConfigureAwait(false);
        var content = result
            .Content.Select(part =>
                part is GeneratedReasoning reasoning && IsEncryptedReasoning(reasoning.Text)
                    ? new GeneratedReasoning(
                        string.Empty,
                        WithEncryptedContent(reasoning.ProviderMetadata, reasoning.Text)
                    )
                    : part
            )
            .ToList();
        return result.WithContent(content);
    }

    /// <inheritdoc />
    public async Task<LanguageModelStreamResult> DoStreamAsync(
        LanguageModelCallOptions options,
        CancellationToken cancellationToken
    )
    {
        var result = await _chat
            .DoStreamAsync(WithEncryptedReasoningAsText(options), cancellationToken)
            .ConfigureAwait(false);
        return new LanguageModelStreamResult(
            CreateEncryptedReasoningTransform(result.Stream, cancellationToken),
            result.Request,
            result.Response,
            result
        );
    }

    /// <summary>
    /// Adapts the OpenAI-compatible request body to what the Chat Completions API accepts. SubQ rejects any <c>temperature</c>
    /// other than 1, and forced tool choice returns tool calls as text instead of <c>tool_calls</c>.
    /// Maps to <c>transformSubquadraticRequestBody</c>.
    /// </summary>
    internal static JsonObject TransformSubquadraticRequestBody(
        JsonObject args,
        IList<CallWarning> warnings
    )
    {
        var temperature = args["temperature"];
        if (temperature != null && !IsOne(temperature))
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "temperature",
                    "SubQ only supports a temperature of 1. temperature is omitted."
                )
            );
            args.Remove("temperature");
        }

        var toolChoice = args["tool_choice"];
        var isRequired =
            toolChoice is JsonValue value
            && value.TryGetValue<string>(out var text)
            && text == "required";
        if (isRequired)
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "toolChoice",
                    "toolChoice 'required' is not supported by this model because it does not return forced tool calls as tool calls. "
                        + "Using 'auto' instead. Instruct the model to use a tool in the prompt and verify that a tool call was made."
                )
            );
        }

        var toolName =
            toolChoice is JsonObject choice
            && choice["function"] is JsonObject function
            && function["name"] is JsonValue name
            && name.TryGetValue<string>(out var toolNameValue)
                ? toolNameValue
                : null;
        if (toolName != null)
        {
            warnings.Add(
                new CallWarning(
                    "unsupported",
                    "toolChoice",
                    "toolChoice 'tool' is not supported by this model because it does not return forced tool calls as tool calls. "
                        + "Only the '"
                        + toolName
                        + "' tool is sent with 'auto' tool choice. "
                        + "Instruct the model to use the tool in the prompt and verify that a tool call was made."
                )
            );
            if (args["tools"] is JsonArray tools)
            {
                var filtered = new JsonArray();
                foreach (var tool in tools)
                {
                    if (
                        tool is JsonObject toolObject
                        && toolObject["function"] is JsonObject toolFunction
                        && toolFunction["name"] is JsonValue toolFunctionName
                        && toolFunctionName.TryGetValue<string>(out var candidate)
                        && candidate == toolName
                    )
                    {
                        filtered.Add(tool.DeepClone());
                    }
                }

                args["tools"] = filtered;
            }
        }

        if (isRequired || toolName != null)
        {
            args["tool_choice"] = "auto";
        }

        return args;
    }

    private static bool IsOne(JsonNode node)
    {
        return node is JsonValue value && value.TryGetValue<double>(out var number) && number == 1;
    }

    private static bool IsEncryptedReasoning(string text) => s_encryptedReasoning.IsMatch(text);

    // Maps to withEncryptedContent.
    private static JsonElement WithEncryptedContent(
        JsonElement? providerMetadata,
        string encryptedContent
    )
    {
        var metadata = providerMetadata is { ValueKind: JsonValueKind.Object } existing
            ? (JsonObject)existing.ToNode()!
            : new JsonObject();
        var subquadratic = metadata[SubquadraticProvider.ProviderId] is JsonObject current
            ? (JsonObject)current.DeepClone()
            : new JsonObject();
        subquadratic["encryptedContent"] = encryptedContent;
        metadata[SubquadraticProvider.ProviderId] = subquadratic;
        return JsonSerializer.SerializeToElement(metadata);
    }

    // Maps to withEncryptedReasoningAsText.
    private static LanguageModelCallOptions WithEncryptedReasoningAsText(
        LanguageModelCallOptions options
    )
    {
        var changed = false;
        var prompt = new List<ModelMessage>(options.Prompt.Count);
        foreach (var message in options.Prompt)
        {
            if (message is not AssistantModelMessage assistant)
            {
                prompt.Add(message);
                continue;
            }

            var messageChanged = false;
            var parts = new List<AssistantContentPart>(assistant.Parts.Count);
            foreach (var part in assistant.Parts)
            {
                if (
                    part is AssistantReasoningPart reasoning
                    && reasoning.ProviderOptions is { } providerOptions
                    && providerOptions.TryGetValue(SubquadraticProvider.ProviderId, out var own)
                    && own.ValueKind == JsonValueKind.Object
                    && own.TryGetProperty("encryptedContent", out var encrypted)
                    && encrypted.ValueKind == JsonValueKind.String
                )
                {
                    parts.Add(
                        new AssistantReasoningPart(encrypted.GetStringValue()!, providerOptions)
                    );
                    messageChanged = true;
                }
                else
                {
                    parts.Add(part);
                }
            }

            if (messageChanged)
            {
                changed = true;
                prompt.Add(
                    new AssistantModelMessage(parts) { ProviderOptions = assistant.ProviderOptions }
                );
            }
            else
            {
                prompt.Add(message);
            }
        }

        if (!changed)
        {
            return options;
        }

        var copy = options.Copy();
        copy.Prompt = prompt;
        return copy;
    }

    // Holds reasoning deltas while they can still be an encrypted trace, so a trace split across chunks is never emitted as
    // text. Other reasoning is released as soon as it stops matching. Maps to createEncryptedReasoningTransform.
    private static async IAsyncEnumerable<LanguageModelStreamPart> CreateEncryptedReasoningTransform(
        IAsyncEnumerable<LanguageModelStreamPart> stream,
        [EnumeratorCancellation] CancellationToken cancellationToken
    )
    {
        var held = new Dictionary<string, string>(StringComparer.Ordinal);
        await foreach (var part in stream.WithCancellation(cancellationToken).ConfigureAwait(false))
        {
            switch (part)
            {
                case ReasoningStartStreamPart start:
                    held[start.Id] = string.Empty;
                    yield return part;
                    break;
                case ReasoningDeltaStreamPart delta:
                {
                    if (!held.TryGetValue(delta.Id, out var current))
                    {
                        yield return part;
                        break;
                    }

                    var next = current + delta.Delta;
                    if (s_encryptedReasoningPrefix.IsMatch(next))
                    {
                        held[delta.Id] = next;
                        break;
                    }

                    held.Remove(delta.Id);
                    yield return new ReasoningDeltaStreamPart(
                        delta.Id,
                        next,
                        delta.ProviderMetadata
                    );
                    break;
                }

                case ReasoningEndStreamPart end:
                {
                    var found = held.TryGetValue(end.Id, out var text);
                    held.Remove(end.Id);
                    if (found && text != null && IsEncryptedReasoning(text))
                    {
                        yield return new ReasoningEndStreamPart(
                            end.Id,
                            WithEncryptedContent(end.ProviderMetadata, text)
                        );
                        break;
                    }

                    if (found && !string.IsNullOrEmpty(text))
                    {
                        yield return new ReasoningDeltaStreamPart(end.Id, text!);
                    }

                    yield return part;
                    break;
                }

                default:
                    yield return part;
                    break;
            }
        }
    }
}
