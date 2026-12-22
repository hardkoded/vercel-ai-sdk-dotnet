// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Luma;

/// <summary>How input images are used.</summary>
public enum LumaReferenceType
{
    /// <summary><c>image</c>.</summary>
    Image,

    /// <summary><c>style</c>.</summary>
    Style,

    /// <summary><c>character</c>.</summary>
    Character,

    /// <summary><c>modify_image</c>.</summary>
    ModifyImage,
}

/// <summary>Settings of one input image of a Luma request.</summary>
public sealed class LumaImageConfig
{
    /// <summary>Weight of the image, 0 to 1.</summary>
    public double? Weight { get; set; }

    /// <summary>Identity name of a character reference. Defaults to <c>identity0</c>.</summary>
    public string? Id { get; set; }
}

/// <summary>
/// Luma image options. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>LumaImageModelOptions</c>.
/// </summary>
public sealed class LumaImageModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>How input images are used.</summary>
    public LumaReferenceType? ReferenceType { get; set; }

    /// <summary>Settings per input image, in order.</summary>
    public IReadOnlyList<LumaImageConfig>? Images { get; set; }

    /// <summary>Polling interval in milliseconds. Defaults to 500.</summary>
    public int? PollIntervalMillis { get; set; }

    /// <summary>Maximum number of polling attempts. Defaults to 120.</summary>
    public int? MaxPollAttempts { get; set; }

    /// <summary>Options this class does not model, sent as they are. A typed property wins over the same key.</summary>
    public IReadOnlyDictionary<string, JsonElement>? AdditionalProperties { get; set; }

    /// <summary>Returns the options under <c>luma</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = PassthroughProviderOptionsJson.Start(AdditionalProperties);
        if (ReferenceType is { } referenceTypeValue)
        {
            json["referenceType"] = ProviderOptionsJson.Lower(referenceTypeValue);
        }

        if (Images is { } imagesValue)
        {
            json["images"] = ProviderOptionsJson.Array(imagesValue, ImageJson);
        }

        if (PollIntervalMillis is { } pollIntervalMillisValue)
        {
            json["pollIntervalMillis"] = pollIntervalMillisValue;
        }

        if (MaxPollAttempts is { } maxPollAttemptsValue)
        {
            json["maxPollAttempts"] = maxPollAttemptsValue;
        }

        return ProviderOptionsJson.Wrap(LumaProvider.ProviderId, json);
    }

    private static JsonNode? ImageJson(LumaImageConfig image)
    {
        var json = new JsonObject();
        if (image.Weight is { } weight)
        {
            json["weight"] = weight;
        }

        if (image.Id is { } id)
        {
            json["id"] = id;
        }

        return json;
    }
}
