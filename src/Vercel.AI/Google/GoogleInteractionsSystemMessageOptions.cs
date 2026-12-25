// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.Google;

/// <summary>
/// The <c>google</c> options of a system message sent to the Gemini Interactions API. Maps to
/// <c>GoogleInteractionsSystemMessageOptions</c> in <c>google-interactions-system-message-options.ts</c>.
/// </summary>
public sealed class GoogleInteractionsSystemMessageOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>Sends this message as a <c>system_input</c>, even before the first local user turn.</summary>
    public bool? SystemInput { get; set; }

    /// <summary>Names of registered function tools to add at this point in the conversation.</summary>
    public IReadOnlyList<string>? AddedTools { get; set; }

    /// <summary>Names of registered function tools to remove at this point in the conversation.</summary>
    public IReadOnlyList<string>? RemovedTools { get; set; }

    /// <summary>
    /// Returns the options as provider options under <paramref name="providerOptionsName"/> (<c>google</c> by
    /// default), ready for <c>SystemModelMessage.ProviderOptions</c>.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "google"
    )
    {
        var json = new JsonObject();
        if (SystemInput != null)
        {
            json["systemInput"] = SystemInput;
        }

        if (AddedTools != null)
        {
            json["addedTools"] = new JsonArray(
                AddedTools.Select(name => (JsonNode?)JsonValue.Create(name)).ToArray()
            );
        }

        if (RemovedTools != null)
        {
            json["removedTools"] = new JsonArray(
                RemovedTools.Select(name => (JsonNode?)JsonValue.Create(name)).ToArray()
            );
        }

        return new Dictionary<string, JsonElement>
        {
            [providerOptionsName] = JsonSerializer.SerializeToElement(json),
        };
    }

    // Maps to googleInteractionsSystemMessageOptionsSchema.parse: systemInput is the literal true, and the tool names are non-empty strings.
    internal static GoogleInteractionsSystemMessageOptions Parse(
        IReadOnlyDictionary<string, JsonElement>? providerOptions
    )
    {
        var result = new GoogleInteractionsSystemMessageOptions();
        if (
            providerOptions == null
            || !providerOptions.TryGetValue("google", out var google)
            || google.ValueKind != JsonValueKind.Object
        )
        {
            return result;
        }

        if (google.TryGetProperty("systemInput", out var systemInput))
        {
            if (systemInput.ValueKind == JsonValueKind.True)
            {
                result.SystemInput = true;
            }
            else if (systemInput.ValueKind != JsonValueKind.Null)
            {
                throw Invalid("systemInput must be true", systemInput);
            }
        }

        result.AddedTools = ToolNames(google, "addedTools");
        result.RemovedTools = ToolNames(google, "removedTools");
        return result;
    }

    private static List<string>? ToolNames(JsonElement google, string name)
    {
        if (
            !google.TryGetProperty(name, out var value)
            || value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        )
        {
            return null;
        }

        if (value.ValueKind != JsonValueKind.Array)
        {
            throw Invalid(name + " must be an array of tool names", value);
        }

        var names = new List<string>();
        foreach (var item in value.EnumerateArray())
        {
            if (item.ValueKind != JsonValueKind.String || item.GetStringValue()!.Length == 0)
            {
                throw Invalid(name + " must contain non-empty strings", value);
            }

            names.Add(item.GetStringValue()!);
        }

        return names;
    }

    private static ProviderUtils.TypeValidationException Invalid(string message, JsonElement value)
    {
        return new ProviderUtils.TypeValidationException(
            "Invalid google system message options: " + message + ".",
            value
        );
    }
}

/// <summary>
/// The <c>google</c> options of a function tool for the Gemini Interactions API. Maps to
/// <c>GoogleInteractionsToolOptions</c> in <c>google-interactions-system-message-options.ts</c>.
/// </summary>
public sealed class GoogleInteractionsToolOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Omits this function from the top-level tools list. Keep it registered in the SDK to validate and execute
    /// calls after adding it through <see cref="GoogleInteractionsSystemMessageOptions.AddedTools"/>.
    /// </summary>
    public bool? OmitFromRequestTools { get; set; }

    /// <summary>
    /// Returns the options as tool provider options under <paramref name="providerOptionsName"/> (<c>google</c> by
    /// default), ready for <c>Tool.ProviderOptions</c>.
    /// </summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions(
        string providerOptionsName = "google"
    )
    {
        var json = new JsonObject();
        if (OmitFromRequestTools != null)
        {
            json["omitFromRequestTools"] = OmitFromRequestTools;
        }

        return ProviderOptionsJson.Wrap(providerOptionsName, json);
    }
}
