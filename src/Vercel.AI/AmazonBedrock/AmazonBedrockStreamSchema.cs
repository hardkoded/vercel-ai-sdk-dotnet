// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;

namespace Vercel.AI.AmazonBedrock;

/// <summary>Status and retry metadata for ConverseStream error events. Maps to <c>getAmazonBedrockStreamErrorMetadata</c>.</summary>
internal static class AmazonBedrockStreamError
{
    public static (int? StatusCode, bool? IsRetryable) Metadata(string type)
    {
        switch (type)
        {
            case "internalServerException":
            case "InternalServerException":
                return (500, true);
            case "modelStreamErrorException":
            case "ModelStreamErrorException":
                return (424, true);
            case "serviceUnavailableException":
            case "ServiceUnavailableException":
                return (503, true);
            case "throttlingException":
            case "ThrottlingException":
                return (429, true);
            case "validationException":
            case "ValidationException":
                return (400, false);
            default:
                return (null, null);
        }
    }
}

/// <summary>
/// A limited check of a wrapped ConverseStream chunk, focused on what the stream mapping needs.
/// Maps to <c>AmazonBedrockStreamSchema</c>.
/// </summary>
internal static class AmazonBedrockStreamSchema
{
    private static readonly string[] ExceptionKeys =
    {
        "internalServerException",
        "modelStreamErrorException",
        "serviceUnavailableException",
        "throttlingException",
        "validationException",
    };

    /// <summary>Returns an error message when <paramref name="chunk"/> does not match the schema, or null.</summary>
    public static string? Validate(JsonElement chunk)
    {
        if (chunk.ValueKind != JsonValueKind.Object)
        {
            return "Type validation failed: expected an object.";
        }

        foreach (var key in ExceptionKeys)
        {
            if (Has(chunk, key) && chunk.GetProperty(key).ValueKind != JsonValueKind.Object)
            {
                return Invalid(key, "an object");
            }
        }

        if (Has(chunk, "contentBlockDelta"))
        {
            var delta = chunk.GetProperty("contentBlockDelta");
            if (!HasNumber(delta, "contentBlockIndex"))
            {
                return Invalid("contentBlockDelta.contentBlockIndex", "a number");
            }

            if (Has(delta, "delta") && !ValidDelta(delta.GetProperty("delta")))
            {
                return Invalid(
                    "contentBlockDelta.delta",
                    "a text, citation, toolUse, or reasoningContent delta"
                );
            }
        }

        if (Has(chunk, "contentBlockStart"))
        {
            var start = chunk.GetProperty("contentBlockStart");
            if (!HasNumber(start, "contentBlockIndex"))
            {
                return Invalid("contentBlockStart.contentBlockIndex", "a number");
            }

            if (Has(start, "start") && Has(start.GetProperty("start"), "toolUse"))
            {
                var toolUse = start.GetProperty("start").GetProperty("toolUse");
                if (!HasString(toolUse, "toolUseId") || !HasString(toolUse, "name"))
                {
                    return Invalid(
                        "contentBlockStart.start.toolUse",
                        "an object with toolUseId and name"
                    );
                }
            }
        }

        if (
            Has(chunk, "contentBlockStop")
            && !HasNumber(chunk.GetProperty("contentBlockStop"), "contentBlockIndex")
        )
        {
            return Invalid("contentBlockStop.contentBlockIndex", "a number");
        }

        if (Has(chunk, "messageStop") && !HasString(chunk.GetProperty("messageStop"), "stopReason"))
        {
            return Invalid("messageStop.stopReason", "a string");
        }

        if (Has(chunk, "metadata") && Has(chunk.GetProperty("metadata"), "usage"))
        {
            var usage = chunk.GetProperty("metadata").GetProperty("usage");
            if (!HasNumber(usage, "inputTokens") || !HasNumber(usage, "outputTokens"))
            {
                return Invalid("metadata.usage", "an object with inputTokens and outputTokens");
            }

            var field = AmazonBedrockUsage.Validate(usage, requireTotalTokens: false);
            if (field != null)
            {
                return "Type validation failed: \"" + field + "\" in metadata.usage is invalid.";
            }
        }

        return null;
    }

