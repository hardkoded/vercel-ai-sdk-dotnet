// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.GenerateText;

/// <summary>
/// A file in the content of a generation result or step. It keeps the provider metadata apart from the file, so <see cref="File"/>
/// has none. Maps to the <c>file</c> part of <c>ContentPart</c>. A model returns a <see cref="GeneratedFile"/> instead.
/// </summary>
public sealed class GeneratedFileContent : GeneratedContent
{
    /// <summary>Creates a file content part.</summary>
    public GeneratedFileContent(GeneratedFile file, JsonElement? providerMetadata = null)
        : base("file")
    {
        File = file ?? throw new ArgumentNullException(nameof(file));
        ProviderMetadata = providerMetadata;
    }

    /// <summary>The generated file.</summary>
    public GeneratedFile File { get; }

    /// <summary>Provider metadata for this part, keyed by provider name.</summary>
    public JsonElement? ProviderMetadata { get; }
}
