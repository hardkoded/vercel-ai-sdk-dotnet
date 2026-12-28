// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Prompt;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.OpenTelemetry;

/// <summary>
/// Maps to <c>stringify-for-telemetry.ts</c>. It also holds the <c>JSON.stringify</c> equivalents the port needs for decision and
/// extraction values, which are plain objects upstream.
/// </summary>
internal static class StringifyForTelemetry
{
    /// <summary>
    /// Serializes prompt content for OpenTelemetry tracing, with file data as base64 strings or URLs. Maps to <c>stringifyForTelemetry</c>.
    /// </summary>
    public static string StringifyForTelemetryPrompt(IReadOnlyList<ModelMessage> prompt)
    {
        var array = new JsonArray();
        foreach (var message in ToolModelMessage.Flatten(prompt))
        {
            array.Add(PromptMessageNode(message));
        }

        return array.StringifyJson();
    }

    private static JsonObject PromptMessageNode(ModelMessage message)
    {
        var node = new JsonObject { ["role"] = message.Role };
        switch (message)
        {
            case SystemModelMessage system:
                node["content"] = system.Content;
                SetProviderOptions(node, system.ProviderOptions);
                break;
            case UserModelMessage user:
                var userParts = new JsonArray();
                foreach (var part in user.Content)
                {
                    userParts.Add(UserPartNode(part));
                }

                node["content"] = userParts;
                SetProviderOptions(node, user.ProviderOptions);
                break;
            case AssistantModelMessage assistant:
                var assistantParts = new JsonArray();
                foreach (var part in assistant.Parts)
                {
                    assistantParts.Add(AssistantPartNode(part));
                }

                node["content"] = assistantParts;
                SetProviderOptions(node, assistant.ProviderOptions);
                break;
            case ToolModelMessage tool:
                node["content"] = new JsonArray
                {
                    new JsonObject
                    {
                        ["type"] = "tool-result",
                        ["toolCallId"] = tool.ToolCallId,
                        ["toolName"] = tool.ToolName,
                        ["output"] = Gateway.V4Json.ToolMessageOutput(tool),
                    },
                };
                break;
            case ToolApprovalResponseModelMessage approval:
                node["content"] = new JsonArray { Gateway.V4Json.ApprovalResponsePart(approval) };
                break;
        }

        return node;
    }

    private static JsonObject UserPartNode(UserContentPart part)
    {
        switch (part)
        {
            case TextContentPart text:
                var textNode = new JsonObject { ["type"] = "text", ["text"] = text.Text };
                SetProviderOptions(textNode, text.ProviderOptions);
                return textNode;
            case FileContentPart file:
                var fileNode = new JsonObject { ["type"] = "file" };
                if (file.FileName is not null)
                {
                    fileNode["filename"] = file.FileName;
                }

                fileNode["data"] =
                    file.Url is not null ? file.Url
                    : file.Data is not null ? Convert.ToBase64String(file.Data)
                    : file.Base64 is not null ? file.Base64
                    : file.ProviderReference is not null ? StringMap(file.ProviderReference)
                    : file.Text;
                fileNode["mediaType"] = file.MediaType;
                SetProviderOptions(fileNode, file.ProviderOptions);
                return fileNode;
            default:
                return new JsonObject { ["type"] = part.Type };
        }
    }

    private static JsonObject AssistantPartNode(AssistantContentPart part)
    {
        var node = new JsonObject { ["type"] = part.Type };
        switch (part)
        {
            case AssistantTextPart text:
                node["text"] = text.Text;
                break;
            case AssistantReasoningPart reasoning:
                node["text"] = reasoning.Text;
                break;
            case AssistantToolCallPart { ToolCall: var call }:
                node["toolCallId"] = call.ToolCallId;
                node["toolName"] = call.ToolName;
                node["input"] = call.ArgumentsJson is null
                    ? null
#pragma warning disable RS0030 // Tool JSON held as a string. Upstream passes it as a value.
                    : JsonStrings.ParseNode(call.ArgumentsJson);
#pragma warning restore RS0030
                break;
            case AssistantFilePart file:
                if (file.FileName is not null)
                {
                    node["filename"] = file.FileName;
                }

                node["data"] = file.Url
                    ?? file.Base64
                    ?? (file.Data is null ? null : Convert.ToBase64String(file.Data));
                node["mediaType"] = file.MediaType;
                break;
        }

        SetProviderOptions(node, part.ProviderOptions);
        return node;
    }

