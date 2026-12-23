// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text;
using Vercel.AI.Google;

namespace Vercel.AI.ModelCapabilitiesDocs.Scripts;

/// <summary>
/// Writes the <c>GoogleVertex*ModelId</c> const classes from the model matrix. .NET-only stand-in for upstream's
/// <c>GoogleVertexModelIds</c> type, which TypeScript derives from the matrix.
/// </summary>
internal static class GenerateGoogleVertexModelIds
{
    private const string OutputPath = "src/Vercel.AI/Google/GoogleVertexModelIds.cs";

    // The line width CSharpier wraps at.
    private const int LineWidth = 100;

    /// <summary>The file as checked in and as the matrix gives it.</summary>
    public static async Task<GeneratedDocument> GenerateAsync(string repoRoot)
    {
        var path = Path.Combine(repoRoot, OutputPath);
        var source = File.Exists(path)
            ? await File.ReadAllTextAsync(path).ConfigureAwait(false)
            : string.Empty;
        return new(OutputPath, source, Render());
    }

    private static string Render()
    {
        var file = new StringBuilder()
            .Append("// Copyright 2023 Vercel, Inc.\n")
            .Append("// Copyright 2026 Darío Kondratiuk\n")
            .Append("// SPDX-License-Identifier: Apache-2.0\n\n")
            .Append(
                "// Generated from GoogleVertexModelMatrix. Do not edit. Run from the repo root:\n"
            )
            .Append("// dotnet run --project scripts/Vercel.AI.ModelCapabilitiesDocs.Scripts\n\n")
            .Append("namespace Vercel.AI.Google;\n");

        var transcription = GoogleVertexModelMatrix.TranscriptionModelDefinitions;
        Append(
            file,
            "GoogleVertexModelId",
            "Gemini language",
            "language",
            GoogleVertexModelMatrix.LanguageModelDefinitions.Keys
        );
        Append(
            file,
            "GoogleVertexImageModelId",
            "image",
            "image",
            GoogleVertexModelMatrix.ImageModelDefinitions.Keys
        );
        Append(
            file,
            "GoogleVertexEmbeddingModelId",
            "embedding",
            "embedding",
            GoogleVertexModelMatrix.EmbeddingModelDefinitions.Keys
        );
        Append(
            file,
            "GoogleVertexVideoModelId",
            "video",
            "video",
            GoogleVertexModelMatrix.VideoModelDefinitions.Keys
        );
        Append(
            file,
            "GoogleVertexSpeechModelId",
            "speech",
            "speech",
            GoogleVertexModelMatrix.SpeechModelDefinitions.Keys
        );
        Append(
            file,
            "GoogleVertexTranscriptionModelId",
            "Cloud Speech-to-Text transcription",
            "transcription",
            transcription
                .Where(pair => pair.Value.Api == GoogleVertexModelApi.CloudSpeech)
                .Select(pair => pair.Key)
        );
        Append(
            file,
            "GoogleVertexGeminiTranscriptionModelId",
            "Gemini transcription",
            "geminiTranscription",
            transcription
                .Where(pair => pair.Value.Api == GoogleVertexModelApi.Gemini)
                .Select(pair => pair.Key)
        );
        Append(
            file,
            "GoogleVertexAnthropicModelId",
            "Claude",
            "anthropic",
            GoogleVertexModelMatrix.AnthropicModelDefinitions.Keys
        );
        Append(
            file,
            "GoogleVertexXaiModelId",
            "xAI",
            "xai",
            GoogleVertexModelMatrix.XaiModelDefinitions.Keys
        );
        Append(
            file,
            "GoogleVertexMaasModelId",
            "Model as a Service (MaaS)",
            "maas",
            GoogleVertexModelMatrix.MaasModelDefinitions.Keys
        );
        return file.ToString();
    }

    private static void Append(
        StringBuilder file,
        string className,
        string kind,
        string upstreamKey,
        IEnumerable<string> ids
    )
    {
        file.Append("\n/// <summary>\n")
            .Append("/// Known ")
            .Append(kind)
            .Append(" model ids on Vertex AI. Any other string is accepted too. Maps to\n")
            .Append("/// <c>GoogleVertexModelIds['")
            .Append(upstreamKey)
            .Append("']</c>.\n/// </summary>\n")
            .Append("public static class ")
            .Append(className)
            .Append("\n{\n");

        var used = new HashSet<string>(StringComparer.Ordinal);
        var separator = string.Empty;
        foreach (var id in ids.OrderBy(id => id, StringComparer.Ordinal))
        {
            var name = ConstName(id);
            if (!used.Add(name))
            {
                throw new InvalidOperationException(
                    $"Model id '{id}' maps to the duplicate constant name '{name}'."
                );
            }

            var declaration = $"    public const string {name} =";
            var value = $"\"{id}\";";
            file.Append(separator)
                .Append("    /// <summary><c>")
                .Append(id)
                .Append("</c>.</summary>\n")
                .Append(declaration)
                .Append(declaration.Length + 1 + value.Length > LineWidth ? "\n        " : " ")
                .Append(value)
                .Append('\n');
            separator = "\n";
        }

        file.Append("}\n");
    }

    // "xai/grok-4.20-reasoning" -> "XaiGrok420Reasoning": the rule of the Gateway model id constants.
    private static string ConstName(string id)
    {
        var name = new StringBuilder();
        var upper = true;
        foreach (var c in id)
        {
            if (!char.IsLetterOrDigit(c))
            {
                upper = true;
                continue;
            }

            name.Append(upper ? char.ToUpperInvariant(c) : c);
            upper = false;
        }

        return char.IsDigit(name[0]) ? "_" + name : name.ToString();
    }
}
