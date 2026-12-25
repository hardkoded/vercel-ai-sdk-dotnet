// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Mcp;

/// <summary>The elicitation capability a client advertises. Maps to <c>ElicitationCapability</c>.</summary>
public sealed class McpElicitationCapability
{
    /// <summary>Whether the client applies the schema defaults to the form. Maps to <c>applyDefaults</c>.</summary>
    public bool? ApplyDefaults { get; set; }
}

/// <summary>An <c>elicitation/create</c> request from the server. Maps to <c>ElicitationRequest</c>.</summary>
public sealed class McpElicitationRequest
{
    /// <summary>The method, always <c>elicitation/create</c>.</summary>
    public string Method => "elicitation/create";

    /// <summary>The message shown to the user. Maps to <c>params.message</c>.</summary>
    public string Message { get; init; } = string.Empty;

    /// <summary>The JSON schema of the form to fill. Maps to <c>params.requestedSchema</c>.</summary>
    public JsonElement RequestedSchema { get; init; }

    internal static bool TryParse(
        JsonElement parameters,
        out McpElicitationRequest? request,
        out string problem
    )
    {
        request = null;
        if (
            parameters.ValueKind != JsonValueKind.Object
            || !parameters.TryGetProperty("message", out var message)
            || message.ValueKind != JsonValueKind.String
        )
        {
            problem = "params.message must be a string";
            return false;
        }

        if (!parameters.TryGetProperty("requestedSchema", out var schema))
        {
            problem = "params.requestedSchema is required";
            return false;
        }

        request = new McpElicitationRequest
        {
            Message = message.GetStringValue()!,
            RequestedSchema = schema.Clone(),
        };
        problem = string.Empty;
        return true;
    }
}

/// <summary>The answer to an <c>elicitation/create</c> request. Maps to <c>ElicitResult</c>.</summary>
public sealed class McpElicitResult
{
    /// <summary>Creates a result. <paramref name="action"/> is <c>accept</c>, <c>decline</c> or <c>cancel</c>.</summary>
    public McpElicitResult(string action)
    {
        if (action is not ("accept" or "decline" or "cancel"))
        {
            throw new ArgumentException(
                "Action must be accept, decline or cancel.",
                nameof(action)
            );
        }

        Action = action;
    }

    /// <summary>What the user did: <c>accept</c>, <c>decline</c> or <c>cancel</c>.</summary>
    public string Action { get; }

    /// <summary>The submitted form values, when the action is <c>accept</c>.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Content { get; init; }

    internal JsonObject ToJson()
    {
        var result = new JsonObject { ["action"] = Action };
        if (Content is not null)
        {
            var content = new JsonObject();
            foreach (var pair in Content)
            {
                content[pair.Key] = pair.Value.ToNode();
            }

            result["content"] = content;
        }

        return result;
    }
}
