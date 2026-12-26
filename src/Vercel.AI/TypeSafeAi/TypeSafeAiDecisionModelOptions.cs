// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Provider;
using Vercel.AI.ProviderUtils;

namespace Vercel.AI.TypeSafeAi;

/// <summary>
/// Provider options of a TypeSafe decision model, sent under <c>providerOptions.typesafe</c>. Assign it to
/// <c>ProviderOptions</c> as it is. Maps to <c>TypeSafeAiDecisionModelOptions</c> of
/// <c>typesafe-ai-decision-model-options.ts</c>.
/// </summary>
public sealed class TypeSafeAiDecisionModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Enables TypeSafe's experimental long context mode, raising both the per-request and per-question context limits
    /// to 262k tokens. Long context is slower and less accurate than the default limits. Defaults to false.
    /// </summary>
    public bool? LongContext { get; set; }

    /// <summary>Returns the options under <c>typesafe</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (LongContext is { } longContext)
        {
            json["longContext"] = longContext;
        }

        return new Dictionary<string, JsonElement>
        {
            ["typesafe"] = JsonStrings.SerializeToElement(json),
        };
    }
}

/// <summary>
/// Provider options of a TypeSafe image file part, sent under <c>providerOptions.typesafe</c>. Assign it to the
/// <c>ProviderOptions</c> of the file part as it is. Maps to <c>TypeSafeAiFilePartProviderOptions</c> of
/// <c>typesafe-ai-file-part-options.ts</c>.
/// </summary>
public sealed class TypeSafeAiFilePartProviderOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>
    /// Asset reference for this image. Inserted into state at the file's position unless the state already contains it.
    /// Every occurrence in state, instructions, or criteria sends another copy of the image. Defaults to a generated
    /// ID. References must be nonempty and unique within the request, and should not occur accidentally in other
    /// request text.
    /// </summary>
    public string? Reference { get; set; }

    /// <summary>
    /// Whether to insert the reference into state at the file's position. Set to false to send the image only where you
    /// reference it in instructions or criteria. Set to true to insert it even when the state already contains it. False
    /// requires an explicit <see cref="Reference"/>. Defaults to inserting the reference unless the state already
    /// contains it.
    /// </summary>
    public bool? InsertReference { get; set; }

    /// <summary>Returns the options under <c>typesafe</c>. Options that are not set are omitted.</summary>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions()
    {
        var json = new JsonObject();
        if (Reference is not null)
        {
            json["reference"] = Reference;
        }

        if (InsertReference is { } insertReference)
        {
            json["insertReference"] = insertReference;
        }

        return new Dictionary<string, JsonElement>
        {
            ["typesafe"] = JsonStrings.SerializeToElement(json),
        };
    }
}
