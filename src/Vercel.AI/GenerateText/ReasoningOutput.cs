// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using Vercel.AI.Operations;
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

    // Maps to `convertToReasoningOutputs`.
    public static IReadOnlyList<GeneratedContent> ConvertToReasoningOutputs(
        IReadOnlyList<AssistantContentPart> parts
    )
    {
        var converted = new List<GeneratedContent>();
        foreach (var part in parts)
        {
            var metadata = OperationJson.ToElement(part.ProviderOptions);
            switch (part)
            {
                case AssistantReasoningPart reasoning:
                    converted.Add(new GeneratedReasoning(reasoning.Text, metadata));
                    break;
                case AssistantReasoningFilePart file:
                    converted.Add(
                        new ReasoningFileOutput(
                            file.Data is { } data
                                ? new GeneratedFile(data, file.MediaType)
                                // Upstream passes a URL on as the data string.
                                : new GeneratedFile(file.Base64 ?? file.Url!, file.MediaType),
                            metadata
                        )
                    );
                    break;
            }
        }

        return converted;
    }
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
