// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.GenerateText;

/// <summary>
/// A reasoning file in the content of a generation result or step: a file generated as part of reasoning. It keeps the provider
/// metadata apart from the file, so <see cref="File"/> has none. Maps to <c>ReasoningFileOutput</c>. A model returns a
/// <see cref="GeneratedReasoningFile"/> instead.
/// </summary>
public sealed class ReasoningFileOutput : GeneratedContent
{
    /// <summary>Creates a reasoning-file content part.</summary>
    public ReasoningFileOutput(GeneratedFile file, JsonElement? providerMetadata = null)
        : base("reasoning-file")
    {
        File = file ?? throw new ArgumentNullException(nameof(file));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>The generated file.</summary>
    public GeneratedFile File { get; }

    /// <summary>Provider metadata for this part, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; }
}
