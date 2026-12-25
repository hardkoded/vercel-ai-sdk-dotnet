// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Ui;

/// <summary>
/// Validates the async tool fields of a <c>step-start</c> part and of a <c>finish-step</c> chunk. Maps to
/// <c>asyncToolStepFields</c> in <c>async-tool-step.ts</c>. Each array stops at its first invalid element. Only text
/// acknowledgements belong here: final outputs stay on the tool UI part.
/// </summary>
internal static class AsyncToolStepFields
{
    internal static void Validate(
        JsonElement part,
        List<object> path,
        List<UIMessagesSchemaIssue> issues
    )
    {
        ValidateArray(part, "runningToolResults", ValidateRunningResult, path, issues);
        ValidateArray(part, "lateToolCallIds", ValidateId, path, issues);
    }

    private static void ValidateArray(
        JsonElement part,
        string key,
        Action<JsonElement, List<object>, List<UIMessagesSchemaIssue>> validateElement,
        List<object> path,
        List<UIMessagesSchemaIssue> issues
    )
    {
        if (!part.TryGetProperty(key, out var array))
        {
            return;
        }

        path.Add(key);
        if (array.ValueKind != JsonValueKind.Array)
        {
            UIMessagesSchema.Invalid(issues, path, "array", array);
        }
        else
        {
            var index = 0;
            var count = issues.Count;
            foreach (var element in array.EnumerateArray())
            {
                path.Add(index++);
                validateElement(element, path, issues);
                path.RemoveAt(path.Count - 1);
                if (issues.Count > count)
                {
                    break;
                }
            }
        }

        path.RemoveAt(path.Count - 1);
    }

    private static void ValidateId(
        JsonElement id,
        List<object> path,
        List<UIMessagesSchemaIssue> issues
    )
    {
        if (id.ValueKind != JsonValueKind.String)
        {
            UIMessagesSchema.Invalid(issues, path, "string", id);
        }
    }

    private static void ValidateRunningResult(
        JsonElement result,
        List<object> path,
        List<UIMessagesSchemaIssue> issues
    )
    {
        if (result.ValueKind != JsonValueKind.Object)
        {
            UIMessagesSchema.Invalid(issues, path, "object", result);
            return;
        }

        RequireLiteral(result, "type", "tool-result", path, issues);
        UIMessagesSchema.RequireString(result, "toolCallId", path, issues);
        UIMessagesSchema.RequireString(result, "toolName", path, issues);
        if (
            !result.TryGetProperty("output", out var output)
            || output.ValueKind != JsonValueKind.Object
        )
        {
            UIMessagesSchema.Add(
                issues,
                path,
                "output",
                "invalid_type",
                "Invalid input: expected object"
            );
        }
        else
        {
            path.Add("output");
            RequireLiteral(output, "type", "text", path, issues);
            UIMessagesSchema.RequireString(output, "value", path, issues);
            path.RemoveAt(path.Count - 1);
        }

        UIMessagesSchema.OptionalProviderMetadata(result, "providerOptions", path, issues);
    }

    private static void RequireLiteral(
        JsonElement obj,
        string key,
        string expected,
        List<object> path,
        List<UIMessagesSchemaIssue> issues
    )
    {
        if (
            !obj.TryGetProperty(key, out var value)
            || value.ValueKind != JsonValueKind.String
            || value.GetStringValue() != expected
        )
        {
            UIMessagesSchema.Add(
                issues,
                path,
                key,
                "invalid_value",
                "Invalid input: expected \"" + expected + "\""
            );
        }
    }
}