    private static bool ValidDelta(JsonElement delta)
    {
        if (delta.ValueKind != JsonValueKind.Object)
        {
            return false;
        }

        if (HasString(delta, "text"))
        {
            return true;
        }

        if (Has(delta, "citation"))
        {
            return delta.GetProperty("citation").ValueKind == JsonValueKind.Object;
        }

        if (Has(delta, "toolUse"))
        {
            return HasString(delta.GetProperty("toolUse"), "input");
        }

        if (Has(delta, "reasoningContent"))
        {
            var reasoning = delta.GetProperty("reasoningContent");
            return HasString(reasoning, "text")
                || HasString(reasoning, "signature")
                || HasString(reasoning, "data")
                || HasString(reasoning, "redactedContent");
        }

        return false;
    }

    private static string Invalid(string path, string expected)
    {
        return "Type validation failed: " + path + " must be " + expected + ".";
    }

    private static bool Has(JsonElement element, string name)
    {
        return element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null;
    }

    private static bool HasNumber(JsonElement element, string name)
    {
        return Has(element, name) && element.GetProperty(name).ValueKind == JsonValueKind.Number;
    }

    private static bool HasString(JsonElement element, string name)
    {
        return Has(element, name) && element.GetProperty(name).ValueKind == JsonValueKind.String;
    }
}

/// <summary>
/// A limited check of a Converse response, focused on what the implementation needs.
/// Maps to <c>AmazonBedrockResponseSchema</c>.
/// </summary>
internal static class AmazonBedrockResponseSchema
{
    /// <summary>Returns an error message when <paramref name="response"/> does not match the schema, or null.</summary>
    public static string? Validate(JsonElement response)
    {
        if (response.ValueKind != JsonValueKind.Object)
        {
            return "Type validation failed: expected an object.";
        }

        if (Has(response, "metrics") && !IsObject(response.GetProperty("metrics")))
        {
            return Invalid("metrics", "an object");
        }

        if (
            Has(response, "metrics")
            && !Number(response.GetProperty("metrics"), "latencyMs", required: true)
        )
        {
            return Invalid("metrics.latencyMs", "a number");
        }

        if (!Has(response, "output") || !IsObject(response.GetProperty("output")))
        {
            return Invalid("output", "an object");
        }

        var output = response.GetProperty("output");
        if (!Has(output, "message") || !IsObject(output.GetProperty("message")))
        {
            return Invalid("output.message", "an object");
        }

        var message = output.GetProperty("message");
        if (!String(message, "role", required: true))
        {
            return Invalid("output.message.role", "a string");
        }

        if (
            !Has(message, "content")
            || message.GetProperty("content").ValueKind != JsonValueKind.Array
        )
        {
            return Invalid("output.message.content", "an array");
        }

        var index = 0;
        foreach (var block in message.GetProperty("content").EnumerateArray())
        {
            var error = ValidateBlock(block, "output.message.content[" + index + "]");
            if (error != null)
            {
                return error;
            }

            index++;
        }

        if (
            !Has(response, "stopReason")
            || response.GetProperty("stopReason").ValueKind != JsonValueKind.String
        )
        {
            return Invalid("stopReason", "a string");
        }

        if (Has(response, "additionalModelResponseFields"))
        {
            var fields = response.GetProperty("additionalModelResponseFields");
            if (!IsObject(fields))
            {
                return Invalid("additionalModelResponseFields", "an object");
            }

            if (Has(fields, "delta"))
            {
                var delta = fields.GetProperty("delta");
                if (!IsObject(delta) || !String(delta, "stop_sequence", required: false))
                {
                    return Invalid(
                        "additionalModelResponseFields.delta",
                        "an object with an optional string stop_sequence"
                    );
                }
            }
        }

        if (
            Has(response, "performanceConfig")
            && !(
                IsObject(response.GetProperty("performanceConfig"))
                && String(response.GetProperty("performanceConfig"), "latency", required: true)
            )
        )
        {
            return Invalid("performanceConfig", "an object with a string latency");
        }

        if (
            Has(response, "serviceTier")
            && !(
                IsObject(response.GetProperty("serviceTier"))
                && String(response.GetProperty("serviceTier"), "type", required: true)
            )
        )
        {
            return Invalid("serviceTier", "an object with a string type");
        }

        if (!Has(response, "usage"))
        {
            return Invalid("usage", "an object");
        }

        var field = AmazonBedrockUsage.Validate(
            response.GetProperty("usage"),
            requireTotalTokens: true
        );
        return field == null
            ? null
            : "Type validation failed: \"" + field + "\" in usage is invalid.";
    }

