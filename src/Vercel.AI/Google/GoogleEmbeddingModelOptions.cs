// Copyright 2023 Vercel, Inc.
// Copyright 2026 Darío Kondratiuk
// SPDX-License-Identifier: Apache-2.0

using System.Text.Json;
using System.Text.Json.Nodes;
using Vercel.AI.Operations;
using Vercel.AI.Provider;

namespace Vercel.AI.Google;

/// <summary>Intended use of the embeddings. Maps to the <c>taskType</c> enum.</summary>
public enum GoogleEmbeddingTaskType
{
    /// <summary><c>SEMANTIC_SIMILARITY</c>: optimized for text similarity.</summary>
    SemanticSimilarity,

    /// <summary><c>CLASSIFICATION</c>: optimized for text classification.</summary>
    Classification,

    /// <summary><c>CLUSTERING</c>: optimized for clustering texts based on similarity.</summary>
    Clustering,

    /// <summary><c>RETRIEVAL_DOCUMENT</c>: optimized for document retrieval.</summary>
    RetrievalDocument,

    /// <summary><c>RETRIEVAL_QUERY</c>: optimized for query-based retrieval.</summary>
    RetrievalQuery,

    /// <summary><c>QUESTION_ANSWERING</c>: optimized for answering questions.</summary>
    QuestionAnswering,

    /// <summary><c>FACT_VERIFICATION</c>: optimized for verifying factual information.</summary>
    FactVerification,

    /// <summary><c>CODE_RETRIEVAL_QUERY</c>: optimized for retrieving code blocks based on natural language queries.</summary>
    CodeRetrievalQuery,
}

/// <summary>A part of the multimodal content of one embedding value. Maps to the <c>googleEmbeddingContentPartSchema</c> union.</summary>
public abstract class GoogleEmbeddingContentPart
{
    internal GoogleEmbeddingContentPart() { }

    internal abstract JsonObject ToJson();
}

/// <summary>A text part. Maps to the <c>{ text }</c> member of the content part union.</summary>
public sealed class GoogleEmbeddingTextPart : GoogleEmbeddingContentPart
{
    /// <summary>The text.</summary>
    public string Text { get; set; } = string.Empty;

    internal override JsonObject ToJson() => new() { ["text"] = Text };
}

/// <summary>A part with inline data, such as an image. Maps to the <c>{ inlineData }</c> member of the content part union.</summary>
public sealed class GoogleEmbeddingInlineDataPart : GoogleEmbeddingContentPart
{
    /// <summary>The media type of the data.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>The data, base64-encoded.</summary>
    public string Data { get; set; } = string.Empty;

    internal override JsonObject ToJson() =>
        new()
        {
            ["inlineData"] = new JsonObject { ["mimeType"] = MimeType, ["data"] = Data },
        };
}

/// <summary>A part that references a file. Maps to the <c>{ fileData }</c> member of the content part union.</summary>
public sealed class GoogleEmbeddingFileDataPart : GoogleEmbeddingContentPart
{
    /// <summary>The URI of the file.</summary>
    public string FileUri { get; set; } = string.Empty;

    /// <summary>The media type of the file.</summary>
    public string MimeType { get; set; } = string.Empty;

    internal override JsonObject ToJson() =>
        new()
        {
            ["fileData"] = new JsonObject { ["fileUri"] = FileUri, ["mimeType"] = MimeType },
        };
}