    private static JsonObject StringMap(IReadOnlyDictionary<string, string> map)
    {
        var node = new JsonObject();
        foreach (var pair in map)
        {
            node[pair.Key] = pair.Value;
        }

        return node;
    }

    private static void SetProviderOptions(
        JsonObject node,
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        if (providerOptions is null)
        {
            return;
        }

        var options = new JsonObject();
        foreach (var pair in providerOptions)
        {
            options[pair.Key] = pair.Value.ToNode();
        }

        node["providerOptions"] = options;
    }

    /// <summary>Serializes decision files like prompt files. Maps to <c>stringifyDecisionStateForTelemetry</c>.</summary>
    public static string StringifyDecisionStateForTelemetry(DecisionState state)
    {
        if (state.Parts is { } parts)
        {
            var array = new JsonArray();
            foreach (var part in parts)
            {
                array.Add(
                    part switch
                    {
                        DecisionTextPart text => new JsonObject
                        {
                            ["type"] = "text",
                            ["text"] = text.Text,
                        },
                        DecisionFilePart file => FileNode(
                            file.MediaType,
                            file.FileName,
                            SerializeFileData(file.Data)
                        ),
                        DecisionJsonPart json => new JsonObject
                        {
                            ["type"] = "json",
                            ["value"] = json.Value.ToNode(),
                        },
                        _ => new JsonObject { ["type"] = part.Type },
                    }
                );
            }

            return array.StringifyJson();
        }

        if (state.Json is { } json2)
        {
            return json2.StringifyJson();
        }

        return JsonStrings.Serialize(state.Text);
    }

    /// <summary>Serializes the state a model call receives. Maps to <c>stringifyDecisionStateForTelemetry</c> on model parts.</summary>
    public static string StringifyDecisionModelState(IReadOnlyList<DecisionModelStatePart> parts)
    {
        var array = new JsonArray();
        foreach (var part in parts)
        {
            array.Add(
                part switch
                {
                    DecisionModelTextPart text => new JsonObject
                    {
                        ["type"] = "text",
                        ["text"] = text.Text,
                    },
                    DecisionModelFilePart file => FileNode(
                        file.MediaType,
                        file.FileName,
                        SerializeFileData(file.Data)
                    ),
                    DecisionModelJsonPart json => new JsonObject
                    {
                        ["type"] = "json",
                        ["value"] = json.Value.ToNode(),
                    },
                    _ => new JsonObject { ["type"] = part.Type },
                }
            );
        }

        return array.StringifyJson();
    }

    /// <summary>Serializes decision questions, the equivalent of <c>JSON.stringify(event.questions)</c>.</summary>
    public static string StringifyQuestions(IReadOnlyDictionary<string, DecisionQuestion> questions)
    {
        var result = new JsonObject();
        foreach (var pair in questions)
        {
            var question = pair.Value;
            var node = new JsonObject { ["type"] = question.Type };
            if (question.HasInstructions)
            {
                node["instructions"] = question.Instructions is null
                    ? null
                    : question.Instructions.Value.ToNode();
            }

            if (question.HasCriteria)
            {
                node["criteria"] = question.Criteria?.ToNode();
            }

            result[pair.Key] = node;
        }

        return result.StringifyJson();
    }

    /// <summary>Serializes decision answers, the equivalent of <c>JSON.stringify(event.answers)</c>.</summary>
    public static string StringifyDecisionAnswers(
        IReadOnlyDictionary<string, DecisionAnswer> answers
    )
    {
        var result = new JsonObject();
        foreach (var pair in answers)
        {
            var answer = pair.Value;
            var node = new JsonObject { ["type"] = answer.Type };
            if (answer.Choice is not null)
            {
                node["choice"] = answer.Choice;
            }

            if (answer.Score is not null)
            {
                node["score"] = answer.Score;
            }

            if (answer.Probability is not null)
            {
                node["probability"] = answer.Probability;
            }

            if (answer.Probabilities is not null)
            {
                var probabilities = new JsonObject();
                foreach (var entry in answer.Probabilities)
                {
                    probabilities[entry.Key] = entry.Value;
                }

                node["probabilities"] = probabilities;
            }

            if (answer.Box is { } box)
            {
                node["box"] = new JsonObject
                {
                    ["top"] = box.Top,
                    ["bottom"] = box.Bottom,
                    ["left"] = box.Left,
                    ["right"] = box.Right,
                };
            }

            result[pair.Key] = node;
        }

        return result.StringifyJson();
    }