    private static string? ValidateBlock(JsonElement block, string path)
    {
        if (!IsObject(block))
        {
            return Invalid(path, "an object");
        }

        if (!String(block, "text", required: false))
        {
            return Invalid(path + ".text", "a string");
        }

        if (Has(block, "citationsContent"))
        {
            var citations = block.GetProperty("citationsContent");
            if (!IsObject(citations))
            {
                return Invalid(path + ".citationsContent", "an object");
            }

            if (Has(citations, "content"))
            {
                var content = citations.GetProperty("content");
                if (content.ValueKind != JsonValueKind.Array)
                {
                    return Invalid(path + ".citationsContent.content", "an array");
                }

                foreach (var item in content.EnumerateArray())
                {
                    if (!IsObject(item) || !String(item, "text", required: false))
                    {
                        return Invalid(
                            path + ".citationsContent.content",
                            "an array of objects with an optional string text"
                        );
                    }
                }
            }
        }

        if (Has(block, "toolUse"))
        {
            var toolUse = block.GetProperty("toolUse");
            if (
                !IsObject(toolUse)
                || !String(toolUse, "toolUseId", true)
                || !String(toolUse, "name", true)
            )
            {
                return Invalid(path + ".toolUse", "an object with toolUseId and name");
            }
        }

        if (Has(block, "reasoningContent"))
        {
            var reasoning = block.GetProperty("reasoningContent");
            var valid =
                IsObject(reasoning)
                && (
                    (
                        Has(reasoning, "reasoningText")
                        && IsObject(reasoning.GetProperty("reasoningText"))
                        && String(reasoning.GetProperty("reasoningText"), "text", true)
                        && String(reasoning.GetProperty("reasoningText"), "signature", false)
                    )
                    || (
                        Has(reasoning, "redactedReasoning")
                        && IsObject(reasoning.GetProperty("redactedReasoning"))
                        && String(reasoning.GetProperty("redactedReasoning"), "data", true)
                    )
                    || String(reasoning, "redactedContent", true)
                );
            if (!valid)
            {
                return Invalid(
                    path + ".reasoningContent",
                    "a reasoningText, redactedReasoning, or redactedContent block"
                );
            }
        }

        return null;
    }

    private static string Invalid(string path, string expected)
    {
        return "Type validation failed: " + path + " must be " + expected + ".";
    }

    private static bool Has(JsonElement element, string name)
    {
        return element.ValueKind == JsonValueKind.Object
            && element.TryGetProperty(name, out var value)
            && value.ValueKind != JsonValueKind.Null;
    }

    private static bool IsObject(JsonElement element)
    {
        return element.ValueKind == JsonValueKind.Object;
    }

    private static bool String(JsonElement element, string name, bool required)
    {
        return Has(element, name)
            ? element.GetProperty(name).ValueKind == JsonValueKind.String
            : !required;
    }

    private static bool Number(JsonElement element, string name, bool required)
    {
        return Has(element, name)
            ? element.GetProperty(name).ValueKind == JsonValueKind.Number
            : !required;
    }
}
