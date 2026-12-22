// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;

namespace Vercel.AI.Xai;

/// <summary>Resolution at which the model processes an image.</summary>
public enum XaiImageDetail
{
    /// <summary><c>low</c>.</summary>
    Low,

    /// <summary><c>high</c>.</summary>
    High,

    /// <summary><c>auto</c>.</summary>
    Auto,
}

/// <summary>
/// xAI options of an image file part. Assign it to <c>ProviderOptions</c> as it is. Maps to <c>XaiFilePartProviderOptions</c>
/// of <c>xai-file-part-options.ts</c>.
/// </summary>
public sealed class XaiFilePartProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries =>
        ProviderOptionsJson.Wrap(XaiProvider.ProviderId, ToJson());

    /// <summary>Resolution of the image.</summary>
    public XaiImageDetail? ImageDetail { get; set; }

    private JsonObject ToJson()
    {
        var json = new JsonObject();
        if (ImageDetail is { } imageDetailValue)
        {
            json["imageDetail"] = ProviderOptionsJson.Lower(imageDetailValue);
        }

        return json;
    }
}