    /// <summary>Serializes extraction fields, the equivalent of <c>JSON.stringify(event.fields)</c>.</summary>
    public static string StringifyFields(IReadOnlyDictionary<string, ExtractionField> fields)
    {
        var result = new JsonObject();
        foreach (var pair in fields)
        {
            var field = pair.Value;
            var node = new JsonObject { ["type"] = field.Type };
            if (field.Instructions is not null)
            {
                node["instructions"] = field.Instructions.Value.ToNode();
            }

            if (field.Unit is not null)
            {
                node["unit"] = field.Unit;
            }

            if (field.Items is not null)
            {
                node["items"] = field.Items;
            }

            if (field.Integer is not null)
            {
                node["integer"] = field.Integer;
            }

            if (field.Decimals is not null)
            {
                node["decimals"] = field.Decimals;
            }

            result[pair.Key] = node;
        }

        return result.StringifyJson();
    }

    /// <summary>Serializes extraction answers, the equivalent of <c>JSON.stringify(event.answers)</c>.</summary>
    public static string StringifyExtractionAnswers(
        IReadOnlyDictionary<string, ExtractionAnswer> answers
    )
    {
        var result = new JsonObject();
        foreach (var pair in answers)
        {
            var answer = pair.Value;
            var node = new JsonObject { ["type"] = answer.Type };
            if (answer.Type != "refusal")
            {
                node["value"] =
                    answer.TextItems is not null
                        ? new JsonArray([.. answer.TextItems.Select(item => (JsonNode?)item)])
                    : answer.NumberItems is not null
                        ? new JsonArray([.. answer.NumberItems.Select(item => (JsonNode?)item)])
                    : answer.Text is not null ? answer.Text
                    : answer.Number is not null ? answer.Number
                    : null;
                if (answer.GuessText is not null)
                {
                    node["guess"] = answer.GuessText;
                }
                else if (answer.GuessNumber is not null)
                {
                    node["guess"] = answer.GuessNumber;
                }

                if (answer.PNull is not null)
                {
                    node["pNull"] = answer.PNull;
                }

                if (answer.Confidence is not null)
                {
                    node["confidence"] = answer.Confidence;
                }

                if (answer.Source is { } source)
                {
                    node["source"] = SourceNode(source);
                }

                if (answer.Items is { } items)
                {
                    var array = new JsonArray();
                    foreach (var item in items)
                    {
                        var itemNode = new JsonObject();
                        if (item.Confidence is not null)
                        {
                            itemNode["confidence"] = item.Confidence;
                        }

                        if (item.Source is { } itemSource)
                        {
                            itemNode["source"] = SourceNode(itemSource);
                        }

                        array.Add(itemNode);
                    }

                    node["items"] = array;
                }
            }

            result[pair.Key] = node;
        }

        return result.StringifyJson();
    }

    private static JsonObject SourceNode(ExtractionSource source)
    {
        var node = new JsonObject { ["type"] = source.Type, ["part"] = source.Part };
        if (source.Start is not null)
        {
            node["start"] = source.Start;
        }

        if (source.End is not null)
        {
            node["end"] = source.End;
        }

        return node;
    }

    private static JsonObject FileNode(string mediaType, string? fileName, JsonNode? data)
    {
        var node = new JsonObject { ["type"] = "file", ["mediaType"] = mediaType };
        if (fileName is not null)
        {
            node["filename"] = fileName;
        }

        node["data"] = data;
        return node;
    }

    /// <summary>Maps to <c>serializeFileData</c>.</summary>
    private static JsonNode? SerializeFileData(FilePartInput data)
    {
        if (data.Bytes is { } bytes)
        {
            return Convert.ToBase64String(bytes);
        }

        if (data.Url is { } url)
        {
            return data.UrlText ?? url.ToString();
        }

        if (data.Reference is { } reference)
        {
            var node = new JsonObject();
            foreach (var pair in reference)
            {
                node[pair.Key] = pair.Value;
            }

            return node;
        }

        return data.Text ?? data.TextData;
    }

    private static JsonNode? SerializeFileData(LanguageModelFilePart data)
    {
        if (data.Bytes is { } bytes)
        {
            return Convert.ToBase64String(bytes);
        }

        if (data.Base64 is { } base64)
        {
            return base64;
        }

        if (data.Url is { } url)
        {
            return data.OriginalUrl ?? url.ToString();
        }

        if (data.Reference is { } reference)
        {
            var node = new JsonObject();
            foreach (var pair in reference)
            {
                node[pair.Key] = pair.Value;
            }

            return node;
        }

        return data.Text;
    }
}
