// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.AmazonBedrock;

/// <summary>Citation settings of a document. Maps to <c>citations</c>.</summary>
public sealed class AmazonBedrockCitationsOptions
{
    /// <summary>Whether the document generates citations.</summary>
    public bool Enabled { get; set; }
}

/// <summary>
/// Options of a file part. Assign it to <c>ProviderOptions</c> of a file part as it is. Maps to
/// <c>AmazonBedrockFilePartProviderOptions</c>.
/// </summary>
public sealed class AmazonBedrockFilePartProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (Citations is { } citations)
            {
                json["citations"] = new JsonObject { ["enabled"] = citations.Enabled };
            }

            return ProviderOptionsJson.Wrap("amazonBedrock", json);
        }
    }

    /// <summary>Citation configuration of the document.</summary>
    public AmazonBedrockCitationsOptions? Citations { get; set; }
}

/// <summary>How guardrails treat a text. Maps to the <c>guardContentQualifiers</c> enum.</summary>
public enum AmazonBedrockGuardContentQualifier
{
    /// <summary><c>grounding_source</c>.</summary>
    GroundingSource,

    /// <summary><c>query</c>.</summary>
    Query,

    /// <summary><c>guard_content</c>.</summary>
    GuardContent,
}

/// <summary>
/// Options of a text part. Assign it to <c>ProviderOptions</c> of a text part as it is. Maps to
/// <c>AmazonBedrockTextPartProviderOptions</c>.
/// </summary>
public sealed class AmazonBedrockTextPartProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (GuardContent is { } guardContent)
            {
                json["guardContent"] = guardContent;
            }

            if (GuardContentQualifiers is { } qualifiers)
            {
                json["guardContentQualifiers"] = ProviderOptionsJson.Array(qualifiers, qualifier =>
                    JsonValue.Create(ProviderOptionsJson.Lower(qualifier))
                );
            }

            return ProviderOptionsJson.Wrap("amazonBedrock", json);
        }
    }

    /// <summary>Marks the text for the guardrail to check.</summary>
    public bool? GuardContent { get; set; }

    /// <summary>How the guardrail treats the text.</summary>
    public IReadOnlyList<AmazonBedrockGuardContentQualifier>? GuardContentQualifiers { get; set; }
}

/// <summary>
/// Options of an image part. Assign it to <c>ProviderOptions</c> of an image file part as it is. Maps to
/// <c>AmazonBedrockImagePartProviderOptions</c>.
/// </summary>
public sealed class AmazonBedrockImagePartProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries
    {
        get
        {
            var json = new JsonObject();
            if (GuardContent is { } guardContent)
            {
                json["guardContent"] = guardContent;
            }

            return ProviderOptionsJson.Wrap("amazonBedrock", json);
        }
    }

    /// <summary>Marks the image for the guardrail to check.</summary>
    public bool? GuardContent { get; set; }
}