/// <summary>Builds the wire JSON the Google and Vertex embedding options share.</summary>
internal static class GoogleEmbeddingOptionsJson
{
    internal static JsonObject Build(
        double? outputDimensionality,
        GoogleEmbeddingTaskType? taskType,
        IReadOnlyList<IReadOnlyList<GoogleEmbeddingContentPart>?>? content,
        string? title = null,
        bool? autoTruncate = null
    )
    {
        var json = new JsonObject();
        if (outputDimensionality is { } dimensions)
        {
            json["outputDimensionality"] = ProviderOptionsJson.Number(dimensions);
        }

        if (taskType is { } task)
        {
            json["taskType"] = ProviderOptionsJson.Upper(task);
        }

        ProviderOptionsJson.Set(json, "title", title);
        if (autoTruncate is { } truncate)
        {
            json["autoTruncate"] = truncate;
        }

        if (content is not null)
        {
            json["content"] = ProviderOptionsJson.Array(content, parts =>
            {
                if (parts is null)
                {
                    return null;
                }

                return parts.Count > 0
                    ? ProviderOptionsJson.Array(parts, part => part.ToJson())
                    : throw new InvalidArgumentException(
                        "providerOptions",
                        "content",
                        "Each content entry must have at least one part, or be null for a text-only value."
                    );
            });
        }

        return json;
    }
}

/// <summary>
/// Provider options of Google embedding models. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>GoogleEmbeddingModelOptions</c> of <c>google-embedding-model-options.ts</c>.
/// </summary>
public sealed class GoogleEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>A reduced dimension for the output embedding. Excess values are truncated from the end.</summary>
    public int? OutputDimensionality { get; set; }

    /// <summary>The intended use of the embeddings.</summary>
    public GoogleEmbeddingTaskType? TaskType { get; set; }

    /// <summary>
    /// Per-value multimodal content parts. Each entry belongs to the embedding value at the same index, and is
    /// <see langword="null"/> for a text-only value. The length must match the number of values.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<GoogleEmbeddingContentPart>?>? Content { get; set; }

    /// <summary>Validates the options and builds the <c>google</c> provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">A content entry has no parts.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions() =>
        ProviderOptionsJson.Wrap(
            GoogleProvider.ProviderName,
            GoogleEmbeddingOptionsJson.Build(OutputDimensionality, TaskType, Content)
        );
}

/// <summary>
/// Provider options of Google Vertex embedding models. Assign it to <c>ProviderOptions</c> as it is. Maps to
/// <c>GoogleVertexEmbeddingModelOptions</c> of <c>google-vertex-embedding-model-options.ts</c>.
/// </summary>
public sealed class GoogleVertexEmbeddingModelOptions : SharedProviderOptions
{
    /// <inheritdoc />
    protected override IReadOnlyDictionary<string, JsonElement> Entries => ToProviderOptions();

    /// <summary>A reduced dimension for the output embedding. Excess values are truncated from the end.</summary>
    public int? OutputDimensionality { get; set; }

    /// <summary>The intended use of the embeddings.</summary>
    public GoogleEmbeddingTaskType? TaskType { get; set; }

    /// <summary>The title of the document being embedded. Only valid with <see cref="GoogleEmbeddingTaskType.RetrievalDocument"/>.</summary>
    public string? Title { get; set; }

    /// <summary>Truncates input text that is too long. When false, an error is returned instead. The default is true.</summary>
    public bool? AutoTruncate { get; set; }

    /// <summary>
    /// Per-value multimodal content parts. Each entry belongs to the embedding value at the same index, and is
    /// <see langword="null"/> for a text-only value. The length must match the number of values. Only models that use
    /// the <c>embedContent</c> endpoint, such as <c>gemini-embedding-2</c>, support it.
    /// </summary>
    public IReadOnlyList<IReadOnlyList<GoogleEmbeddingContentPart>?>? Content { get; set; }

    /// <summary>Validates the options and builds the <c>googleVertex</c> provider options entry. Options that are not set are omitted.</summary>
    /// <exception cref="InvalidArgumentException">A content entry has no parts.</exception>
    public IReadOnlyDictionary<string, JsonElement> ToProviderOptions() =>
        ProviderOptionsJson.Wrap(
            "googleVertex",
            GoogleEmbeddingOptionsJson.Build(
                OutputDimensionality,
                TaskType,
                Content,
                Title,
                AutoTruncate
            )
        );
}
