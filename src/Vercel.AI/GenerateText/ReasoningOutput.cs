// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Provider;

namespace Vercel.AI.GenerateText;

// Maps to the functions of `generate-text/reasoning-output.ts`.
internal static class ReasoningOutputs
{
    // Maps to `convertFromReasoningOutputs`. It skips the content that is not reasoning, as the filter of `StepResult.reasoning` does.
    public static IReadOnlyList<AssistantContentPart> ConvertFromReasoningOutputs(
        IReadOnlyList<GeneratedContent> parts
    )
    {
        var converted = new List<AssistantContentPart>();
        foreach (var part in parts)
        {
            switch (part)
            {
                case GeneratedReasoning reasoning:
                    converted.Add(
                        new AssistantReasoningPart(
                            reasoning.Text,
                            Generation.ToProviderOptions(reasoning.ProviderMetadata)
                        )
                    );
                    break;
                case ReasoningFileOutput file:
                    converted.Add(
                        AssistantReasoningFilePart.FromBase64(
                            file.File.MediaType,
                            file.File.Base64,
                            Generation.ToProviderOptions(file.ProviderMetadata)
                        )
                    );
                    break;
            }
        }

        return converted;
    }

    // The result-level `reasoning`. Upstream rebuilds it with `convertToReasoningOutputs`. The port reads the content parts themselves,
    // which keeps provider types such as `XaiReasoning`.
    public static IReadOnlyList<GeneratedContent> FromContent(
        IReadOnlyList<GeneratedContent> content
    ) => content.Where(part => part is GeneratedReasoning or ReasoningFileOutput).ToArray();
}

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
